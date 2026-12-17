using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    // Hafta 9 - Ödev 9: Gölgeli bir belgeyi daha okunaklı hale getirme.
    // Klasik arka plan çıkarma ile yerel ışık telafili, oransal eşikleme karşılaştırılır.
    public class Hafta9Odev9 : Form
    {
        private PictureBox picBelge, picZemin, picKlasik, picGelistirilmis;
        private Label lblDurum;
        private ModernSurgu trkKlasik, trkOran, trkYaricap, trkKenar;
        private CheckBox chkGri;
        private Bitmap? belge, zemin;

        public Hafta9Odev9()
        {
            Text = "Hafta 9 - Ödev 9 | Gölgeli Yazıyı Okunaklı Hale Getirme";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekYukle();
            FormClosed += (s, e) =>
            {
                belge?.Dispose();
                zemin?.Dispose();
                ResimAta(picBelge, null);
                ResimAta(picZemin, null);
                ResimAta(picKlasik, null);
                ResimAta(picGelistirilmis, null);
                if (e.CloseReason == CloseReason.UserClosing)
                    Application.Exit();
            };
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Gölgeli Yazıyı Okunaklı Hale Getirme",
                "< Ödev 8", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev8()),
                "Ödev 10 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev10()),
                haftaRozetMetni: "HAFTA 9 • ÖDEV 9");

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
            void Buton(string metin, bool birincil, Action eylem)
            {
                var b = FormGezintiYardimcisi.ModernButonOlustur(metin, birincil, 260, 32);
                b.Location = new Point(16, y);
                b.Click += (s, e) => eylem();
                sag.Controls.Add(b);
                y += 38;
            }
            ModernSurgu Surgu(string baslik, int min, int max, int deger, string birim)
            {
                var l = new Label
                {
                    Text = $"{baslik}: {deger}{birim}", Location = new Point(16, y),
                    Size = new Size(260, 19), Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuYazi
                };
                sag.Controls.Add(l);
                y += 20;
                var t = new ModernSurgu
                {
                    Location = new Point(16, y), Width = 260,
                    Minimum = min, Maximum = max, Value = deger
                };
                t.ValueChanged += (s, e) => l.Text = $"{baslik}: {t.Value}{birim}";
                sag.Controls.Add(t);
                y += 29;
                return t;
            }

            Baslik("GÖRÜNTÜ KAYNAKLARI");
            Buton("Gölgeli Belgeyi Seç", true, () => DosyaSec(true));
            Buton("Boş Zemin Resmini Seç", false, () => DosyaSec(false));
            Buton("Örnek Görüntüleri Yükle", false, OrnekYukle);
            Buton("Geliştirilmiş Sonucu Kaydet", false, SonucuKaydet);
            y += 4;

            Baslik("İŞLEM PARAMETRELERİ");
            trkKlasik = Surgu("Klasik fark eşiği", 5, 120, 25, "");
            trkOran = Surgu("Oransal kontrast eşiği", 5, 45, 16, "%");
            trkYaricap = Surgu("Yerel filtre yarıçapı", 2, 20, 5, " px");
            trkKenar = Surgu("Kenar payı (beyazlatma)", 0, 18, 12, "%");
            chkGri = new CheckBox
            {
                Text = "Geliştirilmiş gri tonlu çıktı",
                Location = new Point(16, y), Size = new Size(260, 25),
                Font = new Font("Segoe UI", 9f), ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            sag.Controls.Add(chkGri);
            y += 31;
            Buton("Ayarları Uygula / Karşılaştır", true, Hesapla);

            var bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y + 4), new Size(260, 151), out Label aciklama);
            aciklama.Text =
                "Aynı kâğıdı sabit kamerayla yazılı ve boş olarak çekin.\n" +
                "Klasik: D = |B − I|.\n" +
                "Geliştirilmiş: R = I / B, yerel aydınlatma L = kapama(R).\n" +
                "C = 1 − R / L; C > T ise yazı.";
            sag.Controls.Add(bilgi);

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 3,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            picBelge = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 0, "1. Gölgeli Belge");
            picZemin = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Boş Zemin");
            picKlasik = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "3. Klasik Çıkarma + Eşik");
            picGelistirilmis = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "4. Yerel Işık Telafisi");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur("Görüntüler hazır.", out lblDurum, "ÖDEV 9");
            tablo.Controls.Add(analiz, 0, 2);
            tablo.SetColumnSpan(analiz, 2);
            Controls.Add(tablo);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, ust, sag, tablo);

            foreach (PictureBox kutu in new[] { picBelge, picZemin, picKlasik, picGelistirilmis })
                kutu.DoubleClick += (s, e) => BuyukGoster(kutu);
        }

        private static void ResimAta(PictureBox kutu, Bitmap? yeni)
        {
            Image? eski = kutu.Image;
            kutu.Image = yeni;
            eski?.Dispose();
        }

        private void KaynakAta(bool yazili, Bitmap yeni)
        {
            if (yazili)
            {
                belge?.Dispose();
                belge = yeni;
                ResimAta(picBelge, (Bitmap)yeni.Clone());
            }
            else
            {
                zemin?.Dispose();
                zemin = yeni;
                ResimAta(picZemin, (Bitmap)yeni.Clone());
            }
        }

        private void OrnekYukle()
        {
            using Bitmap? b = BitmapYardimcisi.OrnekGorselYukle("golgeli_belge.jpg");
            using Bitmap? z = BitmapYardimcisi.OrnekGorselYukle("golgeli_belge_bos.jpg");
            if (b == null || z == null)
            {
                lblDurum.Text = "Örnek dosyalar bulunamadı. Kendi resimlerinizi seçin.";
                return;
            }
            KaynakAta(true, BitmapYardimcisi.BoyutSinirla(b, 1000));
            KaynakAta(false, BitmapYardimcisi.BoyutSinirla(z, 1000));
            trkKenar.Value = 12;
            Hesapla();
        }

        private void DosyaSec(bool yazili)
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec(
                yazili ? "Gölgeli Yazılı Belgeyi Seç" : "Boş Kâğıt Görüntüsünü Seç");
            if (yol == null) return;
            try
            {
                using Bitmap ham = new Bitmap(yol);
                KaynakAta(yazili, BitmapYardimcisi.BoyutSinirla(ham, 1000));
                trkKenar.Value = 0;
                Hesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi");
            }
        }

        private static int Gri(Color c) => (c.R + c.G + c.B) / 3;

        // Ayrılabilir maksimum/minimum filtre. Önce yatay, sonra dikey.
        // Morfolojik kapama: maksimum (genişletme) ardından minimum (aşındırma).
        // Koyu ince yazıları doldurarak çevredeki yerel aydınlatma düzeyini tahmin eder.
        private static float[,] UcFiltre(float[,] kaynak, int r, bool maksimum)
        {
            int w = kaynak.GetLength(0), h = kaynak.GetLength(1);
            var gecici = new float[w, h];
            var cikis = new float[w, h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float v = kaynak[x, y];
                for (int dx = -r; dx <= r; dx++)
                {
                    float a = kaynak[Math.Clamp(x + dx, 0, w - 1), y];
                    v = maksimum ? Math.Max(v, a) : Math.Min(v, a);
                }
                gecici[x, y] = v;
            }
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float v = gecici[x, y];
                for (int dy = -r; dy <= r; dy++)
                {
                    float a = gecici[x, Math.Clamp(y + dy, 0, h - 1)];
                    v = maksimum ? Math.Max(v, a) : Math.Min(v, a);
                }
                cikis[x, y] = v;
            }
            return cikis;
        }

        private void Hesapla()
        {
            if (belge == null || zemin == null)
            {
                ResimAta(picKlasik, null);
                ResimAta(picGelistirilmis, null);
                lblDurum.Text = "Yazılı belgeyi ve boş zemin resmini seçin.";
                return;
            }
            if (belge.Size != zemin.Size)
            {
                ResimAta(picKlasik, null);
                ResimAta(picGelistirilmis, null);
                lblDurum.Text = "İki resim aynı boyutta ve aynı hizalamada olmalıdır.";
                return;
            }

            var sure = Stopwatch.StartNew();
            int w = belge.Width, h = belge.Height;
            var fark = new int[w, h];
            var oran = new float[w, h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int I = Gri(belge.GetPixel(x, y));
                int B = Gri(zemin.GetPixel(x, y));
                fark[x, y] = Math.Abs(B - I); // Hocanın mutlak çıkarma işlemi.
                oran[x, y] = I / (float)Math.Max(12, B); // Karanlık bölgede sıfıra bölmeyi önle.
            }
            float[,] yerelIsik = UcFiltre(UcFiltre(oran, trkYaricap.Value, true),
                                          trkYaricap.Value, false);
            var klasik = new Bitmap(w, h);
            var gelismis = new Bitmap(w, h);
            int klasikSayi = 0, gelismisSayi = 0;
            int kenarX = w * trkKenar.Value / 100;
            int kenarY = h * trkKenar.Value / 100;
            double esik = trkOran.Value / 100.0;

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool kenarda = x < kenarX || x >= w - kenarX || y < kenarY || y >= h - kenarY;
                bool eskiMetin = !kenarda && fark[x, y] >= trkKlasik.Value;
                if (eskiMetin) klasikSayi++;
                klasik.SetPixel(x, y, eskiMetin ? Color.Black : Color.White);

                double kontrast = Math.Clamp(1.0 - oran[x, y] / Math.Max(0.05f, yerelIsik[x, y]), 0, 1);
                bool metin = !kenarda && kontrast >= esik;
                if (metin) gelismisSayi++;

                int v;
                if (kenarda) v = 255;
                else if (chkGri.Checked)
                    v = Math.Clamp((int)Math.Round(255 * (1 - kontrast)), 0, 255);
                else v = metin ? 0 : 255;
                gelismis.SetPixel(x, y, Color.FromArgb(v, v, v));
            }

            sure.Stop();
            ResimAta(picKlasik, klasik);
            ResimAta(picGelistirilmis, gelismis);
            lblDurum.Text = $"Klasik siyah: %{100.0 * klasikSayi / (w * h):F1} | Gelişmiş eşik: %{100.0 * gelismisSayi / (w * h):F1} | {sure.ElapsedMilliseconds} ms";
        }

        private void BuyukGoster(PictureBox kutu)
        {
            if (kutu.Image == null) return;
            using var buyuk = new Form
            {
                Text = "Görüntü Önizleme", WindowState = FormWindowState.Maximized,
                StartPosition = FormStartPosition.CenterParent
            };
            using var kopya = new Bitmap(kutu.Image);
            var goruntu = new PictureBox { Dock = DockStyle.Fill, Image = kopya, SizeMode = PictureBoxSizeMode.Zoom };
            buyuk.Controls.Add(goruntu);
            buyuk.ShowDialog(this);
            goruntu.Image = null;
        }

        private void SonucuKaydet()
        {
            if (picGelistirilmis.Image == null) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "PNG Görüntüsü|*.png", FileName = "hafta9_odev9.png",
                DefaultExt = "png", AddExtension = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                picGelistirilmis.Image.Save(dlg.FileName, ImageFormat.Png);
                lblDurum.Text = "Geliştirilmiş görüntü kaydedildi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görüntü kaydedilemedi: " + ex.Message, "Bilgi");
            }
        }
    }
}
