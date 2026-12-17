using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OpenCvSharp.Extensions;

namespace GoruntuIsleme
{
    // Hafta 9 - Ödev 10: Foto kapan, sabit boş sahne ile hareket algılama.
    public class Hafta9Odev10 : Form
    {
        private PictureBox picReferans, picGuncel, picMaske, picZoom;
        private Label lblDurum, lblEsik, lblAlan, lblZoom;
        private ModernSurgu trkEsik, trkAlan, trkZoom;
        private readonly System.Windows.Forms.Timer zamanlayici = new() { Interval = 120 };
        private OpenCvSharp.VideoCapture? kamera;
        private Bitmap? referans, guncel;
        private byte[]? referansPikselleri;
        private bool simulasyon;
        private bool temizlendi;
        private int adim;

        public Hafta9Odev10()
        {
            Text = "Hafta 9 - Ödev 10 | Foto Kapan";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            zamanlayici.Tick += (s, e) => YeniKare();
            VisibleChanged += (s, e) => { if (!Visible && !temizlendi) AkisiDurdur(); };
            FormClosed += (s, e) =>
            {
                Temizle();
                if (e.CloseReason == CloseReason.UserClosing)
                    Application.Exit();
            };
            SimulasyonuBaslat();
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Foto Kapan • Hareket Algılama ve Otomatik Zoom",
                "< Ödev 9", () => { AkisiDurdur(); FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev9()); },
                "Ödev 11 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev11()),
                haftaRozetMetni: "HAFTA 9 • ÖDEV 10");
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
            ModernSurgu Surgu(string ad, int min, int max, int deger, string birim, out Label etiket)
            {
                var l = new Label
                {
                    Text = $"{ad}: {deger}{birim}", Location = new Point(16, y),
                    Size = new Size(260, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuYazi
                };
                sag.Controls.Add(l);
                y += 22;
                var t = new ModernSurgu
                {
                    Location = new Point(16, y), Width = 260,
                    Minimum = min, Maximum = max, Value = deger
                };
                t.ValueChanged += (s, e) =>
                {
                    l.Text = $"{ad}: {t.Value}{birim}";
                    if (!zamanlayici.Enabled) HareketiAnalizEt();
                };
                sag.Controls.Add(t);
                y += 30;
                etiket = l;
                return t;
            }

            Baslik("FOTO KAPAN KAYNAĞI");
            Buton("Deney Simülasyonunu Başlat", true, SimulasyonuBaslat);
            Buton("Canlı Kamerayı Aç", false, KamerayiBaslat);
            Buton("Boş Sahne Referansını Al", false, ReferansiAl);
            Buton("Akışı Durdur", false, () => { AkisiDurdur(); lblDurum.Text = "Akış durduruldu."; });
            Buton("Boş Sahne Resmi Seç", false, () => ResimSec(true));
            Buton("Güncel Kareyi Seç", false, () => ResimSec(false));
            Buton("İşaretli Kareyi Kaydet", false, KareyiKaydet);
            y += 4;

            Baslik("ALGILAMA PARAMETRELERİ");
            trkEsik = Surgu("Piksel fark eşiği", 5, 100, 25, "", out lblEsik);
            trkAlan = Surgu("Minimum bölge alanı", 10, 2000, 80, " px", out lblAlan);
            trkZoom = Surgu("Zoom kenar payı", 0, 100, 25, "%", out lblZoom);
            var bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y + 4), new Size(260, 135), out Label aciklama);
            aciklama.Text = "Kamera sabitken boş sahneyi kaydedin. Hareket eden nesneyi gösterin.\n" +
                            "D = |I − B|, D > T ise hareket.\n" +
                            "Merkez = (Σx/N, Σy/N).\n" +
                            "En büyük bölgenin zoom görüntüsü gösterilir.";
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
            picReferans = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 0, "1. Boş Sahne (Referans)");
            picGuncel = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Güncel Kare ve Hareket");
            picMaske = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "3. Hareket Maskesi");
            picZoom = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "4. Otomatik Zoom");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur("Boş sahne hazır.", out lblDurum, "ÖDEV 10");
            tablo.Controls.Add(analiz, 0, 2);
            tablo.SetColumnSpan(analiz, 2);
            Controls.Add(tablo);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, ust, sag, tablo);
        }

        private static void ResimAta(PictureBox kutu, Bitmap? yeni)
        {
            Image? eski = kutu.Image;
            kutu.Image = yeni;
            eski?.Dispose();
        }

        private static void KaynakAta(ref Bitmap? kaynak, Bitmap? yeni)
        {
            kaynak?.Dispose();
            kaynak = yeni;
        }

        private void ReferansiAyarla(Bitmap yeni)
        {
            KaynakAta(ref referans, yeni);
            referansPikselleri = PikselVerisi(referans!);
            ResimAta(picReferans, (Bitmap)referans!.Clone());
        }

        // Yapay deney ortamı: sabit yol ve hareketli renkli nesne.
        // Gerçek kamera olmadığı zaman algoritmayı kontrol etmek içindir.
        private static Bitmap DeneySahnesi(int kare, bool bos)
        {
            var b = new Bitmap(360, 240, PixelFormat.Format24bppRgb);
            using var g = Graphics.FromImage(b);
            g.Clear(Color.FromArgb(164, 203, 224));
            using var yesil = new SolidBrush(Color.FromArgb(105, 151, 111));
            g.FillRectangle(yesil, 0, 70, 360, 170);
            using var yol = new SolidBrush(Color.FromArgb(83, 91, 100));
            g.FillRectangle(yol, 0, 115, 360, 100);
            using var cizgi = new Pen(Color.FromArgb(225, 225, 210), 2);
            g.DrawLine(cizgi, 0, 125, 359, 125);
            g.DrawLine(cizgi, 0, 204, 359, 204);
            for (int x = 0; x < 360; x += 40)
                g.DrawLine(cizgi, x, 166, Math.Min(x + 20, 359), 166);
            using var yapi = new SolidBrush(Color.FromArgb(210, 198, 181));
            g.FillRectangle(yapi, 18, 42, 72, 57);
            g.FillRectangle(yapi, 250, 50, 80, 49);
            if (!bos)
            {
                int pos = 12 + (kare * 4) % 265;
                using var kirmizi = new SolidBrush(Color.FromArgb(185, 59, 43));
                using var cam = new SolidBrush(Color.FromArgb(214, 236, 247));
                g.FillRectangle(kirmizi, pos, 137, 70, 27);
                g.FillRectangle(kirmizi, pos + 14, 125, 40, 16);
                g.FillRectangle(cam, pos + 19, 129, 28, 9);
                g.FillEllipse(Brushes.Black, pos + 9, 157, 15, 15);
                g.FillEllipse(Brushes.Black, pos + 48, 157, 15, 15);
            }
            return b;
        }

        private void SimulasyonuBaslat()
        {
            AkisiDurdur();
            simulasyon = true;
            adim = 0;
            ReferansiAyarla(DeneySahnesi(0, true));
            KaynakAta(ref guncel, DeneySahnesi(adim, false));
            HareketiAnalizEt();
            zamanlayici.Start();
        }

        private void KamerayiBaslat()
        {
            AkisiDurdur();
            simulasyon = false;
            KaynakAta(ref referans, null);
            KaynakAta(ref guncel, null);
            referansPikselleri = null;
            ResimAta(picReferans, null);
            ResimAta(picGuncel, null);
            ResimAta(picMaske, null);
            ResimAta(picZoom, null);
            try
            {
                kamera = new OpenCvSharp.VideoCapture(0);
                if (!kamera.IsOpened())
                    throw new InvalidOperationException("Kamera bulunamadı veya kullanımda.");
                lblDurum.Text = "Sahneyi boş bırakın, sonra Boş Sahne Referansını Al düğmesine basın.";
                zamanlayici.Start();
            }
            catch (Exception ex)
            {
                AkisiDurdur();
                lblDurum.Text = "Kamera açılamadı: " + ex.Message;
            }
        }

        private void YeniKare()
        {
            try
            {
                if (simulasyon)
                {
                    adim = (adim + 1) % 10000;
                    KaynakAta(ref guncel, DeneySahnesi(adim, false));
                }
                else if (kamera != null)
                {
                    using var mat = new OpenCvSharp.Mat();
                    if (!kamera.Read(mat) || mat.Empty())
                    {
                        AkisiDurdur();
                        lblDurum.Text = "Kamera görüntüsü kesildi.";
                        return;
                    }
                    using Bitmap ham = BitmapConverter.ToBitmap(mat);
                    KaynakAta(ref guncel, BitmapYardimcisi.BoyutSinirla(ham, 480));
                }
                else return;
                HareketiAnalizEt();
            }
            catch (Exception ex)
            {
                AkisiDurdur();
                lblDurum.Text = "Akış hatası: " + ex.Message;
            }
        }

        private void ReferansiAl()
        {
            if (guncel == null)
            {
                lblDurum.Text = "Önce boş sahnenin görüntüsünü alın.";
                return;
            }
            if (simulasyon)
                ReferansiAyarla(DeneySahnesi(0, true));
            else
                ReferansiAyarla((Bitmap)guncel.Clone());
            HareketiAnalizEt();
        }

        private void ResimSec(bool bos)
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec(bos ? "Boş Sahneyi Seç" : "Güncel Kareyi Seç");
            if (yol == null) return;
            try
            {
                using Bitmap ham = new Bitmap(yol);
                Bitmap resim = BitmapYardimcisi.BoyutSinirla(ham, 480);
                AkisiDurdur();
                if (simulasyon)
                {
                    KaynakAta(ref referans, null);
                    KaynakAta(ref guncel, null);
                    referansPikselleri = null;
                    ResimAta(picReferans, null);
                }
                simulasyon = false;
                if (bos) ReferansiAyarla(resim);
                else KaynakAta(ref guncel, resim);
                HareketiAnalizEt();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi");
            }
        }

        private void AkisiDurdur()
        {
            if (temizlendi) return;
            zamanlayici.Stop();
            kamera?.Dispose();
            kamera = null;
        }

        // GetPixel yerine pikselleri satır satır belleğe taşır;
        // aynı piksel çıkarma hesabını daha hızlı uygulamaya yarar.
        private static byte[] PikselVerisi(Bitmap kaynak)
        {
            int w = kaynak.Width, h = kaynak.Height;
            using var kopya = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(kopya)) g.DrawImageUnscaled(kaynak, 0, 0);
            var data = kopya.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            var p = new byte[w * h * 3];
            try
            {
                for (int y = 0; y < h; y++)
                    Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), p, y * w * 3, w * 3);
            }
            finally { kopya.UnlockBits(data); }
            return p;
        }

        private sealed class Bolge
        {
            public int Alan;
            public long ToplamX, ToplamY;
            public int MinX, MinY, MaxX, MaxY;
            public double MerkezX => (double)ToplamX / Alan;
            public double MerkezY => (double)ToplamY / Alan;
            public Rectangle Sinir => Rectangle.FromLTRB(MinX, MinY, MaxX + 1, MaxY + 1);
        }

        // 8-komşuluk ile bölge bulma. Her bölge için koordinatların ortalaması.
        private static List<Bolge> BolgeleriBul(bool[] maske, int w, int h, int minAlan)
        {
            var sonuc = new List<Bolge>();
            var goruldu = new bool[maske.Length];
            var kuyruk = new int[maske.Length];
            for (int bas = 0; bas < maske.Length; bas++)
            {
                if (!maske[bas] || goruldu[bas]) continue;
                int ilk = 0, son = 1;
                kuyruk[0] = bas;
                goruldu[bas] = true;
                var b = new Bolge { MinX = w, MinY = h, MaxX = 0, MaxY = 0 };
                while (ilk < son)
                {
                    int p = kuyruk[ilk++], x = p % w, y = p / w;
                    b.Alan++;
                    b.ToplamX += x;
                    b.ToplamY += y;
                    b.MinX = Math.Min(b.MinX, x);
                    b.MaxX = Math.Max(b.MaxX, x);
                    b.MinY = Math.Min(b.MinY, y);
                    b.MaxY = Math.Max(b.MaxY, y);
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;
                        int n = ny * w + nx;
                        if (!maske[n] || goruldu[n]) continue;
                        goruldu[n] = true;
                        kuyruk[son++] = n;
                    }
                }
                if (b.Alan >= minAlan)
                    sonuc.Add(b);
                else
                    for (int i = 0; i < son; i++) maske[kuyruk[i]] = false;
            }
            sonuc.Sort((a, b) => b.Alan.CompareTo(a.Alan));
            return sonuc;
        }

        private static Bitmap MaskeResmi(bool[] maske, int w, int h)
        {
            var bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            var data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            var satir = new byte[w * 3];
            try
            {
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        byte v = maske[y * w + x] ? (byte)255 : (byte)0;
                        satir[x * 3] = satir[x * 3 + 1] = satir[x * 3 + 2] = v;
                    }
                    Marshal.Copy(satir, 0, IntPtr.Add(data.Scan0, data.Stride * y), satir.Length);
                }
            }
            finally { bmp.UnlockBits(data); }
            return bmp;
        }

        private void HareketiAnalizEt()
        {
            if (picGuncel == null || lblDurum == null) return;
            if (guncel == null || referans == null || referansPikselleri == null)
            {
                ResimAta(picGuncel, guncel == null ? null : (Bitmap)guncel.Clone());
                ResimAta(picMaske, null);
                ResimAta(picZoom, null);
                lblDurum.Text = "Boş sahne referansı ve güncel kare gerekli.";
                return;
            }
            if (guncel.Size != referans.Size)
            {
                ResimAta(picGuncel, (Bitmap)guncel.Clone());
                ResimAta(picMaske, null);
                ResimAta(picZoom, null);
                lblDurum.Text = "İki görüntü aynı boyutta olmalıdır.";
                return;
            }
            var saat = Stopwatch.StartNew();
            int w = guncel.Width, h = guncel.Height;
            byte[] p = PikselVerisi(guncel);
            var maske = new bool[w * h];

            // Hocanın yöntemindeki mutlak piksel farkı ve eşikleme.
            for (int i = 0; i < maske.Length; i++)
            {
                int k = i * 3;
                int fark = (Math.Abs(p[k] - referansPikselleri[k]) +
                            Math.Abs(p[k + 1] - referansPikselleri[k + 1]) +
                            Math.Abs(p[k + 2] - referansPikselleri[k + 2])) / 3;
                maske[i] = fark > trkEsik.Value;
            }
            List<Bolge> bolgeler = BolgeleriBul(maske, w, h, trkAlan.Value);
            var isaretli = new Bitmap(guncel);
            using (Graphics g = Graphics.FromImage(isaretli))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var kalem = new Pen(Color.FromArgb(48, 255, 128), 2);
                foreach (Bolge b in bolgeler)
                {
                    Rectangle r = b.Sinir;
                    g.DrawRectangle(kalem, r.Left, r.Top, Math.Max(1, r.Width - 1), Math.Max(1, r.Height - 1));
                    float cx = (float)b.MerkezX, cy = (float)b.MerkezY;
                    g.DrawLine(kalem, cx - 8, cy, cx + 8, cy);
                    g.DrawLine(kalem, cx, cy - 8, cx, cy + 8);
                }
            }
            ResimAta(picGuncel, isaretli);
            ResimAta(picMaske, MaskeResmi(maske, w, h));
            if (bolgeler.Count == 0)
            {
                ResimAta(picZoom, null);
                lblDurum.Text = $"Hareket yok | {saat.ElapsedMilliseconds} ms";
                return;
            }
            // En büyük bölgeyi görüntü sınırları içerisinde çevre payı ile kırp.
            Bolge buyuk = bolgeler[0];
            Rectangle zoom = buyuk.Sinir;
            zoom.Inflate(Math.Max(1, zoom.Width * trkZoom.Value / 100),
                         Math.Max(1, zoom.Height * trkZoom.Value / 100));
            zoom.Intersect(new Rectangle(0, 0, w, h));
            var kesit = new Bitmap(zoom.Width, zoom.Height);
            using (Graphics g = Graphics.FromImage(kesit))
                g.DrawImage(guncel, new Rectangle(0, 0, zoom.Width, zoom.Height), zoom, GraphicsUnit.Pixel);
            ResimAta(picZoom, kesit);
            lblDurum.Text = $"Hareket: {bolgeler.Count} bölge | Merkez: ({buyuk.MerkezX:F0}, {buyuk.MerkezY:F0}) | Alan: {buyuk.Alan} px | {saat.ElapsedMilliseconds} ms";
        }

        private void KareyiKaydet()
        {
            if (picGuncel.Image == null) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "PNG Görüntüsü|*.png", FileName = "foto_kapan.png",
                DefaultExt = "png", AddExtension = true
            };
            // Diyalog açıkken zamanlayıcının görüntüyü değiştirmesini engelle.
            using var kopya = new Bitmap(picGuncel.Image);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try { kopya.Save(dlg.FileName, ImageFormat.Png); }
            catch (Exception ex) { MessageBox.Show("Kayıt hatası: " + ex.Message, "Bilgi"); }
        }

        private void Temizle()
        {
            if (temizlendi) return;
            AkisiDurdur();
            temizlendi = true;
            zamanlayici.Dispose();
            KaynakAta(ref referans, null);
            KaynakAta(ref guncel, null);
            referansPikselleri = null;
            ResimAta(picReferans, null);
            ResimAta(picGuncel, null);
            ResimAta(picMaske, null);
            ResimAta(picZoom, null);
        }
    }
}
