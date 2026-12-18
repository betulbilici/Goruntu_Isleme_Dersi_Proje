namespace GoruntuIsleme
{
    partial class Hafta5Odev5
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
        private System.Windows.Forms.Button btnUygula;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Label lblSablon;
        private System.Windows.Forms.Label lblSablonDeger;
        private System.Windows.Forms.TrackBar tbSablon;
        private System.Windows.Forms.Panel pnlBilgiKutu;
        private System.Windows.Forms.Label lblBilgiMetin;
        private System.Windows.Forms.Panel pnlAltDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblModRozet;
        private System.Windows.Forms.Panel pnlKartKaynak;
        private System.Windows.Forms.Label lblKaynakBaslik;
        private System.Windows.Forms.Label lblKoseSayac;
        private System.Windows.Forms.PictureBox pbKaynak;
        private System.Windows.Forms.Panel pnlKartSonuc;
        private System.Windows.Forms.Label lblSonucBaslik;
        private System.Windows.Forms.Label lblAlanRozet;
        private System.Windows.Forms.PictureBox pbSonuc;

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
            this.btnUygula = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblSablon = new System.Windows.Forms.Label();
            this.lblSablonDeger = new System.Windows.Forms.Label();
            this.tbSablon = new System.Windows.Forms.TrackBar();
            this.pnlBilgiKutu = new System.Windows.Forms.Panel();
            this.lblBilgiMetin = new System.Windows.Forms.Label();
            this.pnlAltDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblModRozet = new System.Windows.Forms.Label();
            this.pnlKartKaynak = new System.Windows.Forms.Panel();
            this.lblKaynakBaslik = new System.Windows.Forms.Label();
            this.lblKoseSayac = new System.Windows.Forms.Label();
            this.pbKaynak = new System.Windows.Forms.PictureBox();
            this.pnlKartSonuc = new System.Windows.Forms.Panel();
            this.lblSonucBaslik = new System.Windows.Forms.Label();
            this.lblAlanRozet = new System.Windows.Forms.Label();
            this.pbSonuc = new System.Windows.Forms.PictureBox();

            this.pnlUst.SuspendLayout();
            this.pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbSablon)).BeginInit();
            this.pnlBilgiKutu.SuspendLayout();
            this.pnlAltDurum.SuspendLayout();
            this.pnlKartKaynak.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbKaynak)).BeginInit();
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
            this.lblRozet.Text = "Hafta 5 • Ödev 5";
            this.lblRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBaslik.Location = new System.Drawing.Point(160, 18);
            this.lblBaslik.Text = "Çokgen İçi Net, Dış Arka Plan Bulanık (Alan Derinliği / Odak)";

            this.btnOncekiOdev.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnOncekiOdev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOncekiOdev.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnOncekiOdev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOncekiOdev.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOncekiOdev.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnOncekiOdev.Location = new System.Drawing.Point(905, 14);
            this.btnOncekiOdev.Size = new System.Drawing.Size(115, 34);
            this.btnOncekiOdev.Text = "← Ödev 3b/4";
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
            this.btnSonrakiOdev.Text = "Ödev 6 →";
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
            this.lblKontrolBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblKontrolBaslik.Text = "ÇOKGEN ODAK KONTROLLERİ";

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
            this.btnUygula.Size = new System.Drawing.Size(182, 38);
            this.btnUygula.Text = "Çokgeni Kapat ve Uygula";
            this.btnUygula.UseVisualStyleBackColor = false;
            this.btnUygula.Click += new System.EventHandler(this.btnUygula_Click);

            this.btnSifirla.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnSifirla.Location = new System.Drawing.Point(208, 90);
            this.btnSifirla.Size = new System.Drawing.Size(93, 38);
            this.btnSifirla.Text = "↻ Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.lblSablon.AutoSize = true;
            this.lblSablon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSablon.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSablon.Location = new System.Drawing.Point(18, 146);
            this.lblSablon.Text = "Dış Alan Mean Şablonu:";

            this.lblSablonDeger.AutoSize = true;
            this.lblSablonDeger.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSablonDeger.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblSablonDeger.Location = new System.Drawing.Point(252, 146);
            this.lblSablonDeger.Text = "9x9";

            this.tbSablon.Location = new System.Drawing.Point(18, 168);
            this.tbSablon.Maximum = 6;
            this.tbSablon.Minimum = 1;
            this.tbSablon.Size = new System.Drawing.Size(283, 45);
            this.tbSablon.Value = 4;
            this.tbSablon.Scroll += new System.EventHandler(this.tbSablon_Scroll);

            this.pnlBilgiKutu.BackColor = System.Drawing.Color.FromArgb(235, 246, 252);
            this.pnlBilgiKutu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBilgiKutu.Location = new System.Drawing.Point(18, 224);
            this.pnlBilgiKutu.Padding = new System.Windows.Forms.Padding(10);
            this.pnlBilgiKutu.Size = new System.Drawing.Size(283, 412);

            this.lblBilgiMetin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBilgiMetin.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBilgiMetin.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBilgiMetin.Text =
                "KULLANIM ADIMLARI:\r\n" +
                "1. Sol tık ile bina / nesne etrafında çokgen köşeleri (en az 3 nokta) işaretleyin.\r\n" +
                "2. Sağ tık yapın veya 'Çokgeni Kapat ve Uygula' butonuna basın.\r\n\r\n" +
                "ALGORİTMA DETAYI:\r\n" +
                "• Ödev 3a'nın tam tersi mantıkla çalışır:\r\n" +
                "  - Çokgen İÇİ: Orijinal piksel değeri korunur (net kalır).\r\n" +
                "  - Çokgen DIŞI: Mean (Ortalama) filtresi ile bulanıklaştırılarak bokeh / alan derinliği etkisi oluşturulur.";

            this.pnlBilgiKutu.Controls.Add(this.lblBilgiMetin);

            this.pnlSag.Controls.Add(this.lblKontrolBaslik);
            this.pnlSag.Controls.Add(this.btnResimSec);
            this.pnlSag.Controls.Add(this.btnUygula);
            this.pnlSag.Controls.Add(this.btnSifirla);
            this.pnlSag.Controls.Add(this.lblSablon);
            this.pnlSag.Controls.Add(this.lblSablonDeger);
            this.pnlSag.Controls.Add(this.tbSablon);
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
            this.lblDurum.Text = "Sol tıkla binanın köşelerini seçin, sağ tıkla veya butonla çokgeni kapatın.";

            this.lblModRozet.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblModRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblModRozet.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblModRozet.Location = new System.Drawing.Point(790, 10);
            this.lblModRozet.Size = new System.Drawing.Size(120, 26);
            this.lblModRozet.Text = "Ters Maske (Dış)";
            this.lblModRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlAltDurum.Controls.Add(this.lblDurum);
            this.pnlAltDurum.Controls.Add(this.lblModRozet);

            // Sol Kart: Kaynak
            this.pnlKartKaynak.BackColor = System.Drawing.Color.White;
            this.pnlKartKaynak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartKaynak.Location = new System.Drawing.Point(18, 78);
            this.pnlKartKaynak.Size = new System.Drawing.Size(454, 558);

            this.lblKaynakBaslik.AutoSize = true;
            this.lblKaynakBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKaynakBaslik.Location = new System.Drawing.Point(12, 12);
            this.lblKaynakBaslik.Text = "1. Orijinal (Sol Tık: Köşe Ekle • Sağ Tık: Bitir)";

            this.lblKoseSayac.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.lblKoseSayac.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKoseSayac.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblKoseSayac.Location = new System.Drawing.Point(362, 9);
            this.lblKoseSayac.Size = new System.Drawing.Size(78, 22);
            this.lblKoseSayac.Text = "0 Köşe";
            this.lblKoseSayac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbKaynak.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbKaynak.Cursor = System.Windows.Forms.Cursors.Cross;
            this.pbKaynak.Location = new System.Drawing.Point(12, 40);
            this.pbKaynak.Size = new System.Drawing.Size(428, 504);
            this.pbKaynak.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbKaynak.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pbKaynak_MouseClick);

            this.pnlKartKaynak.Controls.Add(this.lblKaynakBaslik);
            this.pnlKartKaynak.Controls.Add(this.lblKoseSayac);
            this.pnlKartKaynak.Controls.Add(this.pbKaynak);

            // Sağ Kart: Sonuç
            this.pnlKartSonuc.BackColor = System.Drawing.Color.White;
            this.pnlKartSonuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartSonuc.Location = new System.Drawing.Point(488, 78);
            this.pnlKartSonuc.Size = new System.Drawing.Size(454, 558);

            this.lblSonucBaslik.AutoSize = true;
            this.lblSonucBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSonucBaslik.Location = new System.Drawing.Point(12, 12);
            this.lblSonucBaslik.Text = "2. Çokgen İçi Net, Dışı Mean Bulanık";

            this.lblAlanRozet.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblAlanRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAlanRozet.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblAlanRozet.Location = new System.Drawing.Point(348, 9);
            this.lblAlanRozet.Size = new System.Drawing.Size(92, 22);
            this.lblAlanRozet.Text = "Mean 9x9";
            this.lblAlanRozet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pbSonuc.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pbSonuc.Location = new System.Drawing.Point(12, 40);
            this.pbSonuc.Size = new System.Drawing.Size(428, 504);
            this.pbSonuc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlKartSonuc.Controls.Add(this.lblSonucBaslik);
            this.pnlKartSonuc.Controls.Add(this.lblAlanRozet);
            this.pnlKartSonuc.Controls.Add(this.pbSonuc);

            // Ana Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlKartSonuc);
            this.Controls.Add(this.pnlKartKaynak);
            this.Controls.Add(this.pnlAltDurum);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Hafta5Odev5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hafta 5 - Ödev 5 | Çokgen İçi Net, Arka Plan Mean Bulanıklaştırma";

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbSablon)).EndInit();
            this.pnlBilgiKutu.ResumeLayout(false);
            this.pnlAltDurum.ResumeLayout(false);
            this.pnlAltDurum.PerformLayout();
            this.pnlKartKaynak.ResumeLayout(false);
            this.pnlKartKaynak.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbKaynak)).EndInit();
            this.pnlKartSonuc.ResumeLayout(false);
            this.pnlKartSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSonuc)).EndInit();
            this.ResumeLayout(false);
        }
    }
}