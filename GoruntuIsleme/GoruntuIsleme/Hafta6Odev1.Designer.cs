namespace GoruntuIsleme
{
    partial class Hafta6Odev1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblRozet;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnOncekiHafta;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Button btnSonrakiOdev;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label lblKontrolBaslik;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnUygula;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Label lblKatsayi;
        private System.Windows.Forms.Label lblKatsayiDeger;
        private System.Windows.Forms.TrackBar tbKatsayi;
        private System.Windows.Forms.Label lblSablon;
        private System.Windows.Forms.ComboBox cmbSablon;
        private System.Windows.Forms.CheckBox chkKenarGoster;
        private System.Windows.Forms.Panel pnlAnalizKutu;
        private System.Windows.Forms.Label lblAnalizMetin;
        private System.Windows.Forms.Panel pnlAltDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblFormulRozet;
        private System.Windows.Forms.Panel pnlKartOrijinal;
        private System.Windows.Forms.Label lblOrijinalBaslik;
        private System.Windows.Forms.Label lblBoyutRozet;
        private System.Windows.Forms.PictureBox pbOrijinal;
        private System.Windows.Forms.Panel pnlKartMean;
        private System.Windows.Forms.Label lblMeanBaslik;
        private System.Windows.Forms.Label lblMeanRozet;
        private System.Windows.Forms.PictureBox pbMean;
        private System.Windows.Forms.Panel pnlKartMedian;
        private System.Windows.Forms.Label lblMedianBaslik;
        private System.Windows.Forms.Label lblMedianRozet;
        private System.Windows.Forms.PictureBox pbMedian;
        private System.Windows.Forms.Panel pnlKartGauss;
        private System.Windows.Forms.Label lblGaussBaslik;
        private System.Windows.Forms.Label lblGaussRozet;
        private System.Windows.Forms.PictureBox pbGauss;

        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblRozet = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnOncekiHafta = new System.Windows.Forms.Button();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.btnSonrakiOdev = new System.Windows.Forms.Button();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.lblKontrolBaslik = new System.Windows.Forms.Label();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnUygula = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblKatsayi = new System.Windows.Forms.Label();
            this.lblKatsayiDeger = new System.Windows.Forms.Label();
            this.tbKatsayi = new System.Windows.Forms.TrackBar();
            this.lblSablon = new System.Windows.Forms.Label();
            this.cmbSablon = new System.Windows.Forms.ComboBox();
            this.chkKenarGoster = new System.Windows.Forms.CheckBox();
            this.pnlAnalizKutu = new System.Windows.Forms.Panel();
            this.lblAnalizMetin = new System.Windows.Forms.Label();
            this.pnlAltDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblFormulRozet = new System.Windows.Forms.Label();
            this.pnlKartOrijinal = new System.Windows.Forms.Panel();
            this.lblOrijinalBaslik = new System.Windows.Forms.Label();
            this.lblBoyutRozet = new System.Windows.Forms.Label();
            this.pbOrijinal = new System.Windows.Forms.PictureBox();
            this.pnlKartMean = new System.Windows.Forms.Panel();
            this.lblMeanBaslik = new System.Windows.Forms.Label();
            this.lblMeanRozet = new System.Windows.Forms.Label();
            this.pbMean = new System.Windows.Forms.PictureBox();
            this.pnlKartMedian = new System.Windows.Forms.Panel();
            this.lblMedianBaslik = new System.Windows.Forms.Label();
            this.lblMedianRozet = new System.Windows.Forms.Label();
            this.pbMedian = new System.Windows.Forms.PictureBox();
            this.pnlKartGauss = new System.Windows.Forms.Panel();
            this.lblGaussBaslik = new System.Windows.Forms.Label();
            this.lblGaussRozet = new System.Windows.Forms.Label();
            this.pbGauss = new System.Windows.Forms.PictureBox();

            this.pnlUst.SuspendLayout();
            this.pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbKatsayi)).BeginInit();
            this.pnlAnalizKutu.SuspendLayout();
            this.pnlAltDurum.SuspendLayout();
            this.pnlKartOrijinal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOrijinal)).BeginInit();
            this.pnlKartMean.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbMean)).BeginInit();
            this.pnlKartMedian.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbMedian)).BeginInit();
            this.pnlKartGauss.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGauss)).BeginInit();
            this.SuspendLayout();

            // Üst Bar
            this.pnlUst.BackColor = System.Drawing.Color.White;
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Size = new System.Drawing.Size(1280, 62);

            this.lblRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblRozet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblRozet.Location = new System.Drawing.Point(20, 17);
            this.lblRozet.Size = new System.Drawing.Size(125, 28);
            this.lblRozet.Text = "Hafta 6 • Ödev 1";
            this.lblRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBaslik.Location = new System.Drawing.Point(160, 18);
            this.lblBaslik.Text = "Unsharp Masking: Mean, Median ve Gauss ile Netleştirme";

            this.btnOncekiHafta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOncekiHafta.BackColor = System.Drawing.Color.White;
            this.btnOncekiHafta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOncekiHafta.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnOncekiHafta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOncekiHafta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOncekiHafta.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnOncekiHafta.Location = new System.Drawing.Point(910, 14);
            this.btnOncekiHafta.Size = new System.Drawing.Size(110, 34);
            this.btnOncekiHafta.Text = "← Hafta 5";
            this.btnOncekiHafta.UseVisualStyleBackColor = false;
            this.btnOncekiHafta.Click += new System.EventHandler(this.btnOncekiHafta_Click);

            this.btnAnaMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnaMenu.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnAnaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaMenu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAnaMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnAnaMenu.Location = new System.Drawing.Point(1030, 14);
            this.btnAnaMenu.Size = new System.Drawing.Size(105, 34);
            this.btnAnaMenu.Text = "Ana Menü";
            this.btnAnaMenu.UseVisualStyleBackColor = false;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);

            this.btnSonrakiOdev.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSonrakiOdev.BackColor = System.Drawing.Color.FromArgb(0, 153, 229);
            this.btnSonrakiOdev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSonrakiOdev.FlatAppearance.BorderSize = 0;
            this.btnSonrakiOdev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSonrakiOdev.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSonrakiOdev.ForeColor = System.Drawing.Color.White;
            this.btnSonrakiOdev.Location = new System.Drawing.Point(1145, 14);
            this.btnSonrakiOdev.Size = new System.Drawing.Size(110, 34);
            this.btnSonrakiOdev.Text = "Ödev 2 →";
            this.btnSonrakiOdev.UseVisualStyleBackColor = false;
            this.btnSonrakiOdev.Click += new System.EventHandler(this.btnSonrakiOdev_Click);

            this.pnlUst.Controls.Add(this.lblRozet);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.btnOncekiHafta);
            this.pnlUst.Controls.Add(this.btnAnaMenu);
            this.pnlUst.Controls.Add(this.btnSonrakiOdev);

            // Sağ Kontrol Paneli
            this.pnlSag.BackColor = System.Drawing.Color.White;
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSag.Location = new System.Drawing.Point(960, 62);
            this.pnlSag.Size = new System.Drawing.Size(320, 658);

            this.lblKontrolBaslik.AutoSize = true;
            this.lblKontrolBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKontrolBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblKontrolBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblKontrolBaslik.Text = "NETLEŞTİRME PARAMETRELERİ";

            this.btnResimSec.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.btnResimSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResimSec.FlatAppearance.BorderSize = 0;
            this.btnResimSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResimSec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResimSec.ForeColor = System.Drawing.Color.White;
            this.btnResimSec.Location = new System.Drawing.Point(18, 44);
            this.btnResimSec.Size = new System.Drawing.Size(283, 38);
            this.btnResimSec.Text = "📁 Fotoğraf Seç";
            this.btnResimSec.UseVisualStyleBackColor = false;
            this.btnResimSec.Click += new System.EventHandler(this.btnResimSec_Click);

            this.btnUygula.BackColor = System.Drawing.Color.FromArgb(0, 153, 229);
            this.btnUygula.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUygula.FlatAppearance.BorderSize = 0;
            this.btnUygula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUygula.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUygula.ForeColor = System.Drawing.Color.White;
            this.btnUygula.Location = new System.Drawing.Point(18, 90);
            this.btnUygula.Size = new System.Drawing.Size(175, 38);
            this.btnUygula.Text = "Netleştir";
            this.btnUygula.UseVisualStyleBackColor = false;
            this.btnUygula.Click += new System.EventHandler(this.btnUygula_Click);

            this.btnSifirla.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnSifirla.Location = new System.Drawing.Point(201, 90);
            this.btnSifirla.Size = new System.Drawing.Size(100, 38);
            this.btnSifirla.Text = "↻ Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.lblKatsayi.AutoSize = true;
            this.lblKatsayi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKatsayi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblKatsayi.Location = new System.Drawing.Point(18, 144);
            this.lblKatsayi.Text = "Netleştirme Ağırlığı (k):";

            this.lblKatsayiDeger.AutoSize = true;
            this.lblKatsayiDeger.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKatsayiDeger.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblKatsayiDeger.Location = new System.Drawing.Point(252, 144);
            this.lblKatsayiDeger.Text = "1.50";

            this.tbKatsayi.Location = new System.Drawing.Point(18, 164);
            this.tbKatsayi.Maximum = 40;
            this.tbKatsayi.Minimum = 5;
            this.tbKatsayi.Size = new System.Drawing.Size(283, 45);
            this.tbKatsayi.TickFrequency = 5;
            this.tbKatsayi.Value = 15;
            this.tbKatsayi.Scroll += new System.EventHandler(this.AyarDegisti);

            this.lblSablon.AutoSize = true;
            this.lblSablon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSablon.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSablon.Location = new System.Drawing.Point(18, 210);
            this.lblSablon.Text = "Bulanıklaştırma Şablonu:";

            this.cmbSablon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSablon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbSablon.Items.AddRange(new object[] {
                "3x3 Şablon",
                "5x5 Şablon",
                "7x7 Şablon"
            });
            this.cmbSablon.Location = new System.Drawing.Point(18, 232);
            this.cmbSablon.Size = new System.Drawing.Size(283, 25);
            this.cmbSablon.SelectedIndexChanged += new System.EventHandler(this.AyarDegisti);

            this.chkKenarGoster.AutoSize = true;
            this.chkKenarGoster.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkKenarGoster.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.chkKenarGoster.Location = new System.Drawing.Point(18, 268);
            this.chkKenarGoster.Text = "Sadece Kenar Görüntüsünü Göster (Orijinal − Bulanık)";
            this.chkKenarGoster.CheckedChanged += new System.EventHandler(this.AyarDegisti);

            this.pnlAnalizKutu.BackColor = System.Drawing.Color.FromArgb(235, 246, 252);
            this.pnlAnalizKutu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAnalizKutu.Location = new System.Drawing.Point(18, 300);
            this.pnlAnalizKutu.Padding = new System.Windows.Forms.Padding(10);
            this.pnlAnalizKutu.Size = new System.Drawing.Size(283, 336);

            this.lblAnalizMetin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAnalizMetin.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAnalizMetin.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblAnalizMetin.Text = "ANALİZ:";

            this.pnlAnalizKutu.Controls.Add(this.lblAnalizMetin);

            this.pnlSag.Controls.Add(this.lblKontrolBaslik);
            this.pnlSag.Controls.Add(this.btnResimSec);
            this.pnlSag.Controls.Add(this.btnUygula);
            this.pnlSag.Controls.Add(this.btnSifirla);
            this.pnlSag.Controls.Add(this.lblKatsayi);
            this.pnlSag.Controls.Add(this.lblKatsayiDeger);
            this.pnlSag.Controls.Add(this.tbKatsayi);
            this.pnlSag.Controls.Add(this.lblSablon);
            this.pnlSag.Controls.Add(this.cmbSablon);
            this.pnlSag.Controls.Add(this.chkKenarGoster);
            this.pnlSag.Controls.Add(this.pnlAnalizKutu);

            // Alt Durum Çubuğu
            this.pnlAltDurum.BackColor = System.Drawing.Color.White;
            this.pnlAltDurum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAltDurum.Location = new System.Drawing.Point(18, 650);
            this.pnlAltDurum.Size = new System.Drawing.Size(925, 48);

            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblDurum.Location = new System.Drawing.Point(14, 14);
            this.lblDurum.Text = "Hazır.";

            this.lblFormulRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblFormulRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFormulRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblFormulRozet.Location = new System.Drawing.Point(710, 10);
            this.lblFormulRozet.Size = new System.Drawing.Size(200, 26);
            this.lblFormulRozet.Text = "Net = Orijinal + k·(Orijinal − Bulanık)";
            this.lblFormulRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlAltDurum.Controls.Add(this.lblDurum);
            this.pnlAltDurum.Controls.Add(this.lblFormulRozet);

            // Kart 1 (Sol Üst): Orijinal Görüntü
            this.pnlKartOrijinal.BackColor = System.Drawing.Color.White;
            this.pnlKartOrijinal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartOrijinal.Location = new System.Drawing.Point(18, 76);
            this.pnlKartOrijinal.Size = new System.Drawing.Size(454, 276);

            this.lblOrijinalBaslik.AutoSize = true;
            this.lblOrijinalBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOrijinalBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblOrijinalBaslik.Text = "1. Orijinal Görüntü";

            this.lblBoyutRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblBoyutRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBoyutRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblBoyutRozet.Location = new System.Drawing.Point(355, 8);
            this.lblBoyutRozet.Size = new System.Drawing.Size(86, 22);
            this.lblBoyutRozet.Text = "360×240";
            this.lblBoyutRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbOrijinal.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbOrijinal.Location = new System.Drawing.Point(12, 36);
            this.pbOrijinal.Size = new System.Drawing.Size(428, 226);
            this.pbOrijinal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlKartOrijinal.Controls.Add(this.lblOrijinalBaslik);
            this.pnlKartOrijinal.Controls.Add(this.lblBoyutRozet);
            this.pnlKartOrijinal.Controls.Add(this.pbOrijinal);

            // Kart 2 (Sağ Üst): Mean ile Netleştirme
            this.pnlKartMean.BackColor = System.Drawing.Color.White;
            this.pnlKartMean.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartMean.Location = new System.Drawing.Point(488, 76);
            this.pnlKartMean.Size = new System.Drawing.Size(454, 276);

            this.lblMeanBaslik.AutoSize = true;
            this.lblMeanBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMeanBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblMeanBaslik.Text = "2. Mean Tabanlı Netleştirme";

            this.lblMeanRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblMeanRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMeanRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblMeanRozet.Location = new System.Drawing.Point(345, 8);
            this.lblMeanRozet.Size = new System.Drawing.Size(96, 22);
            this.lblMeanRozet.Text = "Mean • 0 ms";
            this.lblMeanRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbMean.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbMean.Location = new System.Drawing.Point(12, 36);
            this.pbMean.Size = new System.Drawing.Size(428, 226);
            this.pbMean.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlKartMean.Controls.Add(this.lblMeanBaslik);
            this.pnlKartMean.Controls.Add(this.lblMeanRozet);
            this.pnlKartMean.Controls.Add(this.pbMean);

            // Kart 3 (Sol Alt): Median ile Netleştirme
            this.pnlKartMedian.BackColor = System.Drawing.Color.White;
            this.pnlKartMedian.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartMedian.Location = new System.Drawing.Point(18, 362);
            this.pnlKartMedian.Size = new System.Drawing.Size(454, 276);

            this.lblMedianBaslik.AutoSize = true;
            this.lblMedianBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMedianBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblMedianBaslik.Text = "3. Median Tabanlı Netleştirme";

            this.lblMedianRozet.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblMedianRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMedianRozet.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblMedianRozet.Location = new System.Drawing.Point(338, 8);
            this.lblMedianRozet.Size = new System.Drawing.Size(103, 22);
            this.lblMedianRozet.Text = "Median • 0 ms";
            this.lblMedianRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbMedian.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbMedian.Location = new System.Drawing.Point(12, 36);
            this.pbMedian.Size = new System.Drawing.Size(428, 226);
            this.pbMedian.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlKartMedian.Controls.Add(this.lblMedianBaslik);
            this.pnlKartMedian.Controls.Add(this.lblMedianRozet);
            this.pnlKartMedian.Controls.Add(this.pbMedian);

            // Kart 4 (Sağ Alt): Gauss ile Netleştirme
            this.pnlKartGauss.BackColor = System.Drawing.Color.White;
            this.pnlKartGauss.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartGauss.Location = new System.Drawing.Point(488, 362);
            this.pnlKartGauss.Size = new System.Drawing.Size(454, 276);

            this.lblGaussBaslik.AutoSize = true;
            this.lblGaussBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGaussBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblGaussBaslik.Text = "4. Gauss Tabanlı Netleştirme";

            this.lblGaussRozet.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.lblGaussRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblGaussRozet.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblGaussRozet.Location = new System.Drawing.Point(342, 8);
            this.lblGaussRozet.Size = new System.Drawing.Size(99, 22);
            this.lblGaussRozet.Text = "Gauss • 0 ms";
            this.lblGaussRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbGauss.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbGauss.Location = new System.Drawing.Point(12, 36);
            this.pbGauss.Size = new System.Drawing.Size(428, 226);
            this.pbGauss.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlKartGauss.Controls.Add(this.lblGaussBaslik);
            this.pnlKartGauss.Controls.Add(this.lblGaussRozet);
            this.pnlKartGauss.Controls.Add(this.pbGauss);

            // Ana Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlKartGauss);
            this.Controls.Add(this.pnlKartMedian);
            this.Controls.Add(this.pnlKartMean);
            this.Controls.Add(this.pnlKartOrijinal);
            this.Controls.Add(this.pnlAltDurum);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Hafta6Odev1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hafta 6 - Ödev 1 | Mean, Median ve Gauss ile Unsharp Masking Netleştirme";

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbKatsayi)).EndInit();
            this.pnlAnalizKutu.ResumeLayout(false);
            this.pnlAltDurum.ResumeLayout(false);
            this.pnlAltDurum.PerformLayout();
            this.pnlKartOrijinal.ResumeLayout(false);
            this.pnlKartOrijinal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOrijinal)).EndInit();
            this.pnlKartMean.ResumeLayout(false);
            this.pnlKartMean.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbMean)).EndInit();
            this.pnlKartMedian.ResumeLayout(false);
            this.pnlKartMedian.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbMedian)).EndInit();
            this.pnlKartGauss.ResumeLayout(false);
            this.pnlKartGauss.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGauss)).EndInit();
            this.ResumeLayout(false);
        }
    }
}