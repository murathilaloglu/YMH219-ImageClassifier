using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Klasör yapısından etiketli veri seti okur.
/// Beklenen yapı:  VeriKlasörü/kategori_adi/*.jpg
/// Alt klasör adı = etiket.
/// </summary>
public static class DatasetLoader
{
    public static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };

    public static bool IsSupportedImage(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant());

    /// <param name="rootFolder">Kategori alt klasörlerini içeren klasör.</param>
    /// <param name="maxPerClass">Her kategoriden en fazla kaç görüntü alınacağı (0 = sınırsız).</param>
    public static List<ImageData> Load(string rootFolder, int maxPerClass = 0)
    {
        if (!Directory.Exists(rootFolder))
            throw new DirectoryNotFoundException($"Veri seti klasörü bulunamadı: {rootFolder}");

        var result = new List<ImageData>();

        foreach (var classDir in Directory.GetDirectories(rootFolder).OrderBy(d => d))
        {
            string label = Path.GetFileName(classDir);

            IEnumerable<string> files = Directory
                .EnumerateFiles(classDir, "*.*", SearchOption.AllDirectories)
                .Where(IsSupportedImage)
                .OrderBy(f => f);

            if (maxPerClass > 0)
                files = files.Take(maxPerClass);

            result.AddRange(files.Select(f => new ImageData { ImagePath = f, Label = label }));
        }

        int classCount = result.Select(r => r.Label).Distinct().Count();
        if (classCount < 2)
            throw new InvalidOperationException(
                "Veri setinde en az 2 kategori (alt klasör) ve her birinde görüntü bulunmalıdır.");

        return result;
    }
}
