namespace ImageClassifier.Models;

/// <summary>
/// ML.NET modelinin ham çıktısı. Kolon adları pipeline'daki kolonlarla eşleşir.
/// </summary>
public class ImagePrediction
{
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Her sınıf için olasılık (softmax) skorları.</summary>
    public float[] Score { get; set; } = Array.Empty<float>();
}
