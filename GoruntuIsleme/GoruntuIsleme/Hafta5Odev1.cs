using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta5Odev1 : Form
    {
        private Bitmap aktifResim;
        private bool yukleniyor = false;

        public Hafta5Odev1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1280, 720);
            yukleniyor = true;
            cmbResimTipi.SelectedIndex = 0;
            cmbSablon.SelectedIndex = 0;
            yukleniyor = false;

            aktifResim = OrnekResimUret(0);
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            FiltreleriCalistir();
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Form1());
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev2());
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap ham = new Bitmap(ofd.FileName);
                    // Büyük fotoğraflarda 9x9 Median hızını korumak için en fazla 450px genişliğe ölçekle
                    if (ham.Width > 450)
                    {
                        int yeniH = (int)(ham.Height * (450.0 / ham.Width));
                        aktifResim = new Bitmap(ham, new Size(450, yeniH));
                        ham.Dispose();
                    }
                    else
                    {
                        aktifResim = ham;
                    }

                    pbOrijinal.Image = aktifResim;
                    lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
                    FiltreleriCalistir();
                }
            }
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            FiltreleriCalistir();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            cmbResimTipi.SelectedIndex = 0;
            cmbSablon.SelectedIndex = 0;
            aktifResim = OrnekResimUret(0);
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            FiltreleriCalistir();
        }

        private void cmbResimTipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            aktifResim = OrnekResimUret(cmbResimTipi.SelectedIndex);
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            FiltreleriCalistir();
        }

        private void cmbSablon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            FiltreleriCalistir();
        }

        private int SeciliSablonBoyutu()
        {
            switch (cmbSablon.SelectedIndex)
            {
                case 0: return 3;
                case 1: return 5;
                case 2: return 7;
                default: return 9;
            }
        }

        private void FiltreleriCalistir()
        {
            if (aktifResim == null) return;
            int k = SeciliSablonBoyutu();
            string kEtiket = $"{k}x{k}";

            Stopwatch sw = Stopwatch.StartNew();
            Bitmap meanImg = MeanFiltresiUygula(aktifResim, k);
            sw.Stop();
            long meanMs = sw.ElapsedMilliseconds;

            sw.Restart();
            Bitmap medianImg = MedianFiltresiUygula(aktifResim, k);
            sw.Stop();
            long medianMs = sw.ElapsedMilliseconds;

            sw.Restart();
            double sigma = k / 3.0;
            Bitmap gaussImg = GaussFiltresiUygula(aktifResim, k, sigma);
            sw.Stop();
            long gaussMs = sw.ElapsedMilliseconds;

            pbMean.Image = meanImg;
            pbMedian.Image = medianImg;
            pbGauss.Image = gaussImg;

            lblMeanRozet.Text = $"{kEtiket} • {meanMs} ms";
            lblMedianRozet.Text = $"{kEtiket} • {medianMs} ms";
            lblGaussRozet.Text = $"{kEtiket} • {gaussMs} ms";

            double psnrMean = HesaplaPSNR(aktifResim, meanImg);
            double psnrMedian = HesaplaPSNR(aktifResim, medianImg);
            double psnrGauss = HesaplaPSNR(aktifResim, gaussImg);

            lblAnalizMetin.Text =
                $"KARŞILAŞTIRMA SONUCU ({kEtiket}):\r\n" +
                $"• Görüntü Tipi : {cmbResimTipi.Text}\r\n" +
                $"• Gauss Sigma (σ) : {sigma:F2}\r\n\r\n" +
                $"İŞLEM SÜRESİ & PSNR:\r\n" +
                $"• Mean   : {meanMs} ms | PSNR: {psnrMean:F2} dB\r\n" +
                $"• Median : {medianMs} ms | PSNR: {psnrMedian:F2} dB\r\n" +
                $"• Gauss  : {gaussMs} ms | PSNR: {psnrGauss:F2} dB\r\n\r\n" +
                $"TEKNİK YORUM:\r\n" +
                $"• Tuz-biber gürültüsünü en iyi Median temizler; Mean ve Gauss gürültüyü yayar.\r\n" +
                $"• Yüz/manzara yumuşatmada Gauss kenarları Mean'e göre daha doğal korur.\r\n" +
                $"• Şablon 9x9'a büyüdükçe bulanıklık artar, tekrarlayan çizgiler silikleşir.";

            lblDurum.Text = $"Tamamlandı: {kEtiket} şablon ile Mean ({meanMs} ms), Median ({medianMs} ms) ve Gauss ({gaussMs} ms) uygulandı.";
        }

        private Bitmap OrnekResimUret(int tip)
        {
            int w = 360, h = 240;
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                if (tip == 0) // 1. Tuz-Biber Gürültülü
                {
                    g.Clear(Color.FromArgb(65, 105, 150));
                    g.FillEllipse(Brushes.Gold, 45, 45, 95, 95);
                    g.FillRectangle(Brushes.Coral, 175, 55, 130, 120);
                    g.DrawString("TEST", new Font("Segoe UI", 22, FontStyle.Bold), Brushes.White, 195, 95);
                    Random rnd = new Random(42);
                    for (int i = 0; i < 4500; i++)
                    {
                        int rx = rnd.Next(w);
                        int ry = rnd.Next(h);
                        bmp.SetPixel(rx, ry, rnd.Next(2) == 0 ? Color.White : Color.Black);
                    }
                }
                else if (tip == 1) // 2. Tekrarlayan Çizgiler / Izgara
                {
                    g.Clear(Color.White);
                    for (int x = 0; x < w; x += 8)
                        g.DrawLine(new Pen(Color.FromArgb(30, 41, 59), 3), x, 0, x, h);
                    for (int y = 0; y < h; y += 16)
                        g.DrawLine(new Pen(Color.Crimson, 2), 0, y, w, y);
                }
                else if (tip == 2) // 3. Yüz / Saç Dokusu Simülasyonu
                {
                    g.Clear(Color.FromArgb(226, 232, 240));
                    g.FillEllipse(new SolidBrush(Color.FromArgb(245, 203, 167)), 115, 35, 130, 170);
                    g.FillEllipse(Brushes.Black, 148, 95, 16, 12);
                    g.FillEllipse(Brushes.Black, 196, 95, 16, 12);
                    g.DrawArc(new Pen(Color.Brown, 3), 155, 135, 50, 30, 15, 150);
                    Pen sacKalem = new Pen(Color.FromArgb(55, 35, 20), 2);
                    for (int i = 0; i < 95; i++)
                    {
                        g.DrawBezier(sacKalem, 110 + (i % 15), 40 + i, 90, 90 + i, 95, 150 + (i % 40), 115, 205);
                        g.DrawBezier(sacKalem, 250 - (i % 15), 40 + i, 270, 90 + i, 265, 150 + (i % 40), 245, 205);
                    }
                }
                else // 4. Manzara / Ufuk ve Detaylar
                {
                    g.Clear(Color.FromArgb(125, 211, 252));
                    g.FillEllipse(Brushes.Khaki, 260, 28, 48, 48);
                    g.FillPolygon(new SolidBrush(Color.FromArgb(71, 85, 105)), new[] { new Point(0, 155), new Point(95, 65), new Point(195, 155) });
                    g.FillPolygon(new SolidBrush(Color.FromArgb(100, 116, 139)), new[] { new Point(130, 155), new Point(245, 55), new Point(360, 155) });
                    g.FillRectangle(new SolidBrush(Color.FromArgb(34, 197, 94)), 0, 155, w, 85);
                    for (int x = 20; x < w; x += 35)
                    {
                        g.FillRectangle(Brushes.SaddleBrown, x, 140, 6, 25);
                        g.FillEllipse(Brushes.DarkGreen, x - 10, 120, 26, 26);
                    }
                }
            }
            return bmp;
        }

        private Bitmap MeanFiltresiUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] srcBytes = new byte[stride * h];
            byte[] dstBytes = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, srcBytes, 0, srcBytes.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int sumB = 0, sumG = 0, sumR = 0, count = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = rowOffset + nx * 3;
                            sumB += srcBytes[idx];
                            sumG += srcBytes[idx + 1];
                            sumR += srcBytes[idx + 2];
                            count++;
                        }
                    }
                    int dstIdx = y * stride + x * 3;
                    dstBytes[dstIdx] = (byte)(sumB / count);
                    dstBytes[dstIdx + 1] = (byte)(sumG / count);
                    dstBytes[dstIdx + 2] = (byte)(sumR / count);
                }
            }

            Marshal.Copy(dstBytes, 0, dstData.Scan0, dstBytes.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private Bitmap MedianFiltresiUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            int pencereBoyutu = k * k;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] srcBytes = new byte[stride * h];
            byte[] dstBytes = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, srcBytes, 0, srcBytes.Length);

            byte[] listB = new byte[pencereBoyutu];
            byte[] listG = new byte[pencereBoyutu];
            byte[] listR = new byte[pencereBoyutu];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int n = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = rowOffset + nx * 3;
                            listB[n] = srcBytes[idx];
                            listG[n] = srcBytes[idx + 1];
                            listR[n] = srcBytes[idx + 2];
                            n++;
                        }
                    }
                    Array.Sort(listB);
                    Array.Sort(listG);
                    Array.Sort(listR);

                    int mid = pencereBoyutu / 2;
                    int dstIdx = y * stride + x * 3;
                    dstBytes[dstIdx] = listB[mid];
                    dstBytes[dstIdx + 1] = listG[mid];
                    dstBytes[dstIdx + 2] = listR[mid];
                }
            }

            Marshal.Copy(dstBytes, 0, dstData.Scan0, dstBytes.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private Bitmap GaussFiltresiUygula(Bitmap kaynak, int k, double sigma)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            double[,] kernel = new double[k, k];
            double toplamAgirlik = 0;

            for (int ky = -r; ky <= r; ky++)
            {
                for (int kx = -r; kx <= r; kx++)
                {
                    double deger = Math.Exp(-(kx * kx + ky * ky) / (2.0 * sigma * sigma));
                    kernel[ky + r, kx + r] = deger;
                    toplamAgirlik += deger;
                }
            }

            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] srcBytes = new byte[stride * h];
            byte[] dstBytes = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, srcBytes, 0, srcBytes.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    double sumB = 0, sumG = 0, sumR = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = rowOffset + nx * 3;
                            double wgt = kernel[ky + r, kx + r];
                            sumB += srcBytes[idx] * wgt;
                            sumG += srcBytes[idx + 1] * wgt;
                            sumR += srcBytes[idx + 2] * wgt;
                        }
                    }
                    int dstIdx = y * stride + x * 3;
                    dstBytes[dstIdx] = (byte)Math.Min(255, Math.Max(0, sumB / toplamAgirlik));
                    dstBytes[dstIdx + 1] = (byte)Math.Min(255, Math.Max(0, sumG / toplamAgirlik));
                    dstBytes[dstIdx + 2] = (byte)Math.Min(255, Math.Max(0, sumR / toplamAgirlik));
                }
            }

            Marshal.Copy(dstBytes, 0, dstData.Scan0, dstBytes.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private double HesaplaPSNR(Bitmap b1, Bitmap b2)
        {
            double mse = 0;
            int w = b1.Width, h = b1.Height;
            for (int y = 0; y < h; y += 2)
            {
                for (int x = 0; x < w; x += 2)
                {
                    Color c1 = b1.GetPixel(x, y);
                    Color c2 = b2.GetPixel(x, y);
                    double diff = (c1.R - c2.R) * (c1.R - c2.R) +
                                  (c1.G - c2.G) * (c1.G - c2.G) +
                                  (c1.B - c2.B) * (c1.B - c2.B);
                    mse += diff / 3.0;
                }
            }
            mse /= ((w / 2.0) * (h / 2.0));
            if (mse < 1e-6) return 99.0;
            return 10.0 * Math.Log10((255.0 * 255.0) / mse);
        }
    }
}