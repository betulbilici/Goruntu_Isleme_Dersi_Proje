using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp.Extensions;

namespace GoruntuIsleme
{
    // Hafta 9, Ödev 7: Değişen aydınlatmada nesne ayırma.
    // Boş bant referansı + aydınlatma telafisi + mutlak fark + eşikleme.
    public class Hafta9Odev7 : Form
    {
        private PictureBox picReferans, picGiris, picDuzeltilmis, picMaske;
        private Label lblDurum, lblIsik, lblEsik;
        private ModernSurgu trkIsik, trkEsik;
        private CheckBox chkTelafi;
        private Bitmap? referans, giris;
        private OpenCvSharp.VideoCapture? kamera;
        private readonly System.Windows.Forms.Timer zamanlayici = new() { Interval = 180 };
        private bool simulasyon;
        private bool kameraReferansiHazir;
        private bool temizlendi;

        public Hafta9Odev7()
        {
            Text = "Hafta 9 - Ödev 7 | Değişen Işıkta Nesne Ayırma";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            zamanlayici.Tick += (s, e) => KameraKaresiAl();
            VisibleChanged += (s, e) =>
            {
                if (!Visible && !temizlendi) KamerayiDurdur();
            };
            FormClosed += (s, e) =>
            {
                KaynaklariTemizle();
                // X uygulamayı kapatır; gezinme düğmeleri mevcut ortak yardımcıyı kullanır.
                if (e.CloseReason == CloseReason.UserClosing)
                    Application.Exit();
            };
            SimulasyonuBaslat();
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Değişen Işıkta Nesne Ayırma",
                "< Ödev 6", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev6()),
                 "Ödev 8 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev8()),
              haftaRozetMetni: "HAFTA 9 • ÖDEV 7");

            // Ödev 8 eklendiğinde üst çubuğa Ödev 8 bağlantısı da eklenecek.
            Panel sag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 305);
            int y = 14;
            void Baslik(string metin)
            {
                sag.Controls.Add(new Label
                {
                    Text = metin, Location = new Point(16, y), Size = new Size(250, 19),
                    Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
                });
                y += 23;
            }
            void Buton(string metin, bool birincil, Action islem)
            {
                var b = FormGezintiYardimcisi.ModernButonOlustur(metin, birincil, 260, 32);
                b.Location = new Point(16, y);
                b.Click += (s, e) => islem();
                sag.Controls.Add(b);
                y += 38;
            }
            Label Etiket(string metin)
            {
                var l = new Label
                {
                    Text = metin, Location = new Point(16, y), Size = new Size(260, 20),
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuYazi
                };
                sag.Controls.Add(l);
                y += 22;
                return l;
            }
            ModernSurgu Surgu(int min, int max, int deger)
            {
                var t = new ModernSurgu
                {
                    Location = new Point(16, y), Width = 260,
                    Minimum = min, Maximum = max, Value = deger
                };
                sag.Controls.Add(t);
                y += 30;
                return t;
            }

            Baslik("GÖRÜNTÜ KAYNAKLARI");
            Buton("Deney Simülasyonunu Aç", true, SimulasyonuBaslat);
            Buton("Boş Bant Resmi Seç", false, () => DosyaAc(true));
            Buton("Nesneli Bant Resmi Seç", false, () => DosyaAc(false));
            Buton("Canlı Kamerayı Aç", false, KamerayiBaslat);
            Buton("Boş Bant Referansını Al", false, KameraReferansiAl);
            Buton("Kamerayı Durdur", false, KamerayiDurdur);
            y += 6;

            Baslik("AYDINLATMA VE EŞİKLEME");
            lblIsik = Etiket("Simülasyon ışığı: %100");
            trkIsik = Surgu(40, 175, 100);
            lblEsik = Etiket("Fark eşiği: 30");
            trkEsik = Surgu(5, 100, 30);
            chkTelafi = new CheckBox
            {
                Text = "Otomatik ışık telafisi", Checked = true, AutoSize = false,
                Location = new Point(16, y), Size = new Size(260, 25),
                Font = new Font("Segoe UI", 9f), ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            sag.Controls.Add(chkTelafi);
            y += 34;

            var bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y), new Size(260, 175), out Label aciklama);
            aciklama.Text =
                "1. Boş bandı sabit kamerayla çekin.\n" +
                "2. Nesneyi yerleştirin ve ışığı değiştirin.\n" +
                "3. Işık telafisini açıp kapatarak maskeyi karşılaştırın.\n\n" +
                "Yöntem: k = medyan(I/B), D = |I/k − B|. D > T ise nesne.";
            sag.Controls.Add(bilgi);

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(12),
                ColumnCount = 2, RowCount = 3,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            picReferans = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 0, "1. Boş Bant (Referans)");
            picGiris = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Güncel Görüntü");
            picDuzeltilmis = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "3. Işık Telafili Görüntü");
            picMaske = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "4. Nesne Maskesi");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Deney hazır.", out lblDurum, "ÖDEV 7");
            tablo.Controls.Add(analiz, 0, 2);
            tablo.SetColumnSpan(analiz, 2);
            Controls.Add(tablo);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, ust, sag, tablo);

            trkIsik.Scroll += (s, e) =>
            {
                lblIsik.Text = $"Simülasyon ışığı: %{trkIsik.Value}";
                if (simulasyon) SimulasyonKaresi();
            };
            trkEsik.Scroll += (s, e) =>
            {
                lblEsik.Text = $"Fark eşiği: {trkEsik.Value}";
                Hesapla();
            };
            chkTelafi.CheckedChanged += (s, e) => Hesapla();
        }

        private static void ResimAta(PictureBox kutu, Bitmap? yeni)
        {
            var eski = kutu.Image;
            kutu.Image = yeni;
            eski?.Dispose();
        }

        private static void KaynakAta(ref Bitmap? kaynak, Bitmap? yeni)
        {
            kaynak?.Dispose();
            kaynak = yeni;
        }

        private void DosyaAc(bool bosBant)
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec(
                bosBant ? "Boş Bant Referansını Seç" : "Nesneli Bant Resmini Seç");
            if (yol == null) return;
            try
            {
                using Bitmap ham = new Bitmap(yol);
                Bitmap yeni = BitmapYardimcisi.BoyutSinirla(ham, 480);
                if (simulasyon || kamera != null)
                {
                    KaynakAta(ref referans, null);
                    KaynakAta(ref giris, null);
                    ResimAta(picReferans, null);
                    ResimAta(picGiris, null);
                }
                KamerayiDurdur();
                simulasyon = false;
                trkIsik.Enabled = false;
                if (bosBant)
                {
                    KaynakAta(ref referans, yeni);
                    ResimAta(picReferans, (Bitmap)yeni.Clone());
                }
                else
                {
                    KaynakAta(ref giris, yeni);
                    ResimAta(picGiris, (Bitmap)yeni.Clone());
                }
                Hesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi");
            }
        }

        // Kontrollü, yapay deney: aynı bant üzerinde ışık gücü değiştirilir.
        private static Bitmap SimulasyonResmi(bool nesneVar, double isik)
        {
            const int w = 360, h = 240;
            var bmp = new Bitmap(w, h);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int zemin = 95 + ((x / 38) % 2) * 11 + y / 12;
                if (y < 18 || y > h - 19) zemin = 52;
                Color renk = Color.FromArgb(255, zemin, zemin + 4, zemin + 8);
                if (nesneVar && x >= 124 && x < 237 && y >= 70 && y < 165)
                {
                    bool kenar = x < 130 || x >= 231 || y < 76 || y >= 159;
                    renk = kenar ? Color.FromArgb(45, 49, 56) : Color.FromArgb(142, 55, 38);
                }
                int R = Math.Clamp((int)Math.Round(renk.R * isik), 0, 255);
                int G = Math.Clamp((int)Math.Round(renk.G * isik), 0, 255);
                int B = Math.Clamp((int)Math.Round(renk.B * isik), 0, 255);
                bmp.SetPixel(x, y, Color.FromArgb(R, G, B));
            }
            return bmp;
        }

        private void SimulasyonuBaslat()
        {
            KamerayiDurdur();
            simulasyon = true;
            trkIsik.Enabled = true;
            trkIsik.Value = 100;
            lblIsik.Text = "Simülasyon ışığı: %100";
            KaynakAta(ref referans, SimulasyonResmi(false, 1.0));
            ResimAta(picReferans, (Bitmap)referans!.Clone());
            SimulasyonKaresi();
        }

        private void SimulasyonKaresi()
        {
            KaynakAta(ref giris, SimulasyonResmi(true, trkIsik.Value / 100.0));
            ResimAta(picGiris, (Bitmap)giris!.Clone());
            Hesapla();
        }

        private void KamerayiBaslat()
        {
            KamerayiDurdur();
            simulasyon = false;
            trkIsik.Enabled = false;
            KaynakAta(ref referans, null);
            KaynakAta(ref giris, null);
            ResimAta(picReferans, null);
            ResimAta(picGiris, null);
            ResimAta(picDuzeltilmis, null);
            ResimAta(picMaske, null);
            try
            {
                kamera = new OpenCvSharp.VideoCapture(0);
                if (!kamera.IsOpened())
                    throw new InvalidOperationException("Kamera bulunamadı veya kullanımda.");
                kameraReferansiHazir = false;
                lblDurum.Text = "Bandı boşaltın ve Boş Bant Referansını Al düğmesine basın.";
                zamanlayici.Start();
            }
            catch (Exception ex)
            {
                KamerayiDurdur();
                lblDurum.Text = "Kamera açılamadı: " + ex.Message;
            }
        }

        private void KameraKaresiAl()
        {
            if (kamera == null) return;
            try
            {
                using var mat = new OpenCvSharp.Mat();
                if (!kamera.Read(mat) || mat.Empty())
                {
                    KamerayiDurdur();
                    lblDurum.Text = "Kamera görüntüsü kesildi.";
                    return;
                }
                using Bitmap ham = BitmapConverter.ToBitmap(mat);
                KaynakAta(ref giris, BitmapYardimcisi.BoyutSinirla(ham, 480));
                ResimAta(picGiris, (Bitmap)giris!.Clone());
                if (kameraReferansiHazir) Hesapla();
            }
            catch (Exception ex)
            {
                KamerayiDurdur();
                lblDurum.Text = "Kamera hatası: " + ex.Message;
            }
        }

        private void KameraReferansiAl()
        {
            if (kamera == null || giris == null)
            {
                lblDurum.Text = "Önce canlı kamerayı açın ve boş bandı gösterin.";
                return;
            }
            KaynakAta(ref referans, (Bitmap)giris.Clone());
            ResimAta(picReferans, (Bitmap)referans!.Clone());
            kameraReferansiHazir = true;
            Hesapla();
        }

        private void KamerayiDurdur()
        {
            zamanlayici.Stop();
            kamera?.Dispose();
            kamera = null;
            kameraReferansiHazir = false;
        }

        private static int Gri(Color renk) => (renk.R + renk.G + renk.B) / 3;

        // Arka planın çoğunluğunun sabit kaldığı varsayımıyla,
        // nesne piksellerinin etkisini azaltmak için oranların medyanı alınır.
        private static double IsikKatsayisi(Bitmap bos, Bitmap anlik)
        {
            var oranlar = new List<double>();
            for (int y = 0; y < bos.Height; y += 4)
            for (int x = 0; x < bos.Width; x += 4)
            {
                int b = Gri(bos.GetPixel(x, y));
                int i = Gri(anlik.GetPixel(x, y));
                if (b >= 25 && b <= 235 && i >= 5 && i < 245)
                    oranlar.Add((double)i / b);
            }
            if (oranlar.Count == 0) return 1.0;
            oranlar.Sort();
            return Math.Clamp(oranlar[oranlar.Count / 2], 0.15, 5.0);
        }

        private void Hesapla()
        {
            if (referans == null || giris == null)
            {
                ResimAta(picDuzeltilmis, null);
                ResimAta(picMaske, null);
                lblDurum.Text = "Aynı sahneye ait iki görüntü seçin.";
                return;
            }
            if (referans.Size != giris.Size)
            {
                ResimAta(picDuzeltilmis, null);
                ResimAta(picMaske, null);
                lblDurum.Text = "Görüntüler aynı boyutta olmalıdır.";
                return;
            }

            var sure = Stopwatch.StartNew();
            double k = chkTelafi.Checked ? IsikKatsayisi(referans, giris) : 1.0;
            int w = giris.Width, h = giris.Height;
            var duzeltilmis = new Bitmap(w, h);
            var maske = new Bitmap(w, h);
            int nesnePiksel = 0;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color i = giris.GetPixel(x, y);
                Color b = referans.GetPixel(x, y);
                // Işık ölçekleme / bölme (Hafta 9).
                int r = Math.Clamp((int)Math.Round(i.R / k), 0, 255);
                int g = Math.Clamp((int)Math.Round(i.G / k), 0, 255);
                int mavi = Math.Clamp((int)Math.Round(i.B / k), 0, 255);
                duzeltilmis.SetPixel(x, y, Color.FromArgb(r, g, mavi));
                // Hocanın kanal bazlı mutlak piksel çıkarma yöntemi.
                int fark = (Math.Abs(r - b.R) + Math.Abs(g - b.G)
                            + Math.Abs(mavi - b.B)) / 3;
                bool nesne = fark > trkEsik.Value;
                if (nesne) nesnePiksel++;
                maske.SetPixel(x, y, nesne ? Color.White : Color.Black);
            }
            sure.Stop();
            ResimAta(picDuzeltilmis, duzeltilmis);
            ResimAta(picMaske, maske);
            double yuzde = 100.0 * nesnePiksel / (w * h);
            lblDurum.Text = $"Işık katsayısı: {k:F2} | Nesne alanı: %{yuzde:F1} | İşlem: {sure.ElapsedMilliseconds} ms";
        }

        private void KaynaklariTemizle()
        {
            if (temizlendi) return;
            temizlendi = true;
            KamerayiDurdur();
            zamanlayici.Dispose();
            KaynakAta(ref referans, null);
            KaynakAta(ref giris, null);
            ResimAta(picReferans, null);
            ResimAta(picGiris, null);
            ResimAta(picDuzeltilmis, null);
            ResimAta(picMaske, null);
        }
    }
}
