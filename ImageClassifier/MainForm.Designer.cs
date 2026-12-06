namespace ImageClassifier;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        grpTrain = new GroupBox();
        lblDataset = new Label();
        txtDataset = new TextBox();
        btnBrowseDataset = new Button();
        lblMaxPerClass = new Label();
        numMaxPerClass = new NumericUpDown();
        lblEpochs = new Label();
        numEpochs = new NumericUpDown();
        btnTrain = new Button();
        grpModel = new GroupBox();
        lblModel = new Label();
        txtModelPath = new TextBox();
        btnBrowseModel = new Button();
        btnLoadModel = new Button();
        picImage = new PictureBox();
        btnSelectImage = new Button();
        btnPredictFolder = new Button();
        btnSaveCsv = new Button();
        lblPredictionTitle = new Label();
        lblPrediction = new Label();
        lblConfidence = new Label();
        barConfidence = new ProgressBar();
        lvScores = new ListView();
        colClass = new ColumnHeader();
        colScore = new ColumnHeader();
        dgvResults = new DataGridView();
        txtLog = new TextBox();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        progressStatus = new ToolStripProgressBar();
        toolTip = new ToolTip(components);
        grpTrain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMaxPerClass).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numEpochs).BeginInit();
        grpModel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // grpTrain
        //
        grpTrain.Controls.Add(lblDataset);
        grpTrain.Controls.Add(txtDataset);
        grpTrain.Controls.Add(btnBrowseDataset);
        grpTrain.Controls.Add(lblMaxPerClass);
        grpTrain.Controls.Add(numMaxPerClass);
        grpTrain.Controls.Add(lblEpochs);
        grpTrain.Controls.Add(numEpochs);
        grpTrain.Controls.Add(btnTrain);
        grpTrain.Location = new Point(12, 12);
        grpTrain.Name = "grpTrain";
        grpTrain.Size = new Size(960, 92);
        grpTrain.Text = "1) Model Eğitimi";
        //
        // lblDataset
        //
        lblDataset.AutoSize = true;
        lblDataset.Location = new Point(10, 26);
        lblDataset.Text = "Veri seti klasörü:";
        //
        // txtDataset
        //
        txtDataset.Location = new Point(150, 23);
        txtDataset.Name = "txtDataset";
        txtDataset.Size = new Size(540, 23);
        //
        // btnBrowseDataset
        //
        btnBrowseDataset.Location = new Point(700, 21);
        btnBrowseDataset.Name = "btnBrowseDataset";
        btnBrowseDataset.Size = new Size(80, 27);
        btnBrowseDataset.Text = "Gözat...";
        btnBrowseDataset.Click += btnBrowseDataset_Click;
        //
        // lblMaxPerClass
        //
        lblMaxPerClass.AutoSize = true;
        lblMaxPerClass.Location = new Point(10, 60);
        lblMaxPerClass.Text = "Sınıf başına maks. görüntü:";
        //
        // numMaxPerClass
        //
        numMaxPerClass.Location = new Point(180, 57);
        numMaxPerClass.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numMaxPerClass.Name = "numMaxPerClass";
        numMaxPerClass.Size = new Size(80, 23);
        numMaxPerClass.Value = new decimal(new int[] { 100, 0, 0, 0 });
        //
        // lblEpochs
        //
        lblEpochs.AutoSize = true;
        lblEpochs.Location = new Point(280, 60);
        lblEpochs.Text = "Epoch:";
        //
        // numEpochs
        //
        numEpochs.Location = new Point(330, 57);
        numEpochs.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
        numEpochs.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numEpochs.Name = "numEpochs";
        numEpochs.Size = new Size(60, 23);
        numEpochs.Value = new decimal(new int[] { 20, 0, 0, 0 });
        //
        // btnTrain
        //
        btnTrain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTrain.Location = new Point(790, 21);
        btnTrain.Name = "btnTrain";
        btnTrain.Size = new Size(160, 60);
        btnTrain.Text = "Modeli Eğit";
        btnTrain.Click += btnTrain_Click;
        //
        // grpModel
        //
        grpModel.Controls.Add(lblModel);
        grpModel.Controls.Add(txtModelPath);
        grpModel.Controls.Add(btnBrowseModel);
        grpModel.Controls.Add(btnLoadModel);
        grpModel.Location = new Point(12, 110);
        grpModel.Name = "grpModel";
        grpModel.Size = new Size(960, 60);
        grpModel.Text = "2) Model";
        //
        // lblModel
        //
        lblModel.AutoSize = true;
        lblModel.Location = new Point(10, 26);
        lblModel.Text = "Model dosyası (.zip):";
        //
        // txtModelPath
        //
        txtModelPath.Location = new Point(150, 23);
        txtModelPath.Name = "txtModelPath";
        txtModelPath.Size = new Size(540, 23);
        //
        // btnBrowseModel
        //
        btnBrowseModel.Location = new Point(700, 21);
        btnBrowseModel.Name = "btnBrowseModel";
        btnBrowseModel.Size = new Size(80, 27);
        btnBrowseModel.Text = "Gözat...";
        btnBrowseModel.Click += btnBrowseModel_Click;
        //
        // btnLoadModel
        //
        btnLoadModel.Location = new Point(790, 21);
        btnLoadModel.Name = "btnLoadModel";
        btnLoadModel.Size = new Size(160, 27);
        btnLoadModel.Text = "Modeli Yükle";
        btnLoadModel.Click += btnLoadModel_Click;
        //
        // picImage
        //
        picImage.BackColor = Color.WhiteSmoke;
        picImage.BorderStyle = BorderStyle.FixedSingle;
        picImage.Location = new Point(12, 178);
        picImage.Name = "picImage";
        picImage.Size = new Size(420, 318);
        picImage.SizeMode = PictureBoxSizeMode.Zoom;
        //
        // btnSelectImage
        //
        btnSelectImage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSelectImage.Location = new Point(12, 504);
        btnSelectImage.Name = "btnSelectImage";
        btnSelectImage.Size = new Size(136, 32);
        btnSelectImage.Text = "3) Görüntü Seç";
        btnSelectImage.Click += btnSelectImage_Click;
        //
        // btnPredictFolder
        //
        btnPredictFolder.Location = new Point(154, 504);
        btnPredictFolder.Name = "btnPredictFolder";
        btnPredictFolder.Size = new Size(136, 32);
        btnPredictFolder.Text = "Klasörü Toplu Tahmin";
        btnPredictFolder.Click += btnPredictFolder_Click;
        //
        // btnSaveCsv
        //
        btnSaveCsv.Enabled = false;
        btnSaveCsv.Location = new Point(296, 504);
        btnSaveCsv.Name = "btnSaveCsv";
        btnSaveCsv.Size = new Size(136, 32);
        btnSaveCsv.Text = "Sonuçları CSV Kaydet";
        btnSaveCsv.Click += btnSaveCsv_Click;
        //
        // lblPredictionTitle
        //
        lblPredictionTitle.AutoSize = true;
        lblPredictionTitle.Location = new Point(445, 178);
        lblPredictionTitle.Text = "Tahmin edilen kategori:";
        //
        // lblPrediction
        //
        lblPrediction.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblPrediction.ForeColor = Color.SteelBlue;
        lblPrediction.Location = new Point(445, 198);
        lblPrediction.Name = "lblPrediction";
        lblPrediction.Size = new Size(527, 38);
        lblPrediction.Text = "-";
        //
        // lblConfidence
        //
        lblConfidence.AutoSize = true;
        lblConfidence.Location = new Point(445, 240);
        lblConfidence.Name = "lblConfidence";
        lblConfidence.Text = "Güven skoru: -";
        //
        // barConfidence
        //
        barConfidence.Location = new Point(445, 260);
        barConfidence.Name = "barConfidence";
        barConfidence.Size = new Size(527, 18);
        //
        // lvScores
        //
        lvScores.Columns.AddRange(new ColumnHeader[] { colClass, colScore });
        lvScores.FullRowSelect = true;
        lvScores.GridLines = true;
        lvScores.Location = new Point(445, 286);
        lvScores.Name = "lvScores";
        lvScores.Size = new Size(527, 250);
        lvScores.View = View.Details;
        //
        // colClass
        //
        colClass.Text = "Kategori";
        colClass.Width = 320;
        //
        // colScore
        //
        colScore.Text = "Güven Skoru";
        colScore.Width = 180;
        //
        // dgvResults
        //
        dgvResults.AllowUserToAddRows = false;
        dgvResults.AllowUserToDeleteRows = false;
        dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvResults.Location = new Point(12, 544);
        dgvResults.MultiSelect = false;
        dgvResults.Name = "dgvResults";
        dgvResults.ReadOnly = true;
        dgvResults.RowHeadersVisible = false;
        dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvResults.Size = new Size(620, 160);
        dgvResults.SelectionChanged += dgvResults_SelectionChanged;
        //
        // txtLog
        //
        txtLog.Font = new Font("Consolas", 8.5F);
        txtLog.Location = new Point(640, 544);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;
        txtLog.Size = new Size(332, 160);
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, progressStatus });
        statusStrip.Name = "statusStrip";
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Spring = true;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Text = "Hazır";
        //
        // progressStatus
        //
        progressStatus.Name = "progressStatus";
        progressStatus.Size = new Size(200, 16);
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 736);
        Controls.Add(grpTrain);
        Controls.Add(grpModel);
        Controls.Add(picImage);
        Controls.Add(btnSelectImage);
        Controls.Add(btnPredictFolder);
        Controls.Add(btnSaveCsv);
        Controls.Add(lblPredictionTitle);
        Controls.Add(lblPrediction);
        Controls.Add(lblConfidence);
        Controls.Add(barConfidence);
        Controls.Add(lvScores);
        Controls.Add(dgvResults);
        Controls.Add(txtLog);
        Controls.Add(statusStrip);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - ML.NET Görüntü Sınıflandırıcı";
        Load += MainForm_Load;
        grpTrain.ResumeLayout(false);
        grpTrain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numMaxPerClass).EndInit();
        ((System.ComponentModel.ISupportInitialize)numEpochs).EndInit();
        grpModel.ResumeLayout(false);
        grpModel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox grpTrain;
    private Label lblDataset;
    private TextBox txtDataset;
    private Button btnBrowseDataset;
    private Label lblMaxPerClass;
    private NumericUpDown numMaxPerClass;
    private Label lblEpochs;
    private NumericUpDown numEpochs;
    private Button btnTrain;
    private GroupBox grpModel;
    private Label lblModel;
    private TextBox txtModelPath;
    private Button btnBrowseModel;
    private Button btnLoadModel;
    private PictureBox picImage;
    private Button btnSelectImage;
    private Button btnPredictFolder;
    private Button btnSaveCsv;
    private Label lblPredictionTitle;
    private Label lblPrediction;
    private Label lblConfidence;
    private ProgressBar barConfidence;
    private ListView lvScores;
    private ColumnHeader colClass;
    private ColumnHeader colScore;
    private DataGridView dgvResults;
    private TextBox txtLog;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private ToolStripProgressBar progressStatus;
    private ToolTip toolTip;
}
