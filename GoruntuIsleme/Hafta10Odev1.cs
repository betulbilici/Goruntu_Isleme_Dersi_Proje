using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    // Hafta 10 - Ödev 1: Mantıksal operatörlerin günlük kullanımı.
    // Fotoğraf düzenleme: AND, NOT ve OR ile arka plan değiştirme.
    // W10 s. 26 uygulama içi ödev: maske dışındaki alanı ortalama filtre ile bulanıklaştırma.
    public class Hafta10Odev1 : Form
    {
        private PictureBox picOn, picArka, picMaske, picAnd, picTersAnd, picSonuc;
        private Label lblDurum, lblMaske;
        private ModernSurgu trkEsik, trkBulaniklik;
        private CheckBox chkTers, chkBulanik;
        private Rectangle? hedefAlan, secimOnizleme;
        private Point? secimBaslangici;
        private Bitmap? onPlan, arkaPlan, ozelMaske;
        private readonly System.Windows.Forms.Timer canliGuncellemeTimer = new System.Windows.Forms.Timer { Interval = 120 };
        private bool hazir;

        public Hafta10Odev1()
        {
            Text = "Hafta 10 - Ödev 1 | Mantıksal Operatörler ile Fotoğraf Montajı";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            canliGuncellemeTimer.Tick += (s, e) =>
            {
                canliGuncellemeTimer.Stop();
                if (!IsDisposed) Hesapla();
            };
            OrnekYukle();
            hazir = true;
            FormClosed += (s, e) =>
            {
                canliGuncellemeTimer.Stop();
                canliGuncellemeTimer.Dispose();
                onPlan?.Dispose();
                arkaPlan?.Dispose();
                ozelMaske?.Dispose();
                foreach (PictureBox p in new[] { picOn, picArka, picMaske, picAnd, picTersAnd, picSonuc })
                    ResimAta(p, null);
            };
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Mantıksal Operatörlerle Fotoğraf Düzenleme",
                "< Hafta 9", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev12()),
                "Ödev 2 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta10Odev2()),
                 haftaRozetMetni: "HAFTA 10 • ÖDEV 1");
            Panel sag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 305);
            sag.AutoScroll = true;
            int y = 14;
            void Baslik(string metin)
            {
                sag.Controls.Add(new Label
                {
                    Text = metin,
                    Location = new Point(16, y),
                    Size = new Size(260, 19),
                    Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
                });
                y += 23;
            }
            Control Buton(string metin, bool birincil, Action eylem)
            {
                var b = FormGezintiYardimcisi.ModernButonOlustur(metin, birincil, 260, 32);
                b.Location = new Point(16, y);
                b.Click += (s, e) => eylem();
                sag.Controls.Add(b);
                y += 38;
                return b;
            }

            Baslik("İŞLEM SEÇİMİ");
            chkBulanik = new CheckBox
            {
                Text = "Dış kısımları bulanıklaştır",
                Location = new Point(16, y),
                Size = new Size(260, 27),
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            sag.Controls.Add(chkBulanik);
            y += 31;
            Baslik("GÖRÜNTÜ KAYNAKLARI");
            Buton("Ön Plan Fotoğrafını Seç", true, () => DosyaSec(0));
            Control btnArkaPlan = Buton("Yeni Arka Planı Seç", false, () => DosyaSec(1));
            Buton("Örnek Fotoğrafları Yükle", false, OrnekYukle);
            Buton("Özel İkili Maske Seç", false, () => DosyaSec(2));
            Buton("Otomatik Maskeye Dön", false, () =>
            {
                KaynakAta(ref ozelMaske, null);
                SecimiTemizle();
                lblMaske.Text = "Maske: otomatik kenar rengi";
                Hesapla();
            });
            Buton("Sonucu PNG Olarak Kaydet", false, SonucuKaydet);
            y += 6;
            Baslik("MASKE AYARLARI");

            lblMaske = new Label
            {
                Text = "Maske: otomatik kenar rengi",
                Location = new Point(16, y),
                Size = new Size(260, 24),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            sag.Controls.Add(lblMaske);
            y += 28;
            Label lblEsik = new Label
            {
                Text = "Arka plan renk toleransı: 30",
                Location = new Point(16, y),
                Size = new Size(260, 20),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            sag.Controls.Add(lblEsik);
            y += 22;
            trkEsik = new ModernSurgu
            {
                Location = new Point(16, y),
                Width = 260,
                Minimum = 5,
                Maximum = 120,
                Value = 30
            };
            trkEsik.ValueChanged += (s, e) =>
            {
                lblEsik.Text = $"Arka plan renk toleransı: {trkEsik.Value}";
                if (hazir) { canliGuncellemeTimer.Stop(); canliGuncellemeTimer.Start(); }
            };
            sag.Controls.Add(trkEsik);
            y += 30;
            chkTers = new CheckBox
            {
                Text = "Maskeyi tersle (NOT)",
                Location = new Point(16, y),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            chkTers.CheckedChanged += (s, e) =>
            {
                if (hazir) Hesapla();
            };
            sag.Controls.Add(chkTers);
            y += 32;
            Label lblBulaniklik = new Label
            {
                Text = "Bulanıklık yarıçapı: 15 px",
                Location = new Point(16, y),
                Size = new Size(260, 20),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Enabled = false
            };
            sag.Controls.Add(lblBulaniklik);
            y += 22;
            trkBulaniklik = new ModernSurgu
            {
                Location = new Point(16, y),
                Width = 260,
                Minimum = 3,
                Maximum = 30,
                Value = 15,
                Enabled = false
            };
            trkBulaniklik.ValueChanged += (s, e) =>
            {
                lblBulaniklik.Text = $"Bulanıklık yarıçapı: {trkBulaniklik.Value} px";
                if (hazir && chkBulanik.Checked) { canliGuncellemeTimer.Stop(); canliGuncellemeTimer.Start(); }
            };
            sag.Controls.Add(trkBulaniklik);
            y += 32;
            Buton("Mantıksal İşlemleri Uygula", true, Hesapla);
            var bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y + 4), new Size(260, 205), out Label aciklama);
            string varsayilanBilgi = "Günlük kullanım: fotoğrafta arka plan değiştirme.\n" +
                            "M = 255: ön plan, M = 0: arka plan.\n\n" +
                            "P = A AND M\n" +
                            "Z = B AND NOT(M)\n" +
                            "Q = P OR Z\n" +
                            "İşlemler RGB kanallarında 8 bit olarak yapılır.";
            aciklama.Text = varsayilanBilgi;
            sag.Controls.Add(bilgi);
            chkBulanik.CheckedChanged += (s, e) =>
            {
                bool bulanik = chkBulanik.Checked;
                btnArkaPlan.Enabled = !bulanik;
                trkBulaniklik.Enabled = bulanik;
                lblBulaniklik.Enabled = bulanik;
                if (!bulanik && hedefAlan.HasValue)
                {
                    SecimiTemizle();
                    lblMaske.Text = "Maske: otomatik kenar rengi";
                }
                aciklama.Text = bulanik
                    ? "Uygulama ödevi (s. 26): dış kısımları bulanıklaştırma.\n" +
                      "A üzerinde fareyle sürükleyerek hedefi seçin. Otomatik veya özel maske de kullanılabilir.\n" +
                      "B = OrtalamaFiltre(A)\n" +
                      "Q = (A AND M) OR (B AND NOT(M))"
                    : varsayilanBilgi;
                picOn.Cursor = bulanik ? Cursors.Cross : Cursors.Default;
                Hesapla();
            };

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                ColumnCount = 3,
                RowCount = 3,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            for (int i = 0; i < 3; i++) tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            picOn = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 0, "1. Ön Plan A");
            picArka = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Arka Plan / Bulanık B");
            picMaske = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 2, 0, "3. İkili Maske M");
            picAnd = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "4. A AND M");
            picTersAnd = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "5. B AND NOT(M)");
            picSonuc = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 2, 1, "6. OR • Sonuç");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur("Fotoğrafları seçin.", out lblDurum, "ÖDEV 1");
            tablo.Controls.Add(analiz, 0, 2);
            tablo.SetColumnSpan(analiz, 3);
            Controls.Add(tablo);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, ust, sag, tablo);

            foreach (PictureBox kutu in new[] { picOn, picArka, picMaske, picAnd, picTersAnd, picSonuc })
                kutu.DoubleClick += (s, e) =>
                {
                    if (kutu != picOn || !chkBulanik.Checked) BuyukGoster(kutu);
                };
            picOn.MouseDown += HedefSecimiBaslat;
            picOn.MouseMove += HedefSecimiSurdur;
            picOn.MouseUp += HedefSecimiBitir;
            picOn.Paint += HedefCercevesiniCiz;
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

        private void OrnekYukle()
        {
            using Bitmap? a = BitmapYardimcisi.OrnekGorselYukle("kisi_onplan.jpg");
            using Bitmap? b = BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");
            if (a == null || b == null)
            {
                lblDurum.Text = "Örnekler bulunamadı. Kendi fotoğraflarınızı seçin.";
                return;
            }
            KaynakAta(ref onPlan, BitmapYardimcisi.BoyutSinirla(a, 720));
            KaynakAta(ref arkaPlan, BitmapYardimcisi.BoyutSinirla(b, 720));
            KaynakAta(ref ozelMaske, null);
            SecimiTemizle();
            trkEsik.Value = 30;
            chkTers.Checked = false;
            lblMaske.Text = "Maske: otomatik kenar rengi";
            Hesapla();
        }

        private void DosyaSec(int tip)
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec(tip == 0 ? "Ön Planı Seç" :
                tip == 1 ? "Arka Planı Seç" : "Siyah Beyaz Maskeyi Seç");
            if (yol == null) return;
            try
            {
                using Bitmap ham = new Bitmap(yol);
                Bitmap yeni = BitmapYardimcisi.BoyutSinirla(ham, 720);
                if (tip == 0)
                {
                    KaynakAta(ref onPlan, yeni);
                    KaynakAta(ref ozelMaske, null);
                    SecimiTemizle();
                    lblMaske.Text = "Maske: otomatik kenar rengi";
                }
                else if (tip == 1) KaynakAta(ref arkaPlan, yeni);
                else
                {
                    KaynakAta(ref ozelMaske, yeni);
                    SecimiTemizle();
                    lblMaske.Text = "Maske: kullanıcı görüntüsü";
                }
                Hesapla();
            }
            catch (Exception ex) { MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi"); }
        }

        // Arka planın oranını koruyarak ön planla aynı boyuta kırpar.
        private static Bitmap BoyutaUydur(Bitmap im, int w, int h)
        {
            float oran = Math.Max(w / (float)im.Width, h / (float)im.Height);
            float sw = w / oran, sh = h / oran;
            var alan = new RectangleF((im.Width - sw) / 2, (im.Height - sh) / 2, sw, sh);
            var sonuc = new Bitmap(w, h);
            using var g = Graphics.FromImage(sonuc);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(im, new RectangleF(0, 0, w, h), alan, GraphicsUnit.Pixel);
            return sonuc;
        }

        // Portre, düz/az değişken fon önünde olduğunda sol ve sağ kenardaki
        // renkleri satır bazında örnekleyerek yerel arka plan rengi tahmin edilir.
        private static bool[] OtomatikMaske(Bitmap im, int esik)
        {
            int w = im.Width, h = im.Height;
            var aday = new bool[w * h];
            int n = Math.Max(1, Math.Min(8, w / 5));
            for (int y = 0; y < h; y++)
            {
                double lr = 0, lg = 0, lb = 0, rr = 0, rg = 0, rb = 0;
                for (int z = 0; z < n; z++)
                {
                    Color l = im.GetPixel(z, y), r = im.GetPixel(w - 1 - z, y);
                    lr += l.R; lg += l.G; lb += l.B;
                    rr += r.R; rg += r.G; rb += r.B;
                }
                lr /= n; lg /= n; lb /= n; rr /= n; rg /= n; rb /= n;
                for (int x = 0; x < w; x++)
                {
                    double t = x / (double)Math.Max(1, w - 1);
                    Color c = im.GetPixel(x, y);
                    double dr = c.R - ((1 - t) * lr + t * rr);
                    double dg = c.G - ((1 - t) * lg + t * rg);
                    double db = c.B - ((1 - t) * lb + t * rb);
                    aday[y * w + x] = dr * dr + dg * dg + db * db <= esik * esik;
                }
            }
            // Üst ve yan kenarlara bağlı fon piksellerini 4-komşulukla bul.
            // Böylece kişinin içindeki fona benzer renkler mümkün olduğunca korunur.
            var zemin = new bool[w * h];
            var kuyruk = new int[w * h];
            int ilk = 0, son = 0;
            void Ekle(int x, int y)
            {
                if (x < 0 || y < 0 || x >= w || y >= h) return;
                int i = y * w + x;
                if (!aday[i] || zemin[i]) return;
                zemin[i] = true;
                kuyruk[son++] = i;
            }
            for (int x = 0; x < w; x++) Ekle(x, 0);
            for (int y = 0; y < h; y++) { Ekle(0, y); Ekle(w - 1, y); }
            while (ilk < son)
            {
                int p = kuyruk[ilk++], x = p % w, y = p / w;
                Ekle(x - 1, y); Ekle(x + 1, y); Ekle(x, y - 1); Ekle(x, y + 1);
            }
            // Fon olmayan pikseller: M = 255 (true).
            for (int i = 0; i < zemin.Length; i++) zemin[i] = !zemin[i];
            return zemin;
        }

        // Seçim çerçevesi ekran koordinatlarında değil, gerçek resim koordinatlarında saklanır.
        private RectangleF ResimGosterimAlani()
        {
            if (onPlan == null || picOn.ClientSize.Width <= 0 || picOn.ClientSize.Height <= 0)
                return RectangleF.Empty;
            float w = onPlan.Width, h = onPlan.Height;
            float cw = picOn.ClientSize.Width, ch = picOn.ClientSize.Height;
            switch (picOn.SizeMode)
            {
                case PictureBoxSizeMode.Zoom:
                    float oran = Math.Min(cw / w, ch / h);
                    return new RectangleF((cw - w * oran) / 2f, (ch - h * oran) / 2f, w * oran, h * oran);
                case PictureBoxSizeMode.StretchImage:
                    return new RectangleF(0, 0, cw, ch);
                case PictureBoxSizeMode.CenterImage:
                    return new RectangleF((cw - w) / 2f, (ch - h) / 2f, w, h);
                default:
                    return new RectangleF(0, 0, w, h);
            }
        }

        private Point? ResimNoktasi(Point p, bool sinirla)
        {
            if (onPlan == null) return null;
            RectangleF alan = ResimGosterimAlani();
            if (alan.Width <= 0 || alan.Height <= 0) return null;
            if (!sinirla && !alan.Contains(p.X, p.Y)) return null;
            int x = (int)Math.Floor((p.X - alan.X) * onPlan.Width / alan.Width);
            int y = (int)Math.Floor((p.Y - alan.Y) * onPlan.Height / alan.Height);
            return new Point(Math.Clamp(x, 0, onPlan.Width - 1), Math.Clamp(y, 0, onPlan.Height - 1));
        }

        private static Rectangle SecimDikdortgeni(Point a, Point b)
        {
            return Rectangle.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                Math.Max(a.X, b.X) + 1, Math.Max(a.Y, b.Y) + 1);
        }

        private void SecimiTemizle()
        {
            hedefAlan = null;
            secimOnizleme = null;
            secimBaslangici = null;
            picOn.Invalidate();
        }

        private void HedefSecimiBaslat(object? sender, MouseEventArgs e)
        {
            if (!chkBulanik.Checked || e.Button != MouseButtons.Left) return;
            secimBaslangici = ResimNoktasi(e.Location, false);
            if (secimBaslangici.HasValue)
            {
                secimOnizleme = SecimDikdortgeni(secimBaslangici.Value, secimBaslangici.Value);
                picOn.Capture = true;
                picOn.Invalidate();
            }
        }

        private void HedefSecimiSurdur(object? sender, MouseEventArgs e)
        {
            if (!secimBaslangici.HasValue || e.Button != MouseButtons.Left) return;
            Point? bitis = ResimNoktasi(e.Location, true);
            if (bitis.HasValue)
                secimOnizleme = SecimDikdortgeni(secimBaslangici.Value, bitis.Value);
            picOn.Invalidate();
        }

        private void HedefSecimiBitir(object? sender, MouseEventArgs e)
        {
            if (!secimBaslangici.HasValue || e.Button != MouseButtons.Left) return;
            Point? bitis = ResimNoktasi(e.Location, true);
            Rectangle? secim = bitis.HasValue ? SecimDikdortgeni(secimBaslangici.Value, bitis.Value) : null;
            secimBaslangici = null;
            secimOnizleme = null;
            picOn.Capture = false;
            if (secim.HasValue && secim.Value.Width >= 2 && secim.Value.Height >= 2)
            {
                KaynakAta(ref ozelMaske, null);
                hedefAlan = secim;
                lblMaske.Text = "Maske: fareyle seçilen hedef";
                Hesapla();
            }
            picOn.Invalidate();
        }

        private void HedefCercevesiniCiz(object? sender, PaintEventArgs e)
        {
            if (!chkBulanik.Checked || onPlan == null) return;
            Rectangle? secim = secimOnizleme ?? hedefAlan;
            if (!secim.HasValue) return;
            RectangleF alan = ResimGosterimAlani();
            Rectangle r = secim.Value;
            float sx = alan.Width / onPlan.Width, sy = alan.Height / onPlan.Height;
            using var kalem = new Pen(Color.DeepSkyBlue, 2f) { DashStyle = DashStyle.Dash };
            e.Graphics.DrawRectangle(kalem, alan.X + r.X * sx, alan.Y + r.Y * sy,
                Math.Max(0, r.Width * sx - 1), Math.Max(0, r.Height * sy - 1));
        }

        // Kare ortalama (Mean) filtresi: iki geçişli kayan toplam.
        // Yarıçap r için çekirdek boyutu (2r+1)^2; kenarda en yakın piksel tekrarlanır.
        // Ara geçişte bölme yapılmaz, böylece yuvarlama yalnızca tam 2B ortalama sonunda olur.
        private static Bitmap Bulaniklastir(Bitmap im, int yaricap)
        {
            int w = im.Width, h = im.Height, n = 2 * yaricap + 1, alan = n * n;
            int[] r = new int[w * h], g = new int[w * h], b = new int[w * h];
            int[] hr = new int[w * h], hg = new int[w * h], hb = new int[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = im.GetPixel(x, y);
                    int i = y * w + x;
                    r[i] = c.R; g[i] = c.G; b[i] = c.B;
                }
            for (int y = 0; y < h; y++)
            {
                int satir = y * w, sr = 0, sg = 0, sb = 0;
                for (int k = -yaricap; k <= yaricap; k++)
                {
                    int i = satir + Math.Clamp(k, 0, w - 1);
                    sr += r[i]; sg += g[i]; sb += b[i];
                }
                for (int x = 0; x < w; x++)
                {
                    int i = satir + x;
                    hr[i] = sr; hg[i] = sg; hb[i] = sb;
                    int cikan = satir + Math.Clamp(x - yaricap, 0, w - 1);
                    int giren = satir + Math.Clamp(x + yaricap + 1, 0, w - 1);
                    sr += r[giren] - r[cikan]; sg += g[giren] - g[cikan]; sb += b[giren] - b[cikan];
                }
            }
            var sonuc = new Bitmap(w, h);
            for (int x = 0; x < w; x++)
            {
                int sr = 0, sg = 0, sb = 0;
                for (int k = -yaricap; k <= yaricap; k++)
                {
                    int i = Math.Clamp(k, 0, h - 1) * w + x;
                    sr += hr[i]; sg += hg[i]; sb += hb[i];
                }
                for (int y = 0; y < h; y++)
                {
                    sonuc.SetPixel(x, y, Color.FromArgb((sr + alan / 2) / alan,
                        (sg + alan / 2) / alan, (sb + alan / 2) / alan));
                    int cikan = Math.Clamp(y - yaricap, 0, h - 1) * w + x;
                    int giren = Math.Clamp(y + yaricap + 1, 0, h - 1) * w + x;
                    sr += hr[giren] - hr[cikan]; sg += hg[giren] - hg[cikan]; sb += hb[giren] - hb[cikan];
                }
            }
            return sonuc;
        }

        private void Hesapla()
        {
            ResimAta(picOn, onPlan == null ? null : (Bitmap)onPlan.Clone());
            bool bulanik = chkBulanik.Checked;
            ResimAta(picArka, bulanik || arkaPlan == null ? null : (Bitmap)arkaPlan.Clone());
            if (onPlan == null || (!bulanik && arkaPlan == null))
            {
                CiktilariTemizle();
                lblDurum.Text = bulanik ? "Önce fotoğrafı seçin." : "Ön plan ve yeni arka plan seçin.";
                return;
            }
            int w = onPlan.Width, h = onPlan.Height;
            if (ozelMaske != null && ozelMaske.Size != onPlan.Size)
            {
                CiktilariTemizle();
                lblDurum.Text = "Özel maske ve ön plan aynı boyutta olmalıdır.";
                return;
            }
            var sure = Stopwatch.StartNew();
            using Bitmap b = bulanik ? Bulaniklastir(onPlan, trkBulaniklik.Value) : BoyutaUydur(arkaPlan!, w, h);
            ResimAta(picArka, (Bitmap)b.Clone());
            bool[] secili = new bool[w * h];
            if (bulanik && hedefAlan.HasValue)
            {
                Rectangle r = Rectangle.Intersect(hedefAlan.Value, new Rectangle(0, 0, w, h));
                for (int y = r.Top; y < r.Bottom; y++)
                    for (int x = r.Left; x < r.Right; x++)
                        secili[y * w + x] = true;
            }
            else if (ozelMaske == null)
                secili = OtomatikMaske(onPlan, trkEsik.Value);
            else
            {
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        Color c = ozelMaske.GetPixel(x, y);
                        secili[y * w + x] = (c.R + c.G + c.B) / 3 >= 128;
                    }
            }

            var maske = new Bitmap(w, h);
            var andOn = new Bitmap(w, h);
            var andZemin = new Bitmap(w, h);
            var final = new Bitmap(w, h);
            int onPiksel = 0;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    bool on = chkTers.Checked ? !secili[y * w + x] : secili[y * w + x];
                    int M = on ? 255 : 0;
                    int tersM = (~M) & 255; // 8-bit NOT
                    if (on) onPiksel++;
                    Color A = onPlan.GetPixel(x, y), B = b.GetPixel(x, y);

                    // Hocanın 8 bit AND ve OR doğruluk tablolarının C# bitsel karşılığı.
                    int pr = A.R & M, pg = A.G & M, pb = A.B & M;
                    int zr = B.R & tersM, zg = B.G & tersM, zb = B.B & tersM;
                    maske.SetPixel(x, y, Color.FromArgb(M, M, M));
                    andOn.SetPixel(x, y, Color.FromArgb(pr, pg, pb));
                    andZemin.SetPixel(x, y, Color.FromArgb(zr, zg, zb));
                    final.SetPixel(x, y, Color.FromArgb(pr | zr, pg | zg, pb | zb));
                }
            ResimAta(picMaske, maske);
            ResimAta(picAnd, andOn);
            ResimAta(picTersAnd, andZemin);
            ResimAta(picSonuc, final);
            lblDurum.Text = $"{(bulanik ? "Mean + " : "")}AND + NOT + OR | Ön plan: %{100.0 * onPiksel / (w * h):F1} | İşlem: {sure.ElapsedMilliseconds} ms";
            picOn.Invalidate();
        }

        private void CiktilariTemizle()
        {
            ResimAta(picMaske, null);
            ResimAta(picAnd, null);
            ResimAta(picTersAnd, null);
            ResimAta(picSonuc, null);
        }

        private void BuyukGoster(PictureBox kutu)
        {
            if (kutu.Image == null) return;
            using var form = new Form { Text = "Görüntü Önizleme", WindowState = FormWindowState.Maximized };
            using var kopya = new Bitmap(kutu.Image);
            var pic = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = kopya };
            form.Controls.Add(pic);
            form.ShowDialog(this);
            pic.Image = null;
        }

        private void SonucuKaydet()
        {
            if (picSonuc.Image == null) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "PNG Görüntüsü|*.png",
                FileName = "hafta10_odev1.png",
                DefaultExt = "png",
                AddExtension = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                picSonuc.Image.Save(dlg.FileName, ImageFormat.Png);
                lblDurum.Text = "Sonuç kaydedildi.";
            }
            catch (Exception ex) { MessageBox.Show("Kayıt hatası: " + ex.Message, "Bilgi"); }
        }
    }
}
