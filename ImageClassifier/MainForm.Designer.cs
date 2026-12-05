namespace ImageClassifier;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.pnlTop = new Panel();
        this.btnSelectImage = new Button();
        this.btnBatchFolder = new Button();
        this.btnTrainModel = new Button();
        this.btnExportResults = new Button();
        this.lblModelStatus = new Label();

        this.splitMain = new SplitContainer();
        this.pbPreview = new PictureBox();

        this.pnlRight = new Panel();
        this.grpPrediction = new GroupBox();
        this.lblPredictedLabel = new Label();
        this.lblConfidence = new Label();
        this.grpScores = new GroupBox();
        this.lstScores = new ListBox();
        this.grpHistory = new GroupBox();
        this.lstHistory = new ListBox();

        this.statusStrip = new StatusStrip();
        this.tsslInfo = new ToolStripStatusLabel();
        this.tsslCount = new ToolStripStatusLabel();

        // pnlTop
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 58;
        pnlTop.BackColor = Color.FromArgb(30, 34, 48);
        pnlTop.Padding = new Padding(10);

        btnSelectImage.Text = "Görüntü Seç";
        btnSelectImage.Location = new Point(12, 10);
        btnSelectImage.Size = new Size(135, 38);
        btnSelectImage.BackColor = Color.FromArgb(0, 150, 100);
        btnSelectImage.ForeColor = Color.White;
        btnSelectImage.FlatStyle = FlatStyle.Flat;
        btnSelectImage.Click += btnSelectImage_Click;
        pnlTop.Controls.Add(btnSelectImage);

        btnBatchFolder.Text = "Klasör Toplu Tahmin";
        btnBatchFolder.Location = new Point(155, 10);
        btnBatchFolder.Size = new Size(175, 38);
        btnBatchFolder.BackColor = Color.FromArgb(50, 110, 200);
        btnBatchFolder.ForeColor = Color.White;
        btnBatchFolder.FlatStyle = FlatStyle.Flat;
        btnBatchFolder.Click += btnBatchFolder_Click;
        pnlTop.Controls.Add(btnBatchFolder);

        btnTrainModel.Text = "Modeli Eğit";
        btnTrainModel.Location = new Point(338, 10);
        btnTrainModel.Size = new Size(130, 38);
        btnTrainModel.BackColor = Color.FromArgb(200, 140, 30);
        btnTrainModel.ForeColor = Color.White;
        btnTrainModel.FlatStyle = FlatStyle.Flat;
        btnTrainModel.Click += btnTrainModel_Click;
        pnlTop.Controls.Add(btnTrainModel);

        btnExportResults.Text = "Sonuçları Kaydet";
        btnExportResults.Location = new Point(476, 10);
        btnExportResults.Size = new Size(155, 38);
        btnExportResults.BackColor = Color.FromArgb(0, 140, 130);
        btnExportResults.ForeColor = Color.White;
        btnExportResults.FlatStyle = FlatStyle.Flat;
        btnExportResults.Click += btnExportResults_Click;
        pnlTop.Controls.Add(btnExportResults);

        lblModelStatus.Text = "Model: Hazırlanıyor...";
        lblModelStatus.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblModelStatus.ForeColor = Color.LightSkyBlue;
        lblModelStatus.Location = new Point(650, 19);
        lblModelStatus.AutoSize = true;
        pnlTop.Controls.Add(lblModelStatus);

        // splitMain
        splitMain.Dock = DockStyle.Fill;
        splitMain.Orientation = Orientation.Vertical;
        splitMain.Size = new Size(1120, 600);
        splitMain.Panel1MinSize = 480;
        splitMain.Panel2MinSize = 380;
        splitMain.SplitterDistance = 680;
        splitMain.Padding = new Padding(8);

        // pbPreview
        pbPreview.Dock = DockStyle.Fill;
        pbPreview.BackColor = Color.FromArgb(18, 20, 28);
        pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
        pbPreview.BorderStyle = BorderStyle.FixedSingle;
        splitMain.Panel1.Controls.Add(pbPreview);

        // pnlRight
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.BackColor = Color.FromArgb(26, 28, 40);

        grpPrediction.Text = "Tahmin Sonucu";
        grpPrediction.ForeColor = Color.LightGray;
        grpPrediction.Dock = DockStyle.Top;
        grpPrediction.Height = 105;
        grpPrediction.Padding = new Padding(10);

        lblPredictedLabel.Text = "Tahmin: -";
        lblPredictedLabel.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
        lblPredictedLabel.ForeColor = Color.LimeGreen;
        lblPredictedLabel.Location = new Point(14, 26);
        lblPredictedLabel.AutoSize = true;
        grpPrediction.Controls.Add(lblPredictedLabel);

        lblConfidence.Text = "Güven Skoru: -";
        lblConfidence.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        lblConfidence.ForeColor = Color.Gold;
        lblConfidence.Location = new Point(14, 66);
        lblConfidence.AutoSize = true;
        grpPrediction.Controls.Add(lblConfidence);

        grpScores.Text = "Tüm Sınıfların Güven Skorları";
        grpScores.ForeColor = Color.LightGray;
        grpScores.Dock = DockStyle.Top;
        grpScores.Height = 165;
        grpScores.Padding = new Padding(8);

        lstScores.Dock = DockStyle.Fill;
        lstScores.BackColor = Color.FromArgb(20, 22, 32);
        lstScores.ForeColor = Color.LightCyan;
        lstScores.BorderStyle = BorderStyle.None;
        lstScores.Font = new Font("Consolas", 10f);
        grpScores.Controls.Add(lstScores);

        grpHistory.Text = "Tahmin Geçmişi & Toplu Sonuçlar";
        grpHistory.ForeColor = Color.LightGray;
        grpHistory.Dock = DockStyle.Fill;
        grpHistory.Padding = new Padding(8);

        lstHistory.Dock = DockStyle.Fill;
        lstHistory.BackColor = Color.FromArgb(20, 22, 32);
        lstHistory.ForeColor = Color.White;
        lstHistory.BorderStyle = BorderStyle.None;
        lstHistory.Font = new Font("Consolas", 9.5f);
        lstHistory.SelectedIndexChanged += lstHistory_SelectedIndexChanged;
        grpHistory.Controls.Add(lstHistory);

        pnlRight.Controls.Add(grpHistory);
        pnlRight.Controls.Add(grpScores);
        pnlRight.Controls.Add(grpPrediction);
        splitMain.Panel2.Controls.Add(pnlRight);

        // statusStrip
        statusStrip.BackColor = Color.FromArgb(30, 34, 48);
        tsslInfo.Text = "Hazır";
        tsslInfo.ForeColor = Color.LightGray;
        tsslCount.Text = "Toplam Tahmin: 0";
        tsslCount.ForeColor = Color.LightGreen;
        statusStrip.Items.Add(tsslInfo);
        statusStrip.Items.Add(new ToolStripSeparator());
        statusStrip.Items.Add(tsslCount);

        // MainForm
        this.Text = "YMH 219 - ML.NET Görüntü Sınıflandırma";
        this.Size = new Size(1140, 680);
        this.MinimumSize = new Size(980, 560);
        this.BackColor = Color.FromArgb(24, 26, 36);
        this.Controls.Add(splitMain);
        this.Controls.Add(pnlTop);
        this.Controls.Add(statusStrip);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.Load += MainForm_Load;
        this.FormClosing += MainForm_FormClosing;
    }

    private Panel pnlTop, pnlRight;
    private Button btnSelectImage, btnBatchFolder, btnTrainModel, btnExportResults;
    private Label lblModelStatus, lblPredictedLabel, lblConfidence;
    private SplitContainer splitMain;
    private PictureBox pbPreview;
    private GroupBox grpPrediction, grpScores, grpHistory;
    private ListBox lstScores, lstHistory;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel tsslInfo, tsslCount;

    #endregion
}
