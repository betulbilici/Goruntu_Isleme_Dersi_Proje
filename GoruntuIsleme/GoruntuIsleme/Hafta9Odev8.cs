using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    // Hafta 9 - Ödev 8: Görüntü üzerine ayarlanabilir, çapraz ve saydam yazı.
    // Ders slaytlarındaki Graphics.FromImage ve DrawString yöntemleri kullanılır.
    public class Hafta9Odev8 : Form
    {
        private PictureBox picGiris, picCikis;
        private TextBox txtMetin;
        private Label lblDurum, lblRenk;
        private ModernSurgu trkAci, trkOpaklik, trkBoyut, trkX, trkY;
        private Bitmap? girisResmi;
        private Color yaziRengi = Color.White;
        private bool arayuzHazir;

        public Hafta9Odev8()
        {
            Text = "Hafta 9 - Ödev 8 | Çapraz ve Saydam Yazı";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            arayuzHazir = true;
            OrnekResimYukle();
            FormClosed += (s, e) =>
            {
                girisResmi?.Dispose();
                girisResmi = null;
                ResimAta(picGiris, null);
                ResimAta(picCikis, null);
                if (e.CloseReason == CloseReason.UserClosing)
                    Application.Exit();
            };
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Çapraz ve Saydam Yazı",
                "< Ödev 7", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev7()),
                "Ödev 9 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev9()),
             haftaRozetMetni: "HAFTA 9 • ÖDEV 8");

            Panel sag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 305);
            int y = 14;
            void Baslik(string metin)
            {
                sag.Controls.Add(new Label
                {
                    Text = metin, Location = new Point(16, y), Size = new Size(260, 19),
                    Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
                });
                y += 23;
            }
            void Buton(string metin, bool birincil, Action islem)
            {
                ModernHapButon b = FormGezintiYardimcisi.ModernButonOlustur(metin, birincil, 260, 32);
                b.Location = new Point(16, y);
                b.Click += (s, e) => islem();
                sag.Controls.Add(b);
                y += 38;
            }
            ModernSurgu Surgu(string ad, int min, int max, int deger, string birim)
            {
                var etiket = new Label
                {
                    Text = $"{ad}: {deger}{birim}",
                    Location = new Point(16, y), Size = new Size(260, 20),
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuYazi
                };
                sag.Controls.Add(etiket);
                y += 20;
                var surgu = new ModernSurgu
                {
                    Location = new Point(16, y), Width = 260,
                    Minimum = min, Maximum = max, Value = deger
                };
                sag.Controls.Add(surgu);
                y += 28;
                surgu.ValueChanged += (s, e) =>
                {
                    etiket.Text = $"{ad}: {surgu.Value}{birim}";
                    YaziUygula();
                };
                return surgu;
            }

            Baslik("GÖRÜNTÜ KAYNAĞI");
            Buton("Resim Seç", true, DosyaSec);
            Buton("Örnek Görseli Yükle", false, OrnekResimYukle);
            Buton("Sonucu PNG Olarak Kaydet", false, SonucuKaydet);
            y += 6;
            Baslik("YAZI AYARLARI");

            txtMetin = new TextBox
            {
                Location = new Point(16, y), Width = 260, Height = 28,
                Font = new Font("Segoe UI", 10f), MaxLength = 100,
                Text = "ÇOMÜ • GÖRÜNTÜ İŞLEME"
            };
            sag.Controls.Add(txtMetin);
            y += 36;
            trkAci = Surgu("Yazı açısı", -90, 90, -35, "°");
            trkOpaklik = Surgu("Opaklık", 0, 100, 45, "%");
            trkBoyut = Surgu("Yazı boyutu (kısa kenar)", 2, 20, 6, "%");
            trkX = Surgu("Yatay konum", 0, 100, 50, "%");
            trkY = Surgu("Dikey konum", 0, 100, 50, "%");
            Buton("Yazı Rengini Seç", false, RenkSec);
            lblRenk = new Label
            {
                Text = "Renk: Beyaz", Location = new Point(16, y), Size = new Size(260, 19),
                Font = new Font("Segoe UI", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            sag.Controls.Add(lblRenk);
            y += 25;
            Buton("Ayarları Sıfırla", false, AyarlariSifirla);

            ModernKartPanel bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y + 5), new Size(260, 102), out Label aciklama);
            aciklama.Text =
                "DrawString ile yazı çizilir. RotateTransform ile açı, ARGB alfa kanalıyla saydamlık ayarlanır.\n" +
                "α = opaklık / 100";
            sag.Controls.Add(bilgi);

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(14),
                ColumnCount = 2, RowCount = 2,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            picGiris = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 0, "1. Orijinal Görüntü");
            picCikis = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Çapraz ve Saydam Yazı");
            ModernKartPanel analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Görüntü hazır.", out lblDurum, "ÖDEV 8");
            tablo.Controls.Add(analiz, 0, 1);
            tablo.SetColumnSpan(analiz, 2);
            Controls.Add(tablo);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, ust, sag, tablo);
            txtMetin.TextChanged += (s, e) => YaziUygula();
        }

        private static void ResimAta(PictureBox kutu, Bitmap? yeni)
        {
            Image? eski = kutu.Image;
            kutu.Image = yeni;
            eski?.Dispose();
        }

        private void YeniResimAta(Bitmap yeni)
        {
            girisResmi?.Dispose();
            girisResmi = yeni;
            ResimAta(picGiris, (Bitmap)yeni.Clone());
            YaziUygula();
        }

        private void OrnekResimYukle()
        {
            Bitmap? ornek = BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");
            if (ornek == null)
            {
                lblDurum.Text = "Örnek görsel bulunamadı. Resim Seç ile bir fotoğraf açın.";
                return;
            }
            YeniResimAta(ornek);
        }

        private void DosyaSec()
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec("Yazı Eklenecek Resmi Seç");
            if (yol == null) return;
            try
            {
                using Bitmap ham = new Bitmap(yol);
                YeniResimAta(new Bitmap(ham));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi");
            }
        }

        private void RenkSec()
        {
            using var secim = new ColorDialog { Color = yaziRengi, FullOpen = true };
            if (secim.ShowDialog(this) != DialogResult.OK) return;
            yaziRengi = secim.Color;
            lblRenk.Text = $"Renk: #{yaziRengi.R:X2}{yaziRengi.G:X2}{yaziRengi.B:X2}";
            YaziUygula();
        }

        private void AyarlariSifirla()
        {
            arayuzHazir = false;
            txtMetin.Text = "ÇOMÜ • GÖRÜNTÜ İŞLEME";
            trkAci.Value = -35;
            trkOpaklik.Value = 45;
            trkBoyut.Value = 6;
            trkX.Value = 50;
            trkY.Value = 50;
            yaziRengi = Color.White;
            lblRenk.Text = "Renk: Beyaz";
            arayuzHazir = true;
            YaziUygula();
        }

        // Slayt 19-21: Graphics.FromImage, DrawString, Color.FromArgb.
        // Önce resmin kopyası oluşturulur, böylece orijinal resim değişmez.
        private void YaziUygula()
        {
            if (!arayuzHazir || girisResmi == null) return;

            int w = girisResmi.Width, h = girisResmi.Height;
            // Graphics.FromImage indeksli resimlerde çalışmaz; 32 bit çıktı oluştur.
            var cikis = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(cikis))
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                g.DrawImageUnscaled(girisResmi, 0, 0);
                g.CompositingMode = CompositingMode.SourceOver;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                float boyut = Math.Max(1f, Math.Min(w, h) * trkBoyut.Value / 100f);
                int alfa = (int)Math.Round(255.0 * trkOpaklik.Value / 100);
                using var font = new Font("Arial", boyut, FontStyle.Bold, GraphicsUnit.Pixel);
                using var firca = new SolidBrush(Color.FromArgb(alfa, yaziRengi));
                using var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                // Seçilen merkez etrafında döndürme. Negatif açı yukarı doğru eğim sağlar.
                g.TranslateTransform(w * trkX.Value / 100f, h * trkY.Value / 100f);
                g.RotateTransform(trkAci.Value);
                g.DrawString(txtMetin.Text, font, firca, new PointF(0, 0), bicim);
                g.ResetTransform();
            }

            ResimAta(picCikis, cikis);
            lblDurum.Text = $"Açı: {trkAci.Value}° | Opaklık: %{trkOpaklik.Value} | Alfa: {(int)Math.Round(255.0 * trkOpaklik.Value / 100)}/255";
        }

        private void SonucuKaydet()
        {
            if (picCikis.Image == null)
            {
                lblDurum.Text = "Önce bir görüntü seçin.";
                return;
            }
            using var dlg = new SaveFileDialog
            {
                Filter = "PNG Görüntüsü|*.png",
                FileName = "hafta9_odev8.png",
                DefaultExt = "png", AddExtension = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                picCikis.Image.Save(dlg.FileName, ImageFormat.Png);
                lblDurum.Text = "Sonuç başarıyla kaydedildi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim kaydedilemedi: " + ex.Message, "Bilgi");
            }
        }
    }
}
