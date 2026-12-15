namespace GoruntuIsleme
{
    partial class Hafta5Odev6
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
        private System.Windows.Forms.Button btnOncekiOdev;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Button btnSonrakiOdev;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label lblKontrolBaslik;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Label lblBoyut;
        private System.Windows.Forms.Label lblBoyutDeger;
        private System.Windows.Forms.TrackBar tbFircaCap;
        private System.Windows.Forms.Label lblSekil;
        private System.Windows.Forms.ComboBox cmbSekil;
        private System.Windows.Forms.Label lblKenar;
        private System.Windows.Forms.ComboBox cmbKenar;
        private System.Windows.Forms.Label lblYogunluk;
        private System.Windows.Forms.ComboBox cmbYogunluk;
        private System.Windows.Forms.Label lblAlgoritma;
        private System.Windows.Forms.ComboBox cmbAlgoritma;
        private System.Windows.Forms.Panel pnlBilgiKutu;
        private System.Windows.Forms.Label lblBilgiMetin;
        private System.Windows.Forms.Panel pnlAltDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblFircaRozet;
        private System.Windows.Forms.Panel pnlKartOrijinal;
        private System.Windows.Forms.Label lblOrijinalBaslik;
        private System.Windows.Forms.Label lblResimBoyutRozet;
        private System.Windows.Forms.PictureBox pbOrijinal;
        private System.Windows.Forms.Panel pnlKartTuval;
        private System.Windows.Forms.Label lblTuvalBaslik;
        private System.Windows.Forms.Label lblAktifModRozet;
        private System.Windows.Forms.PictureBox pbTuval;

        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblRozet = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnOncekiOdev = new System.Windows.Forms.Button();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.btnSonrakiOdev = new System.Windows.Forms.Button();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.lblKontrolBaslik = new System.Windows.Forms.Label();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblBoyut = new System.Windows.Forms.Label();
            this.lblBoyutDeger = new System.Windows.Forms.Label();
            this.tbFircaCap = new System.Windows.Forms.TrackBar();
            this.lblSekil = new System.Windows.Forms.Label();
            this.cmbSekil = new System.Windows.Forms.ComboBox();
            this.lblKenar = new System.Windows.Forms.Label();
            this.cmbKenar = new System.Windows.Forms.ComboBox();
            this.lblYogunluk = new System.Windows.Forms.Label();
            this.cmbYogunluk = new System.Windows.Forms.ComboBox();
            this.lblAlgoritma = new System.Windows.Forms.Label();
            this.cmbAlgoritma = new System.Windows.Forms.ComboBox();
            this.pnlBilgiKutu = new System.Windows.Forms.Panel();
            this.lblBilgiMetin = new System.Windows.Forms.Label();
            this.pnlAltDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblFircaRozet = new System.Windows.Forms.Label();
            this.pnlKartOrijinal = new System.Windows.Forms.Panel();
            this.lblOrijinalBaslik = new System.Windows.Forms.Label();
            this.lblResimBoyutRozet = new System.Windows.Forms.Label();
            this.pbOrijinal = new System.Windows.Forms.PictureBox();
            this.pnlKartTuval = new System.Windows.Forms.Panel();
            this.lblTuvalBaslik = new System.Windows.Forms.Label();
            this.lblAktifModRozet = new System.Windows.Forms.Label();
            this.pbTuval = new System.Windows.Forms.PictureBox();

            this.pnlUst.SuspendLayout();
            this.pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbFircaCap)).BeginInit();
            this.pnlBilgiKutu.SuspendLayout();
            this.pnlAltDurum.SuspendLayout();
            this.pnlKartOrijinal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOrijinal)).BeginInit();
            this.pnlKartTuval.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTuval)).BeginInit();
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
            this.lblRozet.Text = "Hafta 5 • Ödev 6";
            this.lblRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBaslik.Location = new System.Drawing.Point(160, 18);
            this.lblBaslik.Text = "İnteraktif Blur Tool (Bulanıklaştırma Fırçası)";

            this.btnOncekiOdev.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnOncekiOdev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOncekiOdev.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnOncekiOdev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOncekiOdev.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOncekiOdev.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnOncekiOdev.Location = new System.Drawing.Point(915, 14);
            this.btnOncekiOdev.Size = new System.Drawing.Size(105, 34);
            this.btnOncekiOdev.Text = "← Ödev 5";
            this.btnOncekiOdev.UseVisualStyleBackColor = false;
            this.btnOncekiOdev.Click += new System.EventHandler(this.btnOncekiOdev_Click);

            this.btnAnaMenu.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnAnaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaMenu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAnaMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnAnaMenu.Location = new System.Drawing.Point(1028, 14);
            this.btnAnaMenu.Size = new System.Drawing.Size(105, 34);
            this.btnAnaMenu.Text = "Ana Menü";
            this.btnAnaMenu.UseVisualStyleBackColor = false;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);

            this.btnSonrakiOdev.BackColor = System.Drawing.Color.FromArgb(0, 153, 229);
            this.btnSonrakiOdev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSonrakiOdev.FlatAppearance.BorderSize = 0;
            this.btnSonrakiOdev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSonrakiOdev.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSonrakiOdev.ForeColor = System.Drawing.Color.White;
            this.btnSonrakiOdev.Location = new System.Drawing.Point(1141, 14);
            this.btnSonrakiOdev.Size = new System.Drawing.Size(114, 34);
            this.btnSonrakiOdev.Text = "Ödev 7 →";
            this.btnSonrakiOdev.UseVisualStyleBackColor = false;
            this.btnSonrakiOdev.Click += new System.EventHandler(this.btnSonrakiOdev_Click);

            this.pnlUst.Controls.Add(this.lblRozet);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.btnOncekiOdev);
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
            this.lblKontrolBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblKontrolBaslik.Text = "FIRÇA AYARLARI (BLUR TOOL)";

            this.btnResimSec.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.btnResimSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResimSec.FlatAppearance.BorderSize = 0;
            this.btnResimSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResimSec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResimSec.ForeColor = System.Drawing.Color.White;
            this.btnResimSec.Location = new System.Drawing.Point(18, 40);
            this.btnResimSec.Size = new System.Drawing.Size(175, 36);
            this.btnResimSec.Text = "📁 Fotoğraf Seç";
            this.btnResimSec.UseVisualStyleBackColor = false;
            this.btnResimSec.Click += new System.EventHandler(this.btnResimSec_Click);

            this.btnSifirla.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnSifirla.Location = new System.Drawing.Point(201, 40);
            this.btnSifirla.Size = new System.Drawing.Size(100, 36);
            this.btnSifirla.Text = "↻ Temizle";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            // Size (Çap)
            this.lblBoyut.AutoSize = true;
            this.lblBoyut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBoyut.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBoyut.Location = new System.Drawing.Point(18, 88);
            this.lblBoyut.Text = "Size (Fırça Çapı):";

            this.lblBoyutDeger.AutoSize = true;
            this.lblBoyutDeger.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBoyutDeger.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblBoyutDeger.Location = new System.Drawing.Point(252, 88);
            this.lblBoyutDeger.Text = "48 px";

            this.tbFircaCap.Location = new System.Drawing.Point(18, 108);
            this.tbFircaCap.Maximum = 110;
            this.tbFircaCap.Minimum = 16;
            this.tbFircaCap.Size = new System.Drawing.Size(283, 45);
            this.tbFircaCap.TickFrequency = 10;
            this.tbFircaCap.Value = 48;
            this.tbFircaCap.Scroll += new System.EventHandler(this.AyarDegisti);

            // Shape (Daire / Kare)
            this.lblSekil.AutoSize = true;
            this.lblSekil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSekil.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSekil.Location = new System.Drawing.Point(18, 152);
            this.lblSekil.Text = "Shape (Fırça Şekli):";

            this.cmbSekil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSekil.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSekil.Items.AddRange(new object[] { "Daire (Circle)", "Kare (Square)" });
            this.cmbSekil.Location = new System.Drawing.Point(18, 172);
            this.cmbSekil.Size = new System.Drawing.Size(283, 25);
            this.cmbSekil.SelectedIndexChanged += new System.EventHandler(this.AyarDegisti);

            // Edge (%100 / %50 Feathering)
            this.lblKenar.AutoSize = true;
            this.lblKenar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKenar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKenar.Location = new System.Drawing.Point(18, 206);
            this.lblKenar.Text = "Edge (Kenar Yumuşatma / Feathering):";

            this.cmbKenar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKenar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbKenar.Items.AddRange(new object[] {
                "%100 Sert Kenar (Tam Etki)",
                "%50 Yumuşak Geçiş (Feathering)"
            });
            this.cmbKenar.Location = new System.Drawing.Point(18, 226);
            this.cmbKenar.Size = new System.Drawing.Size(283, 25);
            this.cmbKenar.SelectedIndexChanged += new System.EventHandler(this.AyarDegisti);

            // Intensity (3x3 .. 7x7)
            this.lblYogunluk.AutoSize = true;
            this.lblYogunluk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYogunluk.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblYogunluk.Location = new System.Drawing.Point(18, 260);
            this.lblYogunluk.Text = "Intensity (Şablon Boyutu):";

            this.cmbYogunluk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYogunluk.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbYogunluk.Items.AddRange(new object[] {
                "3x3 Şablon (Hafif)",
                "5x5 Şablon (Orta)",
                "7x7 Şablon (Güçlü)"
            });
            this.cmbYogunluk.Location = new System.Drawing.Point(18, 280);
            this.cmbYogunluk.Size = new System.Drawing.Size(283, 25);
            this.cmbYogunluk.SelectedIndexChanged += new System.EventHandler(this.AyarDegisti);

            // Algoritma (Mean / Median / Gauss)
            this.lblAlgoritma.AutoSize = true;
            this.lblAlgoritma.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlgoritma.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAlgoritma.Location = new System.Drawing.Point(18, 314);
            this.lblAlgoritma.Text = "Bulanıklaştırma Algoritması:";

            this.cmbAlgoritma.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgoritma.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbAlgoritma.Items.AddRange(new object[] {
                "Mean (Ortalama)",
                "Median (Ortanca)",
                "Gauss (Gaussian)"
            });
            this.cmbAlgoritma.Location = new System.Drawing.Point(18, 334);
            this.cmbAlgoritma.Size = new System.Drawing.Size(283, 25);
            this.cmbAlgoritma.SelectedIndexChanged += new System.EventHandler(this.AyarDegisti);

            // Bilgi Kutusu
            this.pnlBilgiKutu.BackColor = System.Drawing.Color.FromArgb(235, 246, 252);
            this.pnlBilgiKutu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBilgiKutu.Location = new System.Drawing.Point(18, 372);
            this.pnlBilgiKutu.Padding = new System.Windows.Forms.Padding(10);
            this.pnlBilgiKutu.Size = new System.Drawing.Size(283, 264);

            this.lblBilgiMetin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBilgiMetin.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBilgiMetin.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBilgiMetin.Text =
                "KULLANIM:\r\n" +
                "• Sağ karttaki tuval üzerinde farenin sol tuşuna basılı tutup gezdirerek istediğiniz yerleri bulanıklaştırın.\r\n\r\n" +
                "PARAMETRE AÇIKLAMALARI:\r\n" +
                "• Size: Fırça çapını piksel cinsinden ayarlar.\r\n" +
                "• Shape: Dairesel veya karesel fırça ucu seçer.\r\n" +
                "• Edge (%50 Feathering): Fırça merkezinde %100 etki uygularken kenarlara doğru yumuşak geçiş (alpha harmanlama) sağlar.";

            this.pnlBilgiKutu.Controls.Add(this.lblBilgiMetin);

            this.pnlSag.Controls.Add(this.lblKontrolBaslik);
            this.pnlSag.Controls.Add(this.btnResimSec);
            this.pnlSag.Controls.Add(this.btnSifirla);
            this.pnlSag.Controls.Add(this.lblBoyut);
            this.pnlSag.Controls.Add(this.lblBoyutDeger);
            this.pnlSag.Controls.Add(this.tbFircaCap);
            this.pnlSag.Controls.Add(this.lblSekil);
            this.pnlSag.Controls.Add(this.cmbSekil);
            this.pnlSag.Controls.Add(this.lblKenar);
            this.pnlSag.Controls.Add(this.cmbKenar);
            this.pnlSag.Controls.Add(this.lblYogunluk);
            this.pnlSag.Controls.Add(this.cmbYogunluk);
            this.pnlSag.Controls.Add(this.lblAlgoritma);
            this.pnlSag.Controls.Add(this.cmbAlgoritma);
            this.pnlSag.Controls.Add(this.pnlBilgiKutu);

            // Alt Durum Çubuğu
            this.pnlAltDurum.BackColor = System.Drawing.Color.White;
            this.pnlAltDurum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAltDurum.Location = new System.Drawing.Point(18, 650);
            this.pnlAltDurum.Size = new System.Drawing.Size(925, 48);

            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblDurum.Location = new System.Drawing.Point(14, 14);
            this.lblDurum.Text = "Sağ karttaki resmin üzerinde mouse sol tuşuna basılı tutarak fırçayı gezdirin.";

            this.lblFircaRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblFircaRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFircaRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblFircaRozet.Location = new System.Drawing.Point(760, 10);
            this.lblFircaRozet.Size = new System.Drawing.Size(150, 26);
            this.lblFircaRozet.Text = "Daire • 48px • %50";
            this.lblFircaRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlAltDurum.Controls.Add(this.lblDurum);
            this.pnlAltDurum.Controls.Add(this.lblFircaRozet);

            // Sol Kart: Orijinal Referans
            this.pnlKartOrijinal.BackColor = System.Drawing.Color.White;
            this.pnlKartOrijinal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartOrijinal.Location = new System.Drawing.Point(18, 78);
            this.pnlKartOrijinal.Size = new System.Drawing.Size(454, 558);

            this.lblOrijinalBaslik.AutoSize = true;
            this.lblOrijinalBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOrijinalBaslik.Location = new System.Drawing.Point(12, 12);
            this.lblOrijinalBaslik.Text = "1. Orijinal Referans Görüntü";

            this.lblResimBoyutRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblResimBoyutRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblResimBoyutRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblResimBoyutRozet.Location = new System.Drawing.Point(362, 9);
            this.lblResimBoyutRozet.Size = new System.Drawing.Size(78, 22);
            this.lblResimBoyutRozet.Text = "400×460";
            this.lblResimBoyutRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbOrijinal.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbOrijinal.Location = new System.Drawing.Point(12, 40);
            this.pbOrijinal.Size = new System.Drawing.Size(428, 504);
            this.pbOrijinal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlKartOrijinal.Controls.Add(this.lblOrijinalBaslik);
            this.pnlKartOrijinal.Controls.Add(this.lblResimBoyutRozet);
            this.pnlKartOrijinal.Controls.Add(this.pbOrijinal);

            // Sağ Kart: İnteraktif Fırça Tuvali
            this.pnlKartTuval.BackColor = System.Drawing.Color.White;
            this.pnlKartTuval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartTuval.Location = new System.Drawing.Point(488, 78);
            this.pnlKartTuval.Size = new System.Drawing.Size(454, 558);

            this.lblTuvalBaslik.AutoSize = true;
            this.lblTuvalBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTuvalBaslik.Location = new System.Drawing.Point(12, 12);
            this.lblTuvalBaslik.Text = "2. Blur Tool Tuvali (Basılı Tut ve Gezdir)";

            this.lblAktifModRozet.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblAktifModRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAktifModRozet.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblAktifModRozet.Location = new System.Drawing.Point(342, 9);
            this.lblAktifModRozet.Size = new System.Drawing.Size(98, 22);
            this.lblAktifModRozet.Text = "Mean • 5x5";
            this.lblAktifModRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbTuval.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbTuval.Cursor = System.Windows.Forms.Cursors.Cross;
            this.pbTuval.Location = new System.Drawing.Point(12, 40);
            this.pbTuval.Size = new System.Drawing.Size(428, 504);
            this.pbTuval.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTuval.Paint += new System.Windows.Forms.PaintEventHandler(this.pbTuval_Paint);
            this.pbTuval.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbTuval_MouseDown);
            this.pbTuval.MouseLeave += new System.EventHandler(this.pbTuval_MouseLeave);
            this.pbTuval.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbTuval_MouseMove);
            this.pbTuval.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbTuval_MouseUp);

            this.pnlKartTuval.Controls.Add(this.lblTuvalBaslik);
            this.pnlKartTuval.Controls.Add(this.lblAktifModRozet);
            this.pnlKartTuval.Controls.Add(this.pbTuval);

            // Ana Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlKartTuval);
            this.Controls.Add(this.pnlKartOrijinal);
            this.Controls.Add(this.pnlAltDurum);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Hafta5Odev6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hafta 5 - Ödev 6 | İnteraktif Blur Tool (Bulanıklaştırma Fırçası)";

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbFircaCap)).EndInit();
            this.pnlBilgiKutu.ResumeLayout(false);
            this.pnlAltDurum.ResumeLayout(false);
            this.pnlAltDurum.PerformLayout();
            this.pnlKartOrijinal.ResumeLayout(false);
            this.pnlKartOrijinal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOrijinal)).EndInit();
            this.pnlKartTuval.ResumeLayout(false);
            this.pnlKartTuval.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTuval)).EndInit();
            this.ResumeLayout(false);
        }
    }
}