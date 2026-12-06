using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier;

public partial class MainForm : Form
{
    private readonly ImageClassifierService _classifier = new();
    private List<PredictionResult> _lastResults = new();

    private static readonly string DefaultModelPath =
        Path.Combine(AppContext.BaseDirectory, "MLModel", "model.zip");

    /// <summary>Uygulama klasöründen yukarı doğru çıkarak proje kökündeki Data klasörünü bulur.</summary>
    private static readonly string? DataFolder = FindDataFolder();

    private const string ImageFilter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        txtModelPath.Text = DefaultModelPath;

        // Varsayılan veri seti: proje kökündeki Data\flower_photos (varsa)
        if (DataFolder != null && Directory.Exists(Path.Combine(DataFolder, "flower_photos")))
            txtDataset.Text = Path.Combine(DataFolder, "flower_photos");

        toolTip.SetToolTip(txtDataset, "Her kategori için bir alt klasör içeren klasör (ör. Data\\flower_photos)");
        toolTip.SetToolTip(numMaxPerClass, "Eğitimi hızlandırmak için her kategoriden alınacak en fazla görüntü (0 = hepsi)");

        // Uygulama klasöründe daha önce eğitilmiş model varsa otomatik yükle
        if (File.Exists(DefaultModelPath))
            TryLoadModel(DefaultModelPath, showSuccess: false);
        else
            SetStatus("Model yok. Önce bir veri seti seçip modeli eğitin veya hazır bir model yükleyin.");
    }

    // ---------------- Eğitim ----------------

    private void btnBrowseDataset_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Kategori alt klasörlerini içeren veri seti klasörünü seçin",
            InitialDirectory = DataFolder ?? string.Empty
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            txtDataset.Text = dlg.SelectedPath;
    }

    private async void btnTrain_Click(object? sender, EventArgs e)
    {
        string dataset = txtDataset.Text.Trim();
        if (!Directory.Exists(dataset))
        {
            ShowError("Geçerli bir veri seti klasörü seçin.");
            return;
        }

        string modelPath = string.IsNullOrWhiteSpace(txtModelPath.Text) ? DefaultModelPath : txtModelPath.Text.Trim();
        int maxPerClass = (int)numMaxPerClass.Value;
        int epochs = (int)numEpochs.Value;

        var trainer = new ModelTrainer();
        trainer.Log += AppendLog;

        SetBusy(true, "Model eğitiliyor... (bilgisayara göre birkaç dakika sürebilir)");
        try
        {
            TrainingSummary summary = await Task.Run(() => trainer.Train(dataset, modelPath, maxPerClass, epochs));

            AppendLog($"Test doğruluğu (micro): {summary.MicroAccuracy:P2} | (macro): {summary.MacroAccuracy:P2} | test görüntüsü: {summary.TestCount}");
            txtModelPath.Text = modelPath;
            TryLoadModel(modelPath, showSuccess: false);

            MessageBox.Show(this,
                $"Eğitim tamamlandı.\n\nGörüntü sayısı: {summary.ImageCount}\n" +
                $"Kategoriler: {string.Join(", ", summary.Classes)}\n" +
                $"Test doğruluğu: {summary.MicroAccuracy:P2}",
                "Eğitim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            AppendLog("HATA: " + ex);
            ShowError("Eğitim sırasında hata oluştu:\n" + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    // ---------------- Model ----------------

    private void btnBrowseModel_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Filter = "ML.NET modeli (*.zip)|*.zip", Title = "Model dosyası seçin" };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            txtModelPath.Text = dlg.FileName;
    }

    private void btnLoadModel_Click(object? sender, EventArgs e) =>
        TryLoadModel(txtModelPath.Text.Trim(), showSuccess: true);

    private bool TryLoadModel(string path, bool showSuccess)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            _classifier.LoadModel(path);
            string msg = $"Model yüklendi. Kategoriler: {string.Join(", ", _classifier.ClassNames)}";
            SetStatus(msg);
            AppendLog(msg);
            if (showSuccess)
                MessageBox.Show(this, msg, "Model", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        catch (Exception ex)
        {
            SetStatus("Model yüklenemedi.");
            ShowError(ex.Message + (ex.InnerException != null ? "\n\nAyrıntı: " + ex.InnerException.Message : ""));
            return false;
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ---------------- Tekli tahmin ----------------

    private async void btnSelectImage_Click(object? sender, EventArgs e)
    {
        if (!EnsureModelLoaded()) return;

        using var dlg = new OpenFileDialog
        {
            Filter = ImageFilter,
            Title = "Sınıflandırılacak görüntüyü seçin",
            InitialDirectory = DataFolder ?? string.Empty
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        string path = dlg.FileName;
        if (!ShowImage(path)) return;

        SetBusy(true, "Tahmin yapılıyor...");
        try
        {
            PredictionResult result = await Task.Run(() => _classifier.Predict(path));
            ShowPrediction(result);
            SetStatus($"{result.FileName} → {result.PredictedLabel} ({result.Confidence:P1})");
        }
        catch (Exception ex)
        {
            ShowError("Tahmin yapılamadı:\n" + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    // ---------------- Toplu tahmin ----------------

    private async void btnPredictFolder_Click(object? sender, EventArgs e)
    {
        if (!EnsureModelLoaded()) return;

        using var dlg = new FolderBrowserDialog
        {
            Description = "Toplu tahmin için görüntü klasörünü seçin",
            InitialDirectory = DataFolder ?? string.Empty
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        SetBusy(true, "Klasördeki görüntüler sınıflandırılıyor...");
        progressStatus.Style = ProgressBarStyle.Continuous;
        var progress = new Progress<int>(p => progressStatus.Value = Math.Clamp(p, 0, 100));
        try
        {
            _lastResults = await Task.Run(() => _classifier.PredictFolder(dlg.SelectedPath, progress));

            if (_lastResults.Count == 0)
            {
                ShowError("Seçilen klasörde desteklenen görüntü bulunamadı (jpg, jpeg, png, bmp).");
                return;
            }

            dgvResults.DataSource = _lastResults
                .Select(r => new { Dosya = r.FileName, Tahmin = r.PredictedLabel, Guven = r.Confidence.ToString("P1") })
                .ToList();
            btnSaveCsv.Enabled = true;
            SetStatus($"{_lastResults.Count} görüntü sınıflandırıldı.");
        }
        catch (Exception ex)
        {
            ShowError("Toplu tahmin sırasında hata:\n" + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void dgvResults_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvResults.CurrentRow == null) return;
        int i = dgvResults.CurrentRow.Index;
        if (i < 0 || i >= _lastResults.Count) return;

        var r = _lastResults[i];
        if (ShowImage(r.ImagePath))
            ShowPrediction(r);
    }

    private void btnSaveCsv_Click(object? sender, EventArgs e)
    {
        if (_lastResults.Count == 0) return;

        using var dlg = new SaveFileDialog { Filter = "CSV dosyası (*.csv)|*.csv", FileName = "tahmin_sonuclari.csv" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            ImageClassifierService.SaveToCsv(_lastResults, dlg.FileName);
            SetStatus("Sonuçlar kaydedildi: " + dlg.FileName);
        }
        catch (Exception ex)
        {
            ShowError("Dosya kaydedilemedi:\n" + ex.Message);
        }
    }

    // ---------------- Yardımcı metotlar ----------------

    private static string? FindDataFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 7 && dir != null; i++, dir = dir.Parent)
        {
            string candidate = Path.Combine(dir.FullName, "Data");
            if (Directory.Exists(candidate))
                return candidate;
        }
        return null;
    }

    private bool EnsureModelLoaded()
    {
        if (_classifier.IsLoaded) return true;
        ShowError("Önce bir model yükleyin veya eğitin.");
        return false;
    }

    /// <summary>Görüntüyü dosyayı kilitlemeden PictureBox'a yükler.</summary>
    private bool ShowImage(string path)
    {
        try
        {
            byte[] bytes = File.ReadAllBytes(path);
            using var ms = new MemoryStream(bytes);
            var img = new Bitmap(Image.FromStream(ms));

            var old = picImage.Image;
            picImage.Image = img;
            old?.Dispose();
            return true;
        }
        catch (Exception ex)
        {
            ShowError("Görüntü açılamadı (dosya bulunamadı veya geçersiz):\n" + ex.Message);
            return false;
        }
    }

    private void ShowPrediction(PredictionResult r)
    {
        lblPrediction.Text = r.PredictedLabel;
        lblConfidence.Text = $"Güven skoru: {r.Confidence:P2}";
        barConfidence.Value = (int)Math.Clamp(r.Confidence * 100, 0, 100);

        lvScores.BeginUpdate();
        lvScores.Items.Clear();
        foreach (var kv in r.AllScores)
            lvScores.Items.Add(new ListViewItem(new[] { kv.Key, kv.Value.ToString("P2") }));
        if (lvScores.Items.Count > 0)
            lvScores.Items[0].BackColor = Color.LightGreen;
        lvScores.EndUpdate();
    }

    private void SetBusy(bool busy, string? status = null)
    {
        foreach (var c in new Control[] { grpTrain, grpModel, btnSelectImage, btnPredictFolder })
            c.Enabled = !busy;
        btnSaveCsv.Enabled = !busy && _lastResults.Count > 0;

        progressStatus.Style = busy ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
        if (!busy) progressStatus.Value = 0;
        Cursor = busy ? Cursors.AppStarting : Cursors.Default;
        if (status != null) SetStatus(status);
    }

    private void SetStatus(string text) => lblStatus.Text = text;

    private void AppendLog(string message)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => AppendLog(message)));
            return;
        }
        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
