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
    // Hafta 9 - Ödev 12: Küçük hareketleri ayıklayan foto kapan.
    // Piksel farkı, bölge etiketleme, alan filtresi ve ağırlık merkezi.
    public class Hafta9Odev12 : Form
    {
        private PictureBox picReferans, picGuncel, picHamMaske, picFiltre;
        private Label lblDurum, lblEsik, lblAlan, lblBoyut;
        private ModernSurgu trkEsik, trkAlan, trkBoyut;
        private CheckBox chkGol;
        private readonly System.Windows.Forms.Timer zamanlayici = new() { Interval = 120 };
        private OpenCvSharp.VideoCapture? kamera;
        private Bitmap? referans, guncel;
        private byte[]? referansPikselleri;
        private bool simulasyon;
        private bool temizlendi;
        private int adim;

        public Hafta9Odev12()
        {
            Text = "Hafta 9 - Ödev 12 | Büyük Hareketleri Algılama";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            zamanlayici.Tick += (s, e) => YeniKare();
            VisibleChanged += (s, e) => { if (!Visible && !temizlendi) AkisiDurdur(); };
            FormClosed += (s, e) =>
            {
                Temizle();
            };
            SimulasyonuBaslat();
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Foto Kapan • Büyük Hareketleri Algılama",
                "< Ödev 11", () => { AkisiDurdur(); FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev11()); },
                "Hafta 10 >", () => { AkisiDurdur(); FormGezintiYardimcisi.FormGecisYap(this, new Hafta10Odev1()); },
                haftaRozetMetni: "HAFTA 9 • ÖDEV 12");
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
            trkAlan = Surgu("Minimum nesne alanı", 20, 5000, 600, " px", out lblAlan);
            trkBoyut = Surgu("Minimum en ve boy", 1, 50, 8, " px", out lblBoyut);
            chkGol = new CheckBox
            {
                Text = "Gölge azaltma (isteğe bağlı)",
                Location = new Point(16, y), Size = new Size(260, 25),
                Checked = false, Font = new Font("Segoe UI", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            chkGol.CheckedChanged += (s, e) => { if (!zamanlayici.Enabled) HareketiAnalizEt(); };
            sag.Controls.Add(chkGol);
            y += 30;
            var bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y + 4), new Size(260, 160), out Label aciklama);
            aciklama.Text = "D = |I − B|, D > T ise fark.\n" +
                            "8-komşulukla bölgeleri bulun. Küçük bölgeleri alan ve boyut eşikleriyle silin.\n" +
                            "Büyük bölgelerin merkezi: (Σx/N, Σy/N).\n" +
                            "Bu yöntem boyuta göre ayırır; nesne türünü tanımaz.";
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
            picGuncel = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Büyük Bölgeler (+)");
            picHamMaske = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "3. Ham Hareket Maskesi");
            picFiltre = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "4. Filtrelenmiş Maske");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur("Boş sahne hazır.", out lblDurum, "ÖDEV 12");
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

        // Deney: büyük nesneler (araba ve yürüyen kişi) ile küçük farklar
        // (yaprak, sinek, gölge) aynı sahnede bulunur.
        private static Bitmap DeneySahnesi(int kare, bool bos)
        {
            var b = new Bitmap(360, 240, PixelFormat.Format24bppRgb);
            using var g = Graphics.FromImage(b);
            g.Clear(Color.FromArgb(164, 203, 224));
            using var yesil = new SolidBrush(Color.FromArgb(105, 151, 111));
            g.FillRectangle(yesil, 0, 48, 360, 192);
            using var yol = new SolidBrush(Color.FromArgb(83, 91, 100));
            g.FillRectangle(yol, 0, 115, 360, 94);
            using var cizgi = new Pen(Color.FromArgb(225, 225, 210), 2);
            g.DrawLine(cizgi, 0, 116, 359, 116);
            g.DrawLine(cizgi, 0, 208, 359, 208);
            for (int x = 0; x < 360; x += 40)
                g.DrawLine(cizgi, x, 165, Math.Min(x + 20, 359), 165);
            using var kaldirim = new SolidBrush(Color.FromArgb(188, 190, 186));
            g.FillRectangle(kaldirim, 0, 209, 360, 31);
            if (!bos)
            {
                // Büyük nesne 1: araba.
                int pos = 10 + (kare * 4) % 270;
                using var kirmizi = new SolidBrush(Color.FromArgb(185, 59, 43));
                using var cam = new SolidBrush(Color.FromArgb(214, 236, 247));
                g.FillRectangle(kirmizi, pos, 140, 70, 27);
                g.FillRectangle(kirmizi, pos + 14, 128, 40, 16);
                g.FillRectangle(cam, pos + 19, 132, 28, 9);
                g.FillEllipse(Brushes.Black, pos + 9, 160, 15, 15);
                g.FillEllipse(Brushes.Black, pos + 48, 160, 15, 15);

                // Büyük nesne 2: yürüyen kişi.
                int px = 22 + (kare * 2) % 300;
                using var bas = new SolidBrush(Color.FromArgb(230, 170, 116));
                using var govde = new SolidBrush(Color.FromArgb(26, 47, 154));
                using var bacak = new SolidBrush(Color.FromArgb(32, 34, 40));
                g.FillEllipse(bas, px + 7, 51, 16, 16);
                g.FillRectangle(govde, px + 4, 65, 22, 26);
                g.FillRectangle(govde, px, 68, 30, 12);
                g.FillRectangle(bacak, px + 5, 89, 8, 20);
                g.FillRectangle(bacak, px + 17, 89, 8, 20);

                // Küçük hareketler: farklı yerlerde yaprak ve sinek.
                using var yaprak = new SolidBrush(Color.FromArgb(41, 88, 36));
                for (int i = 0; i < 5; i++)
                {
                    int x = 20 + i * 65 + (kare + i * 3) % 16;
                    int y = 20 + (i % 2) * 14;
                    g.FillEllipse(yaprak, x, y, 9, 5);
                }
                g.FillEllipse(Brushes.Black, 18 + (kare * 3) % 310, 226, 3, 3);

                // Küçük, yarı saydam gölge.
                using var golge = new SolidBrush(Color.FromArgb(100, 0, 0, 0));
                g.FillEllipse(golge, 105 + (kare * 3) % 120, 192, 34, 9);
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
            ResimAta(picHamMaske, null);
            ResimAta(picFiltre, null);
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
        private static List<Bolge> BolgeleriBul(bool[] maske, int w, int h, int minAlan, int minBoyut, out int elenen)
        {
            elenen = 0;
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
                if (b.Alan >= minAlan && b.Sinir.Width >= minBoyut && b.Sinir.Height >= minBoyut)
                    sonuc.Add(b);
                else
                {
                    elenen++;
                    for (int i = 0; i < son; i++) maske[kuyruk[i]] = false;
                }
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
                ResimAta(picHamMaske, null);
                ResimAta(picFiltre, null);
                lblDurum.Text = "Boş sahne referansı ve güncel kare gerekli.";
                return;
            }
            if (guncel.Size != referans.Size)
            {
                ResimAta(picGuncel, (Bitmap)guncel.Clone());
                ResimAta(picHamMaske, null);
                ResimAta(picFiltre, null);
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
            // Ham maskeyi koru: filtreleme öncesi bütün hareketler görülebilir.
            ResimAta(picHamMaske, MaskeResmi(maske, w, h));

            // İsteğe bağlı gölge azaltma: benzer renk oranına sahip orta şiddette
            // koyulaşmalar gölge adayıdır. Koyu gerçek nesneleri de silebileceği için isteğe bağlıdır.
            int golgePiksel = 0;
            if (chkGol.Checked)
            {
                for (int i = 0; i < maske.Length; i++)
                {
                    if (!maske[i]) continue;
                    int k = i * 3;
                    int b0 = referansPikselleri[k], b1 = referansPikselleri[k + 1], b2 = referansPikselleri[k + 2];
                    if (b0 < 20 || b1 < 20 || b2 < 20) continue;
                    double r0 = p[k] / (double)b0, r1 = p[k + 1] / (double)b1, r2 = p[k + 2] / (double)b2;
                    double oran = (r0 + r1 + r2) / 3.0;
                    double dagilim = Math.Max(r0, Math.Max(r1, r2)) - Math.Min(r0, Math.Min(r1, r2));
                    if (oran >= 0.45 && oran <= 0.90 && dagilim <= 0.12)
                    {
                        maske[i] = false;
                        golgePiksel++;
                    }
                }
            }
            List<Bolge> bolgeler = BolgeleriBul(maske, w, h, trkAlan.Value, trkBoyut.Value, out int elenen);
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
            ResimAta(picFiltre, MaskeResmi(maske, w, h));
            lblDurum.Text = $"Büyük bölgeler: {bolgeler.Count} | Elenen küçük bölgeler: {elenen} | Gölge adayları: {golgePiksel} px | {saat.ElapsedMilliseconds} ms";
        }

        private void KareyiKaydet()
        {
            if (picGuncel.Image == null) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "PNG Görüntüsü|*.png", FileName = "hafta9_odev12.png",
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
            ResimAta(picHamMaske, null);
            ResimAta(picFiltre, null);
        }
    }
}
