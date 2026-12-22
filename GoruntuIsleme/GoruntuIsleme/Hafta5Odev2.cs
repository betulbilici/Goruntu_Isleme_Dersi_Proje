using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev2 : Form
    {
        private PictureBox pbOrijinal, pbEkstra, pbKlasik;
        private Label lblBoyut, lblEkstraBaslik, lblEkstraSure, lblKlasikBaslik, lblKlasikSure;
        private Label lblOzet, lblDurum;
        private RadioButton rbConservative, rbCrimmins;
        private RadioButton rbMean, rbMedian, rbGauss;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkYesilArka = Color.FromArgb(220, 252, 231);
        private readonly Color RenkYesilYazi = Color.FromArgb(21, 128, 61);
        private readonly Color RenkSariArka = Color.FromArgb(254, 243, 199);
        private readonly Color RenkSariYazi = Color.FromArgb(180, 83, 9);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);

        public Hafta5Odev2()
        {
            Text = "Hafta 5 - Ödev 2 | Ekstra Yumuşatma Algoritmaları";
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            VarsayilanGorseliYukleVeCalistir();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 5 - Ödev 2 | Ekstra Algoritmalar: Conservative Smoothing & Crimmins Speckle",
                "< Ödev 1", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev1()),
                "Ödev 3a >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev3a()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 310);
            FormGezintiYardimcisi.ModernAltDurumCubuguOlustur(this, "Aktif", out lblDurum, out _);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "ALGORİTMA KARŞILAŞTIRMA",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(18, 16),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 274, 38);
            btnFotoSec.Location = new Point(18, 44);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnKarsilastir = StilButon("Karşılaştır", RenkMavi, Color.White, 170, 36);
            btnKarsilastir.Location = new Point(18, 90);
            btnKarsilastir.Click += (s, e) => Karsilastir();
            pnlSag.Controls.Add(btnKarsilastir);

            Button btnVarsayilan = StilButon("Varsayılan", Color.White, RenkMavi, 96, 36);
            btnVarsayilan.Location = new Point(196, 90);
            btnVarsayilan.Click += (s, e) => VarsayilanGorseliYukleVeCalistir();
            pnlSag.Controls.Add(btnVarsayilan);

            GroupBox grpEkstra = new GroupBox
            {
                Text = "1. Ekstra Yumuşatma Algoritması",
                ForeColor = RenkMavi,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Location = new Point(18, 140),
                Size = new Size(274, 86)
            };
            pnlSag.Controls.Add(grpEkstra);

            rbConservative = new RadioButton
            {
                Text = "Conservative Smoothing (Kenar Koruyan)",
                Checked = true,
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 8.6f),
                Location = new Point(10, 24),
                AutoSize = true
            };
            rbCrimmins = new RadioButton
            {
                Text = "Crimmins Speckle Removal (Benek Giderici)",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 8.6f),
                Location = new Point(10, 52),
                AutoSize = true
            };
            grpEkstra.Controls.Add(rbConservative);
            grpEkstra.Controls.Add(rbCrimmins);

            GroupBox grpKlasik = new GroupBox
            {
                Text = "2. Kıyaslanacak Klasik Filtre (3x3)",
                ForeColor = RenkMavi,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Location = new Point(18, 238),
                Size = new Size(274, 114)
            };
            pnlSag.Controls.Add(grpKlasik);

            rbMean = new RadioButton
            {
                Text = "Mean (Ortalama) Filtresi",
                Checked = true,
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 8.6f),
                Location = new Point(10, 24),
                AutoSize = true
            };
            rbMedian = new RadioButton
            {
                Text = "Median (Ortanca) Filtresi",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 8.6f),
                Location = new Point(10, 52),
                AutoSize = true
            };
            rbGauss = new RadioButton
            {
                Text = "Gauss (Gaussian) Filtresi",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 8.6f),
                Location = new Point(10, 80),
                AutoSize = true
            };
            grpKlasik.Controls.Add(rbMean);
            grpKlasik.Controls.Add(rbMedian);
            grpKlasik.Controls.Add(rbGauss);

            EventHandler secimDegisti = (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    Karsilastir();
            };
            rbConservative.CheckedChanged += secimDegisti;
            rbCrimmins.CheckedChanged += secimDegisti;
            rbMean.CheckedChanged += secimDegisti;
            rbMedian.CheckedChanged += secimDegisti;
            rbGauss.CheckedChanged += secimDegisti;

            // Sağ panel açıklama kutusu
            ModernKartPanel pnlOzet = FormGezintiYardimcisi.ModernOzetPaneliOlustur(new Point(18, 366), new Size(274, 260));
            pnlSag.Controls.Add(pnlOzet);

            lblOzet = new Label
            {
                Text = "Hazır.",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = RenkMetinKoyu,
                BackColor = FormGezintiYardimcisi.AcikMaviZemin,
                Location = new Point(10, 10),
                Size = new Size(254, 240)
            };
            pnlOzet.Controls.Add(lblOzet);

            // Ortadaki 1x3 esnek kart ızgarası
            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = FormGezintiYardimcisi.TemaZemin,
                Padding = new Padding(12, 8, 12, 8)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            Controls.Add(tblKartlar);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tblKartlar);

            tblKartlar.Controls.Add(
                KartOlustur("1. Orijinal (Gürültülü)", "360×280", RenkAcikMavi, RenkMavi, out pbOrijinal, out _, out lblBoyut),
                0, 0);
            tblKartlar.Controls.Add(
                KartOlustur("2. Conservative Smoothing", "0 ms", RenkYesilArka, RenkYesilYazi, out pbEkstra, out lblEkstraBaslik, out lblEkstraSure),
                1, 0);
            tblKartlar.Controls.Add(
                KartOlustur("3. Mean (3x3)", "0 ms", RenkSariArka, RenkSariYazi, out pbKlasik, out lblKlasikBaslik, out lblKlasikSure),
                2, 0);

            _arayuzHazir = true;
        }

        private Panel KartOlustur(string baslik, string rozetMetin, Color rozetArka, Color rozetYazi,
            out PictureBox pb, out Label lblBaslikOut, out Label lblRozet)
        {
            return FormGezintiYardimcisi.ModernResimKartiOlustur(baslik, rozetMetin, rozetArka, rozetYazi, out pb, out lblBaslikOut, out lblRozet);
        }

        private Button StilButon(string metin, Color arkaPlan, Color yaziRengi, int genislik, int yukseklik)
        {
            return FormGezintiYardimcisi.YuvarlakButonOlustur(metin, arkaPlan, yaziRengi, genislik, yukseklik);
        }

        private void VarsayilanGorseliYukleVeCalistir()
        {
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = VarsayilanTestBitmapOlustur(360, 280);
            GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            Karsilastir();
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(245, 247, 250));

                using (Brush lacivert = new SolidBrush(Color.FromArgb(26, 54, 125)))
                    g.FillRectangle(lacivert, 28, 30, 130, 100);

                using (Brush turuncu = new SolidBrush(Color.FromArgb(234, 88, 12)))
                    g.FillEllipse(turuncu, 192, 34, 132, 132);

                using (Pen koyu = new Pen(Color.FromArgb(15, 23, 42), 2))
                {
                    for (int y = 160; y <= 252; y += 10)
                        g.DrawLine(koyu, 28, y, w - 28, y);
                }
            }

            // İnce benek / tuz-biber gürültüsü ekle
            byte[] buf = BitmapOku24(bmp, out int stride);
            Random rnd = new Random(2026);
            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    double p = rnd.NextDouble();
                    int idx = row + x * 3;
                    if (p < 0.025)
                    {
                        buf[idx] = 0; buf[idx + 1] = 0; buf[idx + 2] = 0;
                    }
                    else if (p < 0.05)
                    {
                        buf[idx] = 255; buf[idx + 1] = 255; buf[idx + 2] = 255;
                    }
                }
            }

            bmp.Dispose();
            return BitmapYaz24(buf, w, h, stride);
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap gecici = new Bitmap(ofd.FileName))
                    {
                        Bitmap yeniOrig = new Bitmap(gecici.Width, gecici.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(yeniOrig))
                            g.DrawImage(gecici, 0, 0, gecici.Width, gecici.Height);

                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = yeniOrig;
                    }

                    GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    Karsilastir();
                }
            }
        }

        private void Karsilastir()
        {
            if (_orijinalBitmap == null) return;

            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);

            // 1. Ekstra yumuşatma algoritması
            string ekstraAd = rbConservative.Checked ? "Conservative Smoothing" : "Crimmins Speckle Removal";
            Stopwatch swEkstra = Stopwatch.StartNew();
            byte[] ekstraBuf = rbConservative.Checked
                ? ConservativeSmoothingUygula(origBuf, w, h, stride)
                : CrimminsSpeckleUygula(origBuf, w, h, stride);
            swEkstra.Stop();

            // 2. Klasik 3x3 filtre
            string klasikAd;
            Stopwatch swKlasik = Stopwatch.StartNew();
            byte[] klasikBuf;
            if (rbMedian.Checked)
            {
                klasikAd = "Median (3x3)";
                klasikBuf = Median3x3Uygula(origBuf, w, h, stride);
            }
            else if (rbGauss.Checked)
            {
                klasikAd = "Gauss (3x3)";
                klasikBuf = Gauss3x3Uygula(origBuf, w, h, stride);
            }
            else
            {
                klasikAd = "Mean (3x3)";
                klasikBuf = Mean3x3Uygula(origBuf, w, h, stride);
            }
            swKlasik.Stop();

            GorselAtaVeTemizle(pbEkstra, BitmapYaz24(ekstraBuf, w, h, stride));
            GorselAtaVeTemizle(pbKlasik, BitmapYaz24(klasikBuf, w, h, stride));

            lblEkstraBaslik.Text = $"2. {ekstraAd}";
            lblEkstraSure.Text = $"{swEkstra.ElapsedMilliseconds} ms";
            lblKlasikBaslik.Text = $"3. {klasikAd}";
            lblKlasikSure.Text = $"{swKlasik.ElapsedMilliseconds} ms";

            lblDurum.Text = $"Karşılaştırıldı: {ekstraAd} ({swEkstra.ElapsedMilliseconds} ms) vs {klasikAd} ({swKlasik.ElapsedMilliseconds} ms).";

            lblOzet.Text =
                "ALGORİTMA KIYASI:\n" +
                $"• Ekstra : {ekstraAd} ({swEkstra.ElapsedMilliseconds} ms)\n" +
                $"• Klasik : {klasikAd} ({swKlasik.ElapsedMilliseconds} ms)\n\n" +
                "NASIL ÇALIŞIR?\n" +
                "• Conservative Smoothing: Merkez piksel\n" +
                "  yalnızca 8 komşusunun min-max aralığı\n" +
                "  dışındaysa sınıra çekilir; ince çizgileri\n" +
                "  ve kenarları hiç bulanıklaştırmaz.\n" +
                "• Crimmins Speckle: Komşularıyla parlaklık\n" +
                "  farkı olan benek (speckle) piksellerini\n" +
                "  kademeli olarak dengeler.\n" +
                "• Klasik Mean/Gauss ise tüm resmi\n" +
                "  bulanıklaştırarak kenar keskinliğini azaltır.";
        }

        private static byte[] ConservativeSmoothingUygula(byte[] kaynak, int w, int h, int stride)
        {
            byte[] cikis = new byte[h * stride];
            Buffer.BlockCopy(kaynak, 0, cikis, 0, kaynak.Length);

            for (int y = 1; y < h - 1; y++)
            {
                int row = y * stride;
                for (int x = 1; x < w - 1; x++)
                {
                    int minB = 255, maxB = 0;
                    int minG = 255, maxG = 0;
                    int minR = 255, maxR = 0;

                    for (int j = -1; j <= 1; j++)
                    {
                        int nRow = (y + j) * stride;
                        for (int i = -1; i <= 1; i++)
                        {
                            if (i == 0 && j == 0) continue;
                            int nIdx = nRow + (x + i) * 3;
                            byte b = kaynak[nIdx];
                            byte g = kaynak[nIdx + 1];
                            byte r = kaynak[nIdx + 2];

                            if (b < minB) minB = b; if (b > maxB) maxB = b;
                            if (g < minG) minG = g; if (g > maxG) maxG = g;
                            if (r < minR) minR = r; if (r > maxR) maxR = r;
                        }
                    }

                    int idx = row + x * 3;
                    byte cb = kaynak[idx], cg = kaynak[idx + 1], cr = kaynak[idx + 2];

                    cikis[idx] = cb < minB ? (byte)minB : (cb > maxB ? (byte)maxB : cb);
                    cikis[idx + 1] = cg < minG ? (byte)minG : (cg > maxG ? (byte)maxG : cg);
                    cikis[idx + 2] = cr < minR ? (byte)minR : (cr > maxR ? (byte)maxR : cr);
                }
            }
            return cikis;
        }

        private static byte[] CrimminsSpeckleUygula(byte[] kaynak, int w, int h, int stride)
        {
            byte[] buf = new byte[h * stride];
            Buffer.BlockCopy(kaynak, 0, buf, 0, kaynak.Length);
            byte[] temp = new byte[h * stride];

            int[] dx = { 0, 1, 1, 1 };
            int[] dy = { 1, 0, 1, -1 };

            // 4 yön için karanlık ve parlak benek giderme geçişleri
            for (int iter = 0; iter < 2; iter++)
            {
                for (int d = 0; d < 4; d++)
                {
                    Buffer.BlockCopy(buf, 0, temp, 0, buf.Length);
                    int ox = dx[d], oy = dy[d];

                    for (int y = 1; y < h - 1; y++)
                    {
                        for (int x = 1; x < w - 1; x++)
                        {
                            int cIdx = y * stride + x * 3;
                            int pIdx = (y - oy) * stride + (x - ox) * 3;
                            int nIdx = (y + oy) * stride + (x + ox) * 3;

                            for (int ch = 0; ch < 3; ch++)
                            {
                                int c = buf[cIdx + ch];
                                int a = buf[pIdx + ch];
                                int b = buf[nIdx + ch];

                                // Koyu benek yumuşatma
                                if (a >= c + 2) c++;
                                if (b >= c + 2) c++;
                                // Parlak benek yumuşatma
                                if (a <= c - 2) c--;
                                if (b <= c - 2) c--;

                                temp[cIdx + ch] = Clamp(c);
                            }
                        }
                    }
                    Buffer.BlockCopy(temp, 0, buf, 0, buf.Length);
                }
            }
            return buf;
        }

        private static byte[] Mean3x3Uygula(byte[] kaynak, int w, int h, int stride)
        {
            byte[] cikis = new byte[h * stride];
            Buffer.BlockCopy(kaynak, 0, cikis, 0, kaynak.Length);

            for (int y = 1; y < h - 1; y++)
            {
                int row = y * stride;
                for (int x = 1; x < w - 1; x++)
                {
                    int tB = 0, tG = 0, tR = 0;
                    for (int j = -1; j <= 1; j++)
                    {
                        int nRow = (y + j) * stride;
                        for (int i = -1; i <= 1; i++)
                        {
                            int nIdx = nRow + (x + i) * 3;
                            tB += kaynak[nIdx];
                            tG += kaynak[nIdx + 1];
                            tR += kaynak[nIdx + 2];
                        }
                    }
                    int idx = row + x * 3;
                    cikis[idx] = Clamp((int)Math.Round(tB / 9.0));
                    cikis[idx + 1] = Clamp((int)Math.Round(tG / 9.0));
                    cikis[idx + 2] = Clamp((int)Math.Round(tR / 9.0));
                }
            }
            return cikis;
        }

        private static byte[] Median3x3Uygula(byte[] kaynak, int w, int h, int stride)
        {
            byte[] cikis = new byte[h * stride];
            Buffer.BlockCopy(kaynak, 0, cikis, 0, kaynak.Length);
            byte[] bDizi = new byte[9];
            byte[] gDizi = new byte[9];
            byte[] rDizi = new byte[9];

            for (int y = 1; y < h - 1; y++)
            {
                int row = y * stride;
                for (int x = 1; x < w - 1; x++)
                {
                    int s = 0;
                    for (int j = -1; j <= 1; j++)
                    {
                        int nRow = (y + j) * stride;
                        for (int i = -1; i <= 1; i++)
                        {
                            int nIdx = nRow + (x + i) * 3;
                            bDizi[s] = kaynak[nIdx];
                            gDizi[s] = kaynak[nIdx + 1];
                            rDizi[s] = kaynak[nIdx + 2];
                            s++;
                        }
                    }
                    Array.Sort(bDizi);
                    Array.Sort(gDizi);
                    Array.Sort(rDizi);

                    int idx = row + x * 3;
                    cikis[idx] = bDizi[4];
                    cikis[idx + 1] = gDizi[4];
                    cikis[idx + 2] = rDizi[4];
                }
            }
            return cikis;
        }

        private static byte[] Gauss3x3Uygula(byte[] kaynak, int w, int h, int stride)
        {
            byte[] cikis = new byte[h * stride];
            Buffer.BlockCopy(kaynak, 0, cikis, 0, kaynak.Length);
            int[] k = { 1, 2, 1, 2, 4, 2, 1, 2, 1 };

            for (int y = 1; y < h - 1; y++)
            {
                int row = y * stride;
                for (int x = 1; x < w - 1; x++)
                {
                    int tB = 0, tG = 0, tR = 0, m = 0;
                    for (int j = -1; j <= 1; j++)
                    {
                        int nRow = (y + j) * stride;
                        for (int i = -1; i <= 1; i++)
                        {
                            int nIdx = nRow + (x + i) * 3;
                            int wMat = k[m++];
                            tB += kaynak[nIdx] * wMat;
                            tG += kaynak[nIdx + 1] * wMat;
                            tR += kaynak[nIdx + 2] * wMat;
                        }
                    }
                    int idx = row + x * 3;
                    cikis[idx] = Clamp((int)Math.Round(tB / 16.0));
                    cikis[idx + 1] = Clamp((int)Math.Round(tG / 16.0));
                    cikis[idx + 2] = Clamp((int)Math.Round(tR / 16.0));
                }
            }
            return cikis;
        }

        private static void GorselAtaVeTemizle(PictureBox pb, Bitmap yeniBmp)
        {
            Image eski = pb.Image;
            pb.Image = yeniBmp;
            if (!ReferenceEquals(eski, yeniBmp))
                eski?.Dispose();
            pb.Refresh();
        }

        private static byte[] BitmapOku24(Bitmap bmp, out int stride)
        {
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData data = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                stride = data.Stride;
                byte[] buf = new byte[stride * bmp.Height];
                Marshal.Copy(data.Scan0, buf, 0, buf.Length);
                return buf;
            }
            finally
            {
                bmp.UnlockBits(data);
            }
        }

        private static Bitmap BitmapYaz24(byte[] buf, int w, int h, int stride)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData data = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                Marshal.Copy(buf, 0, data.Scan0, buf.Length);
            }
            finally
            {
                bmp.UnlockBits(data);
            }
            return bmp;
        }

        private static byte Clamp(int deger) => (byte)(deger < 0 ? 0 : (deger > 255 ? 255 : deger));
    }
}