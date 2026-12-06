namespace ImageClassifier.Models;

/// <summary>
/// Modele giren tek bir görüntü kaydı: dosya yolu ve (eğitimde) etiketi.
/// </summary>
public class ImageData
{
    public string ImagePath { get; set; } = string.Empty;

    /// <summary>Kategori adı (eğitimde klasör adı, tahminde boş bırakılır).</summary>
    public string Label { get; set; } = string.Empty;
}
