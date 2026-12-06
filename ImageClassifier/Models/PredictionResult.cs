namespace ImageClassifier.Models;

/// <summary>
/// Arayüze gösterilecek, yorumlanmış tahmin sonucu.
/// </summary>
public class PredictionResult
{
    public string ImagePath { get; init; } = string.Empty;
    public string PredictedLabel { get; init; } = string.Empty;
    public float Confidence { get; init; }

    /// <summary>Tüm sınıfların güven skorları, büyükten küçüğe sıralı.</summary>
    public IReadOnlyList<KeyValuePair<string, float>> AllScores { get; init; }
        = Array.Empty<KeyValuePair<string, float>>();

    public string FileName => Path.GetFileName(ImagePath);
}
