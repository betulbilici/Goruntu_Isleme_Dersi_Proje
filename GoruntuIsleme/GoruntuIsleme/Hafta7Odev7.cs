using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta7Odev7 : Form
    {
        private PictureBox pbOrijinal, pbEnerjiHaritasi, pbKirpilmisSonuc;
        private Label lblBoyut, lblEnerjiDurum, lblSonucBoyut, lblHedefGenislik, lblHedefYukseklik;
        private TrackBar trkGenislikYuzde, trkYukseklikYuzde;
        private CheckBox chkDikisleriGoster;
        private Button btnUygula;

        private Bitmap _orijinalBitmap;
        private bool _islemSuruyor = false;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);

        public Hafta7Odev7()
        {
            Text = "Hafta 7 - Ödev 7 (Araştırma) | Sobel Tabanlı İçerik Kırması (Seam Carving)";
            Size = new Size(1380, 820);
            MinimumSize = new Size(1180, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekGorseliYukle();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 335,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Controls.Add(pnlSag);

            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = RenkArkaPlan,
                Padding = new Padding(16, 14, 16, 10)
            };
            Controls.Add(pnlUst);

            FlowLayoutPanel pnlNavButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 415,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnHafta8 = FormGezintiYardimcisi.OvalNavButonOlustur("Hafta 8 →", true, 120, 36);
            btnHafta8.Margin = new Padding(8, 0, 0, 0);
            btnHafta8.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta8Odev1());
            pnlNavButonlar.Controls.Add(btnHafta8);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 120, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 6", Color.White, RenkMavi, 110, 36);
            btnOnceki.FlatAppearance.BorderSize = 1;
            btnOnceki.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev6());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 7 • Ödev 7",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                Location = new Point(20, 20),
                Padding = new Padding(8, 4, 8, 4)
            };
            pnlUst.Controls.Add(lblRozet);

            Label lblBaslik = new Label
            {
                Text = "Sobel Enerjili İçerik Tabanlı İmge Ölçekleme (Seam Carving)",
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 20)
            };
            pnlUst.Controls.Add(lblBaslik);

            int icGen = 300;

            Label lblPanelBaslik = new Label
            {
                Text = "SEAM CARVING KONTROLLERİ",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 146, 36);
            btnFotoSec.Location = new Point(16, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnOrnek = StilButon("Örnek Sahne", Color.FromArgb(51, 65, 85), Color.White, 146, 36);
            btnOrnek.Location = new Point(170, 42);
            btnOrnek.Click += async (s, e) =>
            {
                if (_islemSuruyor) return;
                OrnekGorseliYukle();
                await SeamCarvingUygulaAsync();
            };
            pnlSag.Controls.Add(btnOrnek);

            btnUygula = StilButon("Kırp / Ölçekle", RenkMavi, Color.White, 192, 36);
            btnUygula.Location = new Point(16, 86);
            btnUygula.Click += async (s, e) => await SeamCarvingUygulaAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 100, 36);
            btnTemizle.Location = new Point(216, 86);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            lblHedefGenislik = new Label
            {
                Text = "Hedef Genişlik: %75",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 134),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblHedefGenislik);

            trkGenislikYuzde = new TrackBar
            {
                Location = new Point(16, 156),
                Width = icGen,
                Height = 36,
                AutoSize = false,
                Minimum = 50,
                Maximum = 100,
                Value = 75,
                TickFrequency = 10
            };
            trkGenislikYuzde.Scroll += (s, e) => lblHedefGenislik.Text = $"Hedef Genişlik: %{trkGenislikYuzde.Value}";
            pnlSag.Controls.Add(trkGenislikYuzde);

            lblHedefYukseklik = new Label
            {
                Text = "Hedef Yükseklik: %100",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 196),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblHedefYukseklik);

            trkYukseklikYuzde = new TrackBar
            {
                Location = new Point(16, 218),
                Width = icGen,
                Height = 36,
                AutoSize = false,
                Minimum = 60,
                Maximum = 100,
                Value = 100,
                TickFrequency = 10
            };
            trkYukseklikYuzde.Scroll += (s, e) => lblHedefYukseklik.Text = $"Hedef Yükseklik: %{trkYukseklikYuzde.Value}";
            pnlSag.Controls.Add(trkYukseklikYuzde);

            chkDikisleriGoster = new CheckBox
            {
                Text = "Silinen Sobel dikişlerini kırmızı çiz",
                Checked = true,
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Location = new Point(16, 260),
                AutoSize = true
            };
            pnlSag.Controls.Add(chkDikisleriGoster);

            Panel pnlBilgi = new Panel
            {
                Location = new Point(16, 292),
                Size = new Size(icGen, 420),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlBilgi);

            Label lblBilgiBaslik = new Label
            {
                Text = "ALGORİTMA ADIMLARI",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlBilgi.Controls.Add(lblBilgiBaslik);

            Label lblAciklama = new Label
            {
                Text = string.Join(Environment.NewLine, new[]
                {
                    "1. Enerji Matrisi:",
                    "   Sobel Gx ve Gy gradyanlarından E = sqrt(Gx² + Gy²) hesaplanır.",
                    "",
                    "2. Kümülatif Maliyet (DP):",
                    "   Her satır/sütunda üst komşulardan minimum maliyet seçilerek dikiş tablosu kurulur.",
                    "",
                    "3. Dikiş Silme:",
                    "   Düşük enerjili (düz/arka plan) piksellerden geçen yol çıkarılır; yüksek enerjili nesneler korunur.",
                    "",
                    "• İpucu: Performans için seçilen resim otomatik olarak en fazla 320px genişliğe ölçeklenir."
                }),
                Font = new Font("Segoe UI", 8.4f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(icGen - 24, 370)
            };
            pnlBilgi.Controls.Add(lblAciklama);

            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(14, 4, 14, 14)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("Sobel Enerji ve Dikiş Haritası", "Hazır", out pbEnerjiHaritasi, out lblEnerjiDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("İçerik Kırmalı Çıktı", "0×0", out pbKirpilmisSonuc, out lblSonucBoyut), 2, 0);
        }

        private void OrnekGorseliYukle()
        {
            int w = 320, h = 240;
            Bitmap yeni = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(yeni))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(135, 195, 235));

                using (SolidBrush denizFircasi = new SolidBrush(Color.FromArgb(56, 130, 190)))
                using (SolidBrush kuleFircasi = new SolidBrush(Color.FromArgb(220, 38, 38)))
                using (SolidBrush pencereFircasi = new SolidBrush(Color.White))
                using (SolidBrush catiFircasi = new SolidBrush(Color.FromArgb(250, 204, 21)))
                {
                    g.FillRectangle(denizFircasi, 0, 155, w, h - 155);
                    g.FillRectangle(kuleFircasi, 142, 70, 36, 115);
                    g.FillRectangle(pencereFircasi, 146, 95, 28, 22);
                    g.FillRectangle(pencereFircasi, 146, 140, 28, 22);
                    g.FillPolygon(catiFircasi, new[]
                    {
                new Point(136, 70), new Point(160, 35), new Point(184, 70)
            });
                }
            }

            GorseliAta(pbOrijinal, yeni, disposeOld: false);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = yeni;
            lblBoyut.Text = $"{w}×{h}";
        }

        private static void GorseliAta(PictureBox pb, Bitmap yeni, bool disposeOld = true)
        {
            Image eski = pb.Image;
            pb.Image = yeni;
            if (disposeOld && !ReferenceEquals(eski, yeni))
                eski?.Dispose();
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = RenkKart, Margin = new Padding(6), Padding = new Padding(10) };
            Panel pnlKartUst = new Panel { Dock = DockStyle.Top, Height = 26, BackColor = Color.Transparent };
            kart.Controls.Add(pnlKartUst);

            lblRozet = new Label { Text = rozetMetin, Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = RenkMavi, BackColor = RenkAcikMavi, AutoSize = true, Dock = DockStyle.Right, Padding = new Padding(5, 2, 5, 2) };
            pnlKartUst.Controls.Add(lblRozet);

            Label lbl = new Label { Text = baslik, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = RenkMetinKoyu, Dock = DockStyle.Left, AutoSize = true };
            pnlKartUst.Controls.Add(lbl);

            pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(15, 23, 42) };
            kart.Controls.Add(pb);
            pb.BringToFront();
            return kart;
        }

        private Button StilButon(string metin, Color arkaPlan, Color yaziRengi, int genislik, int yukseklik)
        {
            if (arkaPlan == RenkMavi || arkaPlan == Color.White)
                return FormGezintiYardimcisi.OvalNavButonOlustur(metin, arkaPlan == RenkMavi, genislik, yukseklik);

            Button btn = new Button { Text = metin, Size = new Size(genislik, yukseklik), BackColor = arkaPlan, ForeColor = yaziRengi, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap yeni;
                    using (Bitmap yuklenen = new Bitmap(ofd.FileName))
                    {
                        int maxW = 320, maxH = 260;
                        double oran = Math.Min(1.0, Math.Min((double)maxW / yuklenen.Width, (double)maxH / yuklenen.Height));
                        int w = Math.Max(60, (int)(yuklenen.Width * oran));
                        int h = Math.Max(60, (int)(yuklenen.Height * oran));

                        yeni = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(yeni))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.DrawImage(yuklenen, 0, 0, w, h);
                        }
                    }

                    GorseliAta(pbOrijinal, yeni, disposeOld: false);
                    _orijinalBitmap?.Dispose();
                    _orijinalBitmap = yeni;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    _ = SeamCarvingUygulaAsync();
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            GorseliAta(pbOrijinal, null);
            GorseliAta(pbEnerjiHaritasi, null);
            GorseliAta(pbKirpilmisSonuc, null);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblEnerjiDurum.Text = "Hazır";
            lblSonucBoyut.Text = "0×0";
        }

        private static double[,] SobelEnerjiHesapla(Color[,] goruntu, int w, int h)
        {
            double[,] enerji = new double[w, h];
            for (int y = 0; y < h; y++)
            {
                int yPrev = Math.Max(0, y - 1);
                int yNext = Math.Min(h - 1, y + 1);
                for (int x = 0; x < w; x++)
                {
                    int xPrev = Math.Max(0, x - 1);
                    int xNext = Math.Min(w - 1, x + 1);

                    double g00 = Gri(goruntu[xPrev, yPrev]), g10 = Gri(goruntu[x, yPrev]), g20 = Gri(goruntu[xNext, yPrev]);
                    double g01 = Gri(goruntu[xPrev, y]), g21 = Gri(goruntu[xNext, y]);
                    double g02 = Gri(goruntu[xPrev, yNext]), g12 = Gri(goruntu[x, yNext]), g22 = Gri(goruntu[xNext, yNext]);

                    double gx = -g00 + g20 - 2 * g01 + 2 * g21 - g02 + g22;
                    double gy = -g00 - 2 * g10 - g20 + g02 + 2 * g12 + g22;
                    enerji[x, y] = Math.Sqrt(gx * gx + gy * gy);
                }
            }
            return enerji;
        }

        private static double Gri(Color c) => 0.114 * c.B + 0.587 * c.G + 0.299 * c.R;

        private static int[] DikeyDikisBul(double[,] enerji, int w, int h)
        {
            double[,] dp = new double[w, h];
            int[,] geri = new int[w, h];

            for (int x = 0; x < w; x++) dp[x, 0] = enerji[x, 0];

            for (int y = 1; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    double enKucuk = dp[x, y - 1];
                    int secilenX = x;

                    if (x > 0 && dp[x - 1, y - 1] < enKucuk) { enKucuk = dp[x - 1, y - 1]; secilenX = x - 1; }
                    if (x < w - 1 && dp[x + 1, y - 1] < enKucuk) { enKucuk = dp[x + 1, y - 1]; secilenX = x + 1; }

                    dp[x, y] = enerji[x, y] + enKucuk;
                    geri[x, y] = secilenX;
                }
            }

            int[] dikis = new int[h];
            int minX = 0;
            for (int x = 1; x < w; x++)
                if (dp[x, h - 1] < dp[minX, h - 1]) minX = x;

            dikis[h - 1] = minX;
            for (int y = h - 1; y > 0; y--)
                dikis[y - 1] = geri[dikis[y], y];

            return dikis;
        }

        private static Color[,] DikeyDikisSil(Color[,] src, int w, int h, int[] dikis)
        {
            Color[,] dst = new Color[w - 1, h];
            for (int y = 0; y < h; y++)
            {
                int skipX = dikis[y];
                int dx = 0;
                for (int x = 0; x < w; x++)
                {
                    if (x == skipX) continue;
                    dst[dx++, y] = src[x, y];
                }
            }
            return dst;
        }

        private static Color[,] TranspozAl(Color[,] src, int w, int h)
        {
            Color[,] dst = new Color[h, w];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    dst[y, x] = src[x, y];
            return dst;
        }

        private async Task SeamCarvingUygulaAsync()
        {
            if (_islemSuruyor || _orijinalBitmap == null) return;
            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblEnerjiDurum.Text = "...";

            int hedefW = Math.Max(20, (int)(_orijinalBitmap.Width * (trkGenislikYuzde.Value / 100.0)));
            int hedefH = Math.Max(20, (int)(_orijinalBitmap.Height * (trkYukseklikYuzde.Value / 100.0)));
            bool dikisleriGoster = chkDikisleriGoster.Checked;
            Bitmap kopya = (Bitmap)_orijinalBitmap.Clone();

            var sonuc = await Task.Run(() =>
            {
                int w = kopya.Width, h = kopya.Height;
                Color[,] aktif = BitmapToColorGrid(kopya, w, h);

                double[,] ilkEnerji = SobelEnerjiHesapla(aktif, w, h);
                Bitmap enerjiBmp = EnerjiToBitmap(ilkEnerji, w, h);

                int silinecekGenislik = Math.Max(0, w - hedefW);
                int silinecekYukseklik = Math.Max(0, h - hedefH);

                int curW = w, curH = h;
                for (int i = 0; i < silinecekGenislik; i++)
                {
                    double[,] enerji = SobelEnerjiHesapla(aktif, curW, curH);
                    int[] dikis = DikeyDikisBul(enerji, curW, curH);

                    if (dikisleriGoster && i % 2 == 0)
                    {
                        for (int y = 0; y < curH && y < h; y++)
                            if (dikis[y] < w) enerjiBmp.SetPixel(dikis[y], y, Color.Red);
                    }

                    aktif = DikeyDikisSil(aktif, curW, curH, dikis);
                    curW--;
                }

                if (silinecekYukseklik > 0)
                {
                    aktif = TranspozAl(aktif, curW, curH);
                    int tW = curH, tH = curW;
                    for (int i = 0; i < silinecekYukseklik; i++)
                    {
                        double[,] enerji = SobelEnerjiHesapla(aktif, tW, tH);
                        int[] dikis = DikeyDikisBul(enerji, tW, tH);
                        aktif = DikeyDikisSil(aktif, tW, tH, dikis);
                        tW--;
                    }
                    aktif = TranspozAl(aktif, tW, tH);
                    curW = tH;
                    curH = tW;
                }

                Bitmap sonucBmp = ColorGridToBitmap(aktif, curW, curH);
                return (enerjiBmp, sonucBmp, silinecekGenislik + silinecekYukseklik);
            });

            kopya.Dispose();
            GorseliAta(pbEnerjiHaritasi, sonuc.Item1);
            GorseliAta(pbKirpilmisSonuc, sonuc.Item2);
            lblEnerjiDurum.Text = $"{sonuc.Item3} dikiş";
            lblSonucBoyut.Text = $"{sonuc.Item2.Width}×{sonuc.Item2.Height}";

            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }

        private static Color[,] BitmapToColorGrid(Bitmap bmp, int w, int h)
        {
            Color[,] grid = new Color[w, h];
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            byte[] buf = new byte[bd.Stride * h];
            Marshal.Copy(bd.Scan0, buf, 0, buf.Length);
            bmp.UnlockBits(bd);

            for (int y = 0; y < h; y++)
            {
                int row = y * bd.Stride;
                for (int x = 0; x < w; x++)
                {
                    int i = row + x * 3;
                    grid[x, y] = Color.FromArgb(buf[i + 2], buf[i + 1], buf[i]);
                }
            }
            return grid;
        }

        private static Bitmap ColorGridToBitmap(Color[,] grid, int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            byte[] buf = new byte[bd.Stride * h];

            for (int y = 0; y < h; y++)
            {
                int row = y * bd.Stride;
                for (int x = 0; x < w; x++)
                {
                    int i = row + x * 3;
                    Color c = grid[x, y];
                    buf[i] = c.B;
                    buf[i + 1] = c.G;
                    buf[i + 2] = c.R;
                }
            }

            Marshal.Copy(buf, 0, bd.Scan0, buf.Length);
            bmp.UnlockBits(bd);
            return bmp;
        }

        private static Bitmap EnerjiToBitmap(double[,] enerji, int w, int h)
        {
            double max = 1.0;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (enerji[x, y] > max) max = enerji[x, y];

            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            byte[] buf = new byte[bd.Stride * h];

            for (int y = 0; y < h; y++)
            {
                int row = y * bd.Stride;
                for (int x = 0; x < w; x++)
                {
                    byte val = (byte)Math.Min(255, (enerji[x, y] / max) * 255.0);
                    int i = row + x * 3;
                    buf[i] = val;
                    buf[i + 1] = val;
                    buf[i + 2] = val;
                }
            }

            Marshal.Copy(buf, 0, bd.Scan0, buf.Length);
            bmp.UnlockBits(bd);
            return bmp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbOrijinal?.Image?.Dispose();
                pbEnerjiHaritasi?.Image?.Dispose();
                pbKirpilmisSonuc?.Image?.Dispose();
                _orijinalBitmap?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}