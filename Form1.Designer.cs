#nullable enable
namespace YMH219_ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlUst = null!;
        private Button btnOrnekVeri = null!;
        private Button btnModelEgit = null!;
        private Label lblModelDurum = null!;

        private GroupBox grpOnizleme = null!;
        private PictureBox pbGoruntu = null!;
        private Button btnTekTahmin = null!;
        private Button btnTopluTahmin = null!;

        private GroupBox grpSonuc = null!;
        private Label lblTahminBaslik = null!;
        private Label lblTahminDeger = null!;
        private Label lblGuvenDeger = null!;
        private DataGridView dgvSonuclar = null!;
        private Button btnSonucKaydet = null!;

        private StatusStrip statusStrip1 = null!;
        private ToolStripStatusLabel lblDurum = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            btnOrnekVeri = new Button();
            btnModelEgit = new Button();
            lblModelDurum = new Label();

            grpOnizleme = new GroupBox();
            pbGoruntu = new PictureBox();
            btnTekTahmin = new Button();
            btnTopluTahmin = new Button();

            grpSonuc = new GroupBox();
            lblTahminBaslik = new Label();
            lblTahminDeger = new Label();
            lblGuvenDeger = new Label();
            dgvSonuclar = new DataGridView();
            btnSonucKaydet = new Button();

            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();

            pnlUst.SuspendLayout();
            grpOnizleme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).BeginInit();
            grpSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSonuclar).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            pnlUst.BackColor = Color.FromArgb(240, 244, 249);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 64;
            pnlUst.Controls.Add(btnOrnekVeri);
            pnlUst.Controls.Add(btnModelEgit);
            pnlUst.Controls.Add(lblModelDurum);

            btnOrnekVeri.BackColor = Color.FromArgb(45, 108, 223);
            btnOrnekVeri.ForeColor = Color.White;
            btnOrnekVeri.FlatStyle = FlatStyle.Flat;
            btnOrnekVeri.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnOrnekVeri.Location = new Point(16, 14);
            btnOrnekVeri.Size = new Size(210, 36);
            btnOrnekVeri.Text = "1. Örnek Veri Seti Oluştur";
            btnOrnekVeri.UseVisualStyleBackColor = false;
            btnOrnekVeri.Click += BtnOrnekVeri_Click;

            btnModelEgit.BackColor = Color.FromArgb(25, 135, 84);
            btnModelEgit.ForeColor = Color.White;
            btnModelEgit.FlatStyle = FlatStyle.Flat;
            btnModelEgit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnModelEgit.Location = new Point(236, 14);
            btnModelEgit.Size = new Size(215, 36);
            btnModelEgit.Text = "2. Modeli Eğit (model.zip)";
            btnModelEgit.UseVisualStyleBackColor = false;
            btnModelEgit.Click += BtnModelEgit_Click;

            lblModelDurum.AutoSize = true;
            lblModelDurum.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblModelDurum.ForeColor = Color.FromArgb(60, 60, 60);
            lblModelDurum.Location = new Point(468, 23);
            lblModelDurum.Text = "Model Durumu: Kontrol ediliyor...";

            grpOnizleme.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpOnizleme.Location = new Point(16, 76);
            grpOnizleme.Size = new Size(445, 495);
            grpOnizleme.Text = "Seçilen Görüntü Önizleme";
            grpOnizleme.Controls.Add(pbGoruntu);
            grpOnizleme.Controls.Add(btnTekTahmin);
            grpOnizleme.Controls.Add(btnTopluTahmin);

            pbGoruntu.BackColor = Color.White;
            pbGoruntu.BorderStyle = BorderStyle.FixedSingle;
            pbGoruntu.Location = new Point(16, 30);
            pbGoruntu.Size = new Size(413, 395);
            pbGoruntu.SizeMode = PictureBoxSizeMode.Zoom;

            btnTekTahmin.BackColor = Color.FromArgb(13, 110, 253);
            btnTekTahmin.ForeColor = Color.White;
            btnTekTahmin.FlatStyle = FlatStyle.Flat;
            btnTekTahmin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTekTahmin.Location = new Point(16, 438);
            btnTekTahmin.Size = new Size(215, 40);
            btnTekTahmin.Text = "3. Görüntü Seç ve Tahmin Et";
            btnTekTahmin.UseVisualStyleBackColor = false;
            btnTekTahmin.Click += BtnTekTahmin_Click;

            btnTopluTahmin.BackColor = Color.FromArgb(108, 117, 125);
            btnTopluTahmin.ForeColor = Color.White;
            btnTopluTahmin.FlatStyle = FlatStyle.Flat;
            btnTopluTahmin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTopluTahmin.Location = new Point(239, 438);
            btnTopluTahmin.Size = new Size(190, 40);
            btnTopluTahmin.Text = "Klasörden Toplu Tahmin";
            btnTopluTahmin.UseVisualStyleBackColor = false;
            btnTopluTahmin.Click += BtnTopluTahmin_Click;

            grpSonuc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpSonuc.Location = new Point(475, 76);
            grpSonuc.Size = new Size(515, 495);
            grpSonuc.Text = "Tahmin Sonucu ve Güven Skorları";
            grpSonuc.Controls.Add(lblTahminBaslik);
            grpSonuc.Controls.Add(lblTahminDeger);
            grpSonuc.Controls.Add(lblGuvenDeger);
            grpSonuc.Controls.Add(dgvSonuclar);
            grpSonuc.Controls.Add(btnSonucKaydet);

            lblTahminBaslik.AutoSize = true;
            lblTahminBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblTahminBaslik.ForeColor = Color.DimGray;
            lblTahminBaslik.Location = new Point(16, 32);
            lblTahminBaslik.Text = "Tahmin Edilen Kategori:";

            lblTahminDeger.AutoSize = true;
            lblTahminDeger.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTahminDeger.ForeColor = Color.FromArgb(25, 135, 84);
            lblTahminDeger.Location = new Point(16, 54);
            lblTahminDeger.Text = "Henüz tahmin yapılmadı";

            lblGuvenDeger.AutoSize = true;
            lblGuvenDeger.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGuvenDeger.ForeColor = Color.FromArgb(33, 37, 41);
            lblGuvenDeger.Location = new Point(16, 94);
            lblGuvenDeger.Text = "Güven Skoru: -";

            dgvSonuclar.AllowUserToAddRows = false;
            dgvSonuclar.AllowUserToDeleteRows = false;
            dgvSonuclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSonuclar.BackgroundColor = Color.White;
            dgvSonuclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSonuclar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvSonuclar.Location = new Point(16, 130);
            dgvSonuclar.ReadOnly = true;
            dgvSonuclar.RowHeadersVisible = false;
            dgvSonuclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSonuclar.Size = new Size(483, 295);

            btnSonucKaydet.BackColor = Color.FromArgb(33, 37, 41);
            btnSonucKaydet.ForeColor = Color.White;
            btnSonucKaydet.FlatStyle = FlatStyle.Flat;
            btnSonucKaydet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSonucKaydet.Location = new Point(16, 438);
            btnSonucKaydet.Size = new Size(483, 40);
            btnSonucKaydet.Text = "Tahmin Sonuçlarını Dosyaya Kaydet (.txt)";
            btnSonucKaydet.UseVisualStyleBackColor = false;
            btnSonucKaydet.Click += BtnSonucKaydet_Click;

            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 581);
            statusStrip1.Size = new Size(1008, 22);
            lblDurum.Text = "Hazır.";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 603);
            Controls.Add(grpSonuc);
            Controls.Add(grpOnizleme);
            Controls.Add(pnlUst);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH 219 - ML.NET Görüntü Sınıflandırma Uygulaması";

            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            grpOnizleme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).EndInit();
            grpSonuc.ResumeLayout(false);
            grpSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSonuclar).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
