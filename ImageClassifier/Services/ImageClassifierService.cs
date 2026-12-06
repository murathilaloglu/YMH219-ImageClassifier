using System.Globalization;
using System.Text;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Services;

/// <summary>
/// Eğitilmiş modeli yükler ve tek görüntü / klasör için tahmin üretir.
/// </summary>
public class ImageClassifierService
{
    private readonly MLContext _mlContext = new();
    private PredictionEngine<ImageData, ImagePrediction>? _engine;
    private string[] _classNames = Array.Empty<string>();

    public bool IsLoaded => _engine != null;
    public IReadOnlyList<string> ClassNames => _classNames;

    public void LoadModel(string modelPath)
    {
        if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
            throw new FileNotFoundException("Model dosyası bulunamadı. Önce modeli eğitin veya doğru dosyayı seçin.", modelPath);

        try
        {
            ITransformer model = _mlContext.Model.Load(modelPath, out _);
            _engine = _mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);
            _classNames = ReadClassNames(_engine.OutputSchema);
        }
        catch (Exception ex)
        {
            _engine = null;
            throw new InvalidOperationException("Model yüklenemedi, dosya bozuk veya uyumsuz olabilir.", ex);
        }
    }

    public PredictionResult Predict(string imagePath)
    {
        if (_engine == null)
            throw new InvalidOperationException("Önce bir model yükleyin.");
        if (!File.Exists(imagePath))
            throw new FileNotFoundException("Görüntü dosyası bulunamadı.", imagePath);
        if (!DatasetLoader.IsSupportedImage(imagePath))
            throw new NotSupportedException("Desteklenmeyen dosya türü. (jpg, jpeg, png, bmp)");

        ImagePrediction raw = _engine.Predict(new ImageData { ImagePath = imagePath });

        var scores = raw.Score
            .Select((s, i) => new KeyValuePair<string, float>(
                i < _classNames.Length ? _classNames[i] : $"Sınıf {i}", s))
            .OrderByDescending(kv => kv.Value)
            .ToList();

        return new PredictionResult
        {
            ImagePath = imagePath,
            PredictedLabel = raw.PredictedLabel,
            Confidence = raw.Score.Length > 0 ? raw.Score.Max() : 0f,
            AllScores = scores
        };
    }

    /// <summary>Klasördeki tüm desteklenen görüntüler için tahmin yapar.</summary>
    public List<PredictionResult> PredictFolder(string folder, IProgress<int>? progress = null)
    {
        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException($"Klasör bulunamadı: {folder}");

        var files = Directory.EnumerateFiles(folder).Where(DatasetLoader.IsSupportedImage).ToList();
        var results = new List<PredictionResult>();

        for (int i = 0; i < files.Count; i++)
        {
            try { results.Add(Predict(files[i])); }
            catch (Exception ex)
            {
                results.Add(new PredictionResult { ImagePath = files[i], PredictedLabel = "HATA: " + ex.Message });
            }
            progress?.Report((i + 1) * 100 / files.Count);
        }
        return results;
    }

    public static void SaveToCsv(IEnumerable<PredictionResult> results, string csvPath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Dosya;TahminEdilenEtiket;GuvenSkoru;TumSkorlar");
        foreach (var r in results)
        {
            string all = string.Join(" | ", r.AllScores.Select(kv =>
                $"{kv.Key}={kv.Value.ToString("P1", CultureInfo.InvariantCulture)}"));
            sb.AppendLine($"{r.FileName};{r.PredictedLabel};{r.Confidence.ToString("P2", CultureInfo.InvariantCulture)};{all}");
        }
        File.WriteAllText(csvPath, sb.ToString(), new UTF8Encoding(true));
    }

    /// <summary>Score kolonundaki sınıf adlarını (slot names) model şemasından okur.</summary>
    private static string[] ReadClassNames(DataViewSchema schema)
    {
        return TryReadAnnotation(schema, "Score", "SlotNames")
            ?? TryReadAnnotation(schema, "LabelKey", "KeyValues")
            ?? Array.Empty<string>();
    }

    private static string[]? TryReadAnnotation(DataViewSchema schema, string columnName, string annotationName)
    {
        var column = schema.GetColumnOrNull(columnName);
        if (column == null || column.Value.Annotations.Schema.GetColumnOrNull(annotationName) == null)
            return null;

        VBuffer<ReadOnlyMemory<char>> names = default;
        column.Value.Annotations.GetValue(annotationName, ref names);
        return names.DenseValues().Select(n => n.ToString()).ToArray();
    }
}
