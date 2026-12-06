using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Vision;

namespace ImageClassifier.Services;

/// <summary>
/// ML.NET ile transfer learning (ResNet v2 50) kullanarak görüntü sınıflandırma modeli eğitir
/// ve modeli .zip dosyası olarak kaydeder.
/// </summary>
public class ModelTrainer
{
    private readonly MLContext _mlContext = new(seed: 1);

    /// <summary>Eğitim sırasında oluşan bilgi mesajları (log).</summary>
    public event Action<string>? Log;

    public TrainingSummary Train(string datasetFolder, string modelPath, int maxPerClass, int epochs)
    {
        Log?.Invoke($"Veri seti okunuyor: {datasetFolder}");
        List<ImageData> images = DatasetLoader.Load(datasetFolder, maxPerClass);

        var classes = images.Select(i => i.Label).Distinct().ToList();
        Log?.Invoke($"{images.Count} görüntü, {classes.Count} kategori: {string.Join(", ", classes)}");

        IDataView all = _mlContext.Data.LoadFromEnumerable(images);
        all = _mlContext.Data.ShuffleRows(all, seed: 1);

        // %80 eğitim, %20 test
        var split = _mlContext.Data.TrainTestSplit(all, testFraction: 0.2, seed: 1);

        var preprocess = _mlContext.Transforms.Conversion
            .MapValueToKey(outputColumnName: "LabelKey", inputColumnName: nameof(ImageData.Label))
            .Append(_mlContext.Transforms.LoadRawImageBytes(
                outputColumnName: "ImageBytes",
                imageFolder: null,
                inputColumnName: nameof(ImageData.ImagePath)));

        // Ön işlemeyi eğitim verisine göre öğren; doğrulama setini de aynı dönüşümden geçir
        var preprocessModel = preprocess.Fit(split.TrainSet);
        IDataView validationSet = preprocessModel.Transform(split.TestSet);

        var options = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = "ImageBytes",
            LabelColumnName = "LabelKey",
            Arch = ImageClassificationTrainer.Architecture.ResnetV250,
            Epoch = epochs,
            BatchSize = 10,
            LearningRate = 0.01f,
            ValidationSet = validationSet,
            WorkspacePath = Path.Combine(Path.GetDirectoryName(modelPath) ?? ".", "workspace"),
            MetricsCallback = m => Log?.Invoke(m.ToString())
        };

        var pipeline = preprocess
            .Append(_mlContext.MulticlassClassification.Trainers.ImageClassification(options))
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel"));

        Log?.Invoke("Eğitim başladı (ilk çalıştırmada ResNet modeli indirilir, biraz sürebilir)...");
        ITransformer model = pipeline.Fit(split.TrainSet);

        Log?.Invoke("Test seti ile değerlendiriliyor...");
        var testRows = _mlContext.Data
            .CreateEnumerable<EvaluationRow>(model.Transform(split.TestSet), reuseRowObject: false)
            .ToList();
        double microAccuracy = testRows.Count == 0 ? 0 :
            testRows.Count(r => r.Label == r.PredictedLabel) / (double)testRows.Count;
        double macroAccuracy = testRows.Count == 0 ? 0 : testRows
            .GroupBy(r => r.Label)
            .Average(g => g.Count(r => r.Label == r.PredictedLabel) / (double)g.Count());
        Log?.Invoke($"Test seti: {testRows.Count} görüntü");

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(modelPath))!);
        _mlContext.Model.Save(model, all.Schema, modelPath);
        Log?.Invoke($"Model kaydedildi: {modelPath}");

        return new TrainingSummary(images.Count, classes, testRows.Count, microAccuracy, macroAccuracy);
    }
}

public record TrainingSummary(
    int ImageCount,
    IReadOnlyList<string> Classes,
    int TestCount,
    double MicroAccuracy,
    double MacroAccuracy);

/// <summary>Test setindeki gerçek etiket ile tahmin edilen etiketi okumak için.</summary>
internal class EvaluationRow
{
    public string Label { get; set; } = string.Empty;
    public string PredictedLabel { get; set; } = string.Empty;
}
