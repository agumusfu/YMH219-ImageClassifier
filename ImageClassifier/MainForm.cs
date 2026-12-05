using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier;

public partial class MainForm : Form
{
    private readonly ImageClassifierService _classifier = new();
    private readonly ResultExportService _exporter = new();
    private readonly List<ClassificationResult> _history = new();

    public MainForm()
    {
        InitializeComponent();
        try
        {
            if (!string.IsNullOrEmpty(Environment.ProcessPath))
                this.Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
        }
        catch { }
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        var (loaded, msg) = _classifier.TryLoadExistingModel();
        if (loaded)
        {
            SetModelReady(msg);
            return;
        }

        string defaultDataset = Path.Combine(AppContext.BaseDirectory, "Dataset");
        if (Directory.Exists(defaultDataset))
        {
            lblModelStatus.Text = "Model: Eğitiliyor...";
            lblModelStatus.ForeColor = Color.Gold;
            tsslInfo.Text = "Yerleşik veri seti ile ML.NET modeli eğitiliyor...";

            var result = await Task.Run(() => _classifier.TrainFromDirectory(defaultDataset));
            if (result.Success)
                SetModelReady(result.Message);
            else
                SetModelError(result.Message);
        }
        else
        {
            SetModelError("Varsayılan veri seti ve kayıtlı model bulunamadı. 'Modeli Eğit' ile veri seti seçin.");
        }
    }

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        if (!_classifier.IsModelLoaded)
        {
            MessageBox.Show("Model henüz yüklenmedi. Lütfen önce 'Modeli Eğit' butonunu kullanın.",
                "Model Hazır Değil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dlg = new OpenFileDialog
        {
            Filter = "Resim Dosyaları (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        PredictAndShow(dlg.FileName);
    }

    private async void btnBatchFolder_Click(object? sender, EventArgs e)
    {
        if (!_classifier.IsModelLoaded)
        {
            MessageBox.Show("Model henüz yüklenmedi.", "Model Hazır Değil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dlg = new FolderBrowserDialog
        {
            Description = "Toplu tahmin yapılacak görüntü klasörünü seçin"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        tsslInfo.Text = "Klasördeki görüntüler analiz ediliyor...";
        var batchResults = await Task.Run(() => _classifier.PredictFolder(dlg.SelectedPath));

        if (batchResults.Count == 0)
        {
            MessageBox.Show("Seçilen klasörde desteklenen geçerli bir görüntü bulunamadı.",
                "Sonuç Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tsslInfo.Text = "Hazır";
            return;
        }

        foreach (var res in batchResults)
        {
            _history.Add(res);
            lstHistory.Items.Insert(0, res.ToSummaryLine());
        }

        DisplayResult(batchResults[0]);
        tsslCount.Text = $"Toplam Tahmin: {_history.Count}";
        tsslInfo.Text = $"Toplu tahmin tamamlandı ({batchResults.Count} görüntü).";
    }

    private async void btnTrainModel_Click(object? sender, EventArgs e)
    {
        string defaultDataset = Path.Combine(AppContext.BaseDirectory, "Dataset");
        using var dlg = new FolderBrowserDialog
        {
            Description = "Eğitim veri seti ana klasörünü seçin (alt klasörler kategori adı olmalıdır)",
            SelectedPath = Directory.Exists(defaultDataset) ? defaultDataset : Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        btnTrainModel.Enabled = false;
        lblModelStatus.Text = "Model: Eğitiliyor...";
        lblModelStatus.ForeColor = Color.Gold;

        var res = await Task.Run(() => _classifier.TrainFromDirectory(dlg.SelectedPath));
        btnTrainModel.Enabled = true;

        if (res.Success)
        {
            SetModelReady(res.Message);
            MessageBox.Show(res.Message, "Eğitim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            SetModelError(res.Message);
            MessageBox.Show(res.Message, "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnExportResults_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"siniflandirma_sonuclari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        var (ok, msg) = _exporter.ExportResults(dlg.FileName, _history);
        MessageBox.Show(msg, ok ? "Başarılı" : "Uyarı", MessageBoxButtons.OK,
            ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private void lstHistory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstHistory.SelectedIndex < 0) return;
        int actualIndex = _history.Count - 1 - lstHistory.SelectedIndex;
        if (actualIndex >= 0 && actualIndex < _history.Count)
        {
            DisplayResult(_history[actualIndex]);
        }
    }

    private void PredictAndShow(string filePath)
    {
        var (ok, res, msg) = _classifier.PredictImage(filePath);
        if (!ok || res == null)
        {
            MessageBox.Show(msg, "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _history.Add(res);
        lstHistory.Items.Insert(0, res.ToSummaryLine());
        tsslCount.Text = $"Toplam Tahmin: {_history.Count}";
        DisplayResult(res);
        tsslInfo.Text = $"Tahmin tamamlandı: {res.FileName}";
    }

    private void DisplayResult(ClassificationResult res)
    {
        try
        {
            if (File.Exists(res.FilePath))
            {
                using var fs = new FileStream(res.FilePath, FileMode.Open, FileAccess.Read);
                using var tempImg = Image.FromStream(fs);
                var old = pbPreview.Image;
                pbPreview.Image = new Bitmap(tempImg);
                old?.Dispose();
            }
        }
        catch { }

        lblPredictedLabel.Text = $"Tahmin: {res.PredictedLabel}";
        lblConfidence.Text = $"Güven Skoru: {res.Confidence:P1}";

        lstScores.Items.Clear();
        foreach (var kv in res.ClassScores)
        {
            lstScores.Items.Add($"{kv.Key,-12} : {kv.Value:P1}");
        }
    }

    private void SetModelReady(string message)
    {
        lblModelStatus.Text = $"Model: Hazır ({_classifier.ClassLabels.Count} sınıf)";
        lblModelStatus.ForeColor = Color.LimeGreen;
        tsslInfo.Text = message;
    }

    private void SetModelError(string message)
    {
        lblModelStatus.Text = "Model: Hata / Eksik";
        lblModelStatus.ForeColor = Color.OrangeRed;
        tsslInfo.Text = message;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _classifier.Dispose();
    }
}
