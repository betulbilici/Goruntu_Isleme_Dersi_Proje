namespace GoruntuIsleme
{
    partial class Hafta5Odev8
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
        private System.Windows.Forms.Button btnBasadon;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label lblKontrolBaslik;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Label lblKatman;
        private System.Windows.Forms.ComboBox cmbPiramitBoyut;
        private System.Windows.Forms.Label lblYapiTipi;
        private System.Windows.Forms.ComboBox cmbYapiTipi;
        private System.Windows.Forms.Panel pnlMatrisKutu;
        private System.Windows.Forms.Label lblMatrisBaslik;
        private System.Windows.Forms.Label lblMatrisDegerler;
        private System.Windows.Forms.Panel pnlAltDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblKatmanRozet;
        private System.Windows.Forms.Panel pnlKartOrijinal;
        private System.Windows.Forms.Label lblOrijinalBaslik;
        private System.Windows.Forms.Label lblBoyutRozet;
        private System.Windows.Forms.PictureBox pbOrijinal;
        private System.Windows.Forms.Panel pnlKartSonuc;
        private System.Windows.Forms.Label lblSonucBaslik;
        private System.Windows.Forms.Label lblPiramitRozet;
        private System.Windows.Forms.PictureBox pbSonuc;

        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblRozet = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnOncekiOdev = new System.Windows.Forms.Button();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.btnBasadon = new System.Windows.Forms.Button();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.lblKontrolBaslik = new System.Windows.Forms.Label();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblKatman = new System.Windows.Forms.Label();
            this.cmbPiramitBoyut = new System.Windows.Forms.ComboBox();
            this.lblYapiTipi = new System.Windows.Forms.Label();
            this.cmbYapiTipi = new System.Windows.Forms.ComboBox();
            this.pnlMatrisKutu = new System.Windows.Forms.Panel();
            this.lblMatrisBaslik = new System.Windows.Forms.Label();
            this.lblMatrisDegerler = new System.Windows.Forms.Label();
            this.pnlAltDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblKatmanRozet = new System.Windows.Forms.Label();
            this.pnlKartOrijinal = new System.Windows.Forms.Panel();
            this.lblOrijinalBaslik = new System.Windows.Forms.Label();
            this.lblBoyutRozet = new System.Windows.Forms.Label();
            this.pbOrijinal = new System.Windows.Forms.PictureBox();
            this.pnlKartSonuc = new System.Windows.Forms.Panel();
            this.lblSonucBaslik = new System.Windows.Forms.Label();
            this.lblPiramitRozet = new System.Windows.Forms.Label();
            this.pbSonuc = new System.Windows.Forms.PictureBox();

            this.pnlUst.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.pnlMatrisKutu.SuspendLayout();
            this.pnlAltDurum.SuspendLayout();
            this.pnlKartOrijinal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOrijinal)).BeginInit();
            this.pnlKartSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSonuc)).BeginInit();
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
            this.lblRozet.Text = "Hafta 5 • Ödev 8";
            this.lblRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBaslik.Location = new System.Drawing.Point(160, 18);
            this.lblBaslik.Text = "Piramit Şablon (1, 3, 5, 7 Doğrusal Ağırlıklı Katmanlar) Filtresi";

            this.btnOncekiOdev.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnOncekiOdev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOncekiOdev.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnOncekiOdev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOncekiOdev.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOncekiOdev.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnOncekiOdev.Location = new System.Drawing.Point(910, 14);
            this.btnOncekiOdev.Size = new System.Drawing.Size(105, 34);
            this.btnOncekiOdev.Text = "← Ödev 7";
            this.btnOncekiOdev.UseVisualStyleBackColor = false;
            this.btnOncekiOdev.Click += new System.EventHandler(this.btnOncekiOdev_Click);

            this.btnAnaMenu.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnAnaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaMenu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAnaMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnAnaMenu.Location = new System.Drawing.Point(1023, 14);
            this.btnAnaMenu.Size = new System.Drawing.Size(105, 34);
            this.btnAnaMenu.Text = "Ana Menü";
            this.btnAnaMenu.UseVisualStyleBackColor = false;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);

            this.btnBasadon.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnBasadon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBasadon.FlatAppearance.BorderSize = 0;
            this.btnBasadon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBasadon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBasadon.ForeColor = System.Drawing.Color.White;
            this.btnBasadon.Location = new System.Drawing.Point(1136, 14);
            this.btnBasadon.Size = new System.Drawing.Size(120, 34);
            this.btnBasadon.Text = "↺ Ödev 1'e Dön";
            this.btnBasadon.UseVisualStyleBackColor = false;
            this.btnBasadon.Click += new System.EventHandler(this.btnBasadon_Click);

            this.pnlUst.Controls.Add(this.lblRozet);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.btnOncekiOdev);
            this.pnlUst.Controls.Add(this.btnAnaMenu);
            this.pnlUst.Controls.Add(this.btnBasadon);

            // Sağ Kontrol Paneli
            this.pnlSag.BackColor = System.Drawing.Color.White;
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSag.Location = new System.Drawing.Point(960, 62);
            this.pnlSag.Size = new System.Drawing.Size(320, 658);

            this.lblKontrolBaslik.AutoSize = true;
            this.lblKontrolBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKontrolBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblKontrolBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblKontrolBaslik.Text = "PİRAMİT ŞABLON PARAMETRELERİ";

            this.btnResimSec.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.btnResimSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResimSec.FlatAppearance.BorderSize = 0;
            this.btnResimSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResimSec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResimSec.ForeColor = System.Drawing.Color.White;
            this.btnResimSec.Location = new System.Drawing.Point(18, 44);
            this.btnResimSec.Size = new System.Drawing.Size(175, 38);
            this.btnResimSec.Text = "📁 Fotoğraf Seç";
            this.btnResimSec.UseVisualStyleBackColor = false;
            this.btnResimSec.Click += new System.EventHandler(this.btnResimSec_Click);

            this.btnSifirla.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnSifirla.Location = new System.Drawing.Point(201, 44);
            this.btnSifirla.Size = new System.Drawing.Size(100, 38);
            this.btnSifirla.Text = "↻ Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.lblKatman.AutoSize = true;
            this.lblKatman.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKatman.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKatman.Location = new System.Drawing.Point(18, 96);
            this.lblKatman.Text = "Piramit Katman Boyutu:";

            this.cmbPiramitBoyut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPiramitBoyut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbPiramitBoyut.Items.AddRange(new object[] {
                "7x7 Piramit (Katmanlar: 1, 3, 5, 7)",
                "5x5 Piramit (Katmanlar: 1, 3, 5)",
                "3x3 Piramit (Katmanlar: 1, 3)"
            });
            this.cmbPiramitBoyut.Location = new System.Drawing.Point(18, 118);
            this.cmbPiramitBoyut.Size = new System.Drawing.Size(283, 25);
            this.cmbPiramitBoyut.SelectedIndexChanged += new System.EventHandler(this.AyarDegisti);

            this.lblYapiTipi.AutoSize = true;
            this.lblYapiTipi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYapiTipi.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblYapiTipi.Location = new System.Drawing.Point(18, 154);
            this.lblYapiTipi.Text = "Ağırlık Dağılım Modeli:";

            this.cmbYapiTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYapiTipi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbYapiTipi.Items.AddRange(new object[] {
                "İç İçe Katmanlı Piramit (1, 3, 5, 7)",
                "Ayrılabilir Dış Çarpım (v × vᵀ)"
            });
            this.cmbYapiTipi.Location = new System.Drawing.Point(18, 176);
            this.cmbYapiTipi.Size = new System.Drawing.Size(283, 25);
            this.cmbYapiTipi.SelectedIndexChanged += new System.EventHandler(this.AyarDegisti);

            this.pnlMatrisKutu.BackColor = System.Drawing.Color.FromArgb(235, 246, 252);
            this.pnlMatrisKutu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMatrisKutu.Location = new System.Drawing.Point(18, 214);
            this.pnlMatrisKutu.Padding = new System.Windows.Forms.Padding(10);
            this.pnlMatrisKutu.Size = new System.Drawing.Size(283, 422);

            this.lblMatrisBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMatrisBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMatrisBaslik.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblMatrisBaslik.Size = new System.Drawing.Size(261, 24);
            this.lblMatrisBaslik.Text = "PİRAMİT AĞIRLIK MATRİSİ:";

            this.lblMatrisDegerler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMatrisDegerler.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.lblMatrisDegerler.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblMatrisDegerler.Text = "";

            this.pnlMatrisKutu.Controls.Add(this.lblMatrisDegerler);
            this.pnlMatrisKutu.Controls.Add(this.lblMatrisBaslik);

            this.pnlSag.Controls.Add(this.lblKontrolBaslik);
            this.pnlSag.Controls.Add(this.btnResimSec);
            this.pnlSag.Controls.Add(this.btnSifirla);
            this.pnlSag.Controls.Add(this.lblKatman);
            this.pnlSag.Controls.Add(this.cmbPiramitBoyut);
            this.pnlSag.Controls.Add(this.lblYapiTipi);
            this.pnlSag.Controls.Add(this.cmbYapiTipi);
            this.pnlSag.Controls.Add(this.pnlMatrisKutu);

            // Alt Durum Çubuğu
            this.pnlAltDurum.BackColor = System.Drawing.Color.White;
            this.pnlAltDurum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAltDurum.Location = new System.Drawing.Point(18, 650);
            this.pnlAltDurum.Size = new System.Drawing.Size(925, 48);

            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblDurum.Location = new System.Drawing.Point(14, 14);
            this.lblDurum.Text = "Piramit çekirdeği merkeze doğru doğrusal (1 → 3 → 5 → 7) artarak konvolüsyon uygular.";

            this.lblKatmanRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblKatmanRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKatmanRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblKatmanRozet.Location = new System.Drawing.Point(775, 10);
            this.lblKatmanRozet.Size = new System.Drawing.Size(135, 26);
            this.lblKatmanRozet.Text = "Katman: 1-3-5-7";
            this.lblKatmanRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlAltDurum.Controls.Add(this.lblDurum);
            this.pnlAltDurum.Controls.Add(this.lblKatmanRozet);

            // Sol Kart: Orijinal
            this.pnlKartOrijinal.BackColor = System.Drawing.Color.White;
            this.pnlKartOrijinal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartOrijinal.Location = new System.Drawing.Point(18, 78);
            this.pnlKartOrijinal.Size = new System.Drawing.Size(454, 558);

            this.lblOrijinalBaslik.AutoSize = true;
            this.lblOrijinalBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOrijinalBaslik.Location = new System.Drawing.Point(12, 12);
            this.lblOrijinalBaslik.Text = "1. Orijinal Görüntü";

            this.lblBoyutRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblBoyutRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBoyutRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblBoyutRozet.Location = new System.Drawing.Point(362, 9);
            this.lblBoyutRozet.Size = new System.Drawing.Size(78, 22);
            this.lblBoyutRozet.Text = "380×420";
            this.lblBoyutRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbOrijinal.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbOrijinal.Location = new System.Drawing.Point(12, 40);
            this.pbOrijinal.Size = new System.Drawing.Size(428, 504);
            this.pbOrijinal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlKartOrijinal.Controls.Add(this.lblOrijinalBaslik);
            this.pnlKartOrijinal.Controls.Add(this.lblBoyutRozet);
            this.pnlKartOrijinal.Controls.Add(this.pbOrijinal);

            // Sağ Kart: Piramit Filtre Sonucu
            this.pnlKartSonuc.BackColor = System.Drawing.Color.White;
            this.pnlKartSonuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartSonuc.Location = new System.Drawing.Point(488, 78);
            this.pnlKartSonuc.Size = new System.Drawing.Size(454, 558);

            this.lblSonucBaslik.AutoSize = true;
            this.lblSonucBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSonucBaslik.Location = new System.Drawing.Point(12, 12);
            this.lblSonucBaslik.Text = "2. Piramit Şablon Uygulanmış Sonuç";

            this.lblPiramitRozet.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblPiramitRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPiramitRozet.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblPiramitRozet.Location = new System.Drawing.Point(348, 9);
            this.lblPiramitRozet.Size = new System.Drawing.Size(92, 22);
            this.lblPiramitRozet.Text = "7x7 Piramit";
            this.lblPiramitRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbSonuc.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbSonuc.Location = new System.Drawing.Point(12, 40);
            this.pbSonuc.Size = new System.Drawing.Size(428, 504);
            this.pbSonuc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlKartSonuc.Controls.Add(this.lblSonucBaslik);
            this.pnlKartSonuc.Controls.Add(this.lblPiramitRozet);
            this.pnlKartSonuc.Controls.Add(this.pbSonuc);

            // Ana Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlKartSonuc);
            this.Controls.Add(this.pnlKartOrijinal);
            this.Controls.Add(this.pnlAltDurum);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Hafta5Odev8";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hafta 5 - Ödev 8 | Piramit Şablon (1, 3, 5, 7) Bulanıklaştırma Filtresi";

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.pnlMatrisKutu.ResumeLayout(false);
            this.pnlAltDurum.ResumeLayout(false);
            this.pnlAltDurum.PerformLayout();
            this.pnlKartOrijinal.ResumeLayout(false);
            this.pnlKartOrijinal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOrijinal)).EndInit();
            this.pnlKartSonuc.ResumeLayout(false);
            this.pnlKartSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSonuc)).EndInit();
            this.ResumeLayout(false);
        }
    }
}