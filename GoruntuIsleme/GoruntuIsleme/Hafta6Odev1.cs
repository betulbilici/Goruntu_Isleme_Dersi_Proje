using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta6Odev1 : Form
    {
        private Bitmap aktifResim;
        private bool hazir = false;

        public Hafta6Odev1()
        {
            InitializeComponent();
            aktifResim = HafifBulanikTestResmiUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            cmbSablon.SelectedIndex = 0; // 3x3
            hazir = true;
            NetlestirVeKarsilastir();
        }

        private void btnOncekiHafta_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev8());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.AnaFormaDon(this);
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev2());
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap ham = new Bitmap(ofd.FileName);
                    if (ham.Width > 440)
                    {
                        int yeniH = (int)(ham.Height * (440.0 / ham.Width));
                        aktifResim = new Bitmap(ham, new Size(440, yeniH));
                        ham.Dispose();
                    }
                    else
                    {
                        aktifResim = ham;
                    }
                    pbOrijinal.Image = aktifResim;
                    lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
                    NetlestirVeKarsilastir();
                }
            }
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            NetlestirVeKarsilastir();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            tbKatsayi.Value = 15;
            cmbSablon.SelectedIndex = 0;
            chkKenarGoster.Checked = false;
            aktifResim = HafifBulanikTestResmiUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            NetlestirVeKarsilastir();
        }

        private void AyarDegisti(object sender, EventArgs e)
        {
            if (hazir) NetlestirVeKarsilastir();
        }

        private void NetlestirVeKarsilastir()
        {
            if (aktifResim == null) return;

            double kAgirlik = tbKatsayi.Value / 10.0;
            lblKatsayiDeger.Text = $"{kAgirlik:F2}";
            int sablon = cmbSablon.SelectedIndex == 0 ? 3 : (cmbSablon.SelectedIndex == 1 ? 5 : 7);
            bool sadeceKenar = chkKenarGoster.Checked;

            Stopwatch sw = Stopwatch.StartNew();
            Bitmap bulanikMean = MeanBulanikUygula(aktifResim, sablon);
            Bitmap netMean = UnsharpMaskUygula(aktifResim, bulanikMean, kAgirlik, sadeceKenar);
            sw.Stop();
            long meanMs = sw.ElapsedMilliseconds;
            bulanikMean.Dispose();

            sw.Restart();
            Bitmap bulanikMedian = MedianBulanikUygula(aktifResim, sablon);
            Bitmap netMedian = UnsharpMaskUygula(aktifResim, bulanikMedian, kAgirlik, sadeceKenar);
            sw.Stop();
            long medianMs = sw.ElapsedMilliseconds;
            bulanikMedian.Dispose();

            sw.Restart();
            Bitmap bulanikGauss = GaussBulanikUygula(aktifResim, sablon);
            Bitmap netGauss = UnsharpMaskUygula(aktifResim, bulanikGauss, kAgirlik, sadeceKenar);
            sw.Stop();
            long gaussMs = sw.ElapsedMilliseconds;
            bulanikGauss.Dispose();

            pbMean.Image = netMean;
            pbMedian.Image = netMedian;
            pbGauss.Image = netGauss;

            lblMeanRozet.Text = $"Mean • {meanMs} ms";
            lblMedianRozet.Text = $"Median • {medianMs} ms";
            lblGaussRozet.Text = $"Gauss • {gaussMs} ms";

            lblMeanBaslik.Text = sadeceKenar ? "2. Kenar Görüntüsü (Orijinal − Mean)" : "2. Mean Tabanlı Netleştirme";
            lblMedianBaslik.Text = sadeceKenar ? "3. Kenar Görüntüsü (Orijinal − Median)" : "3. Median Tabanlı Netleştirme";
            lblGaussBaslik.Text = sadeceKenar ? "4. Kenar Görüntüsü (Orijinal − Gauss)" : "4. Gauss Tabanlı Netleştirme";

            lblAnalizMetin.Text =
                $"UNSHARP MASKING ANALİZİ:\r\n" +
                $"• Şablon : {sablon}x{sablon} | Ağırlık k = {kAgirlik:F2}\r\n" +
                $"• Mean   : {meanMs} ms\r\n" +
                $"• Median : {medianMs} ms\r\n" +
                $"• Gauss  : {gaussMs} ms\r\n\r\n" +
                $"YÖNTEM FARKLARI:\r\n" +
                $"• Mean: Kenarları belirginleştirir ancak kenar etrafında hafif hale (halo) etkisi bırakabilir.\r\n" +
                $"• Median: Tuz-biber gürültüsünü keskinleştirmeden yalnızca gerçek nesne sınırlarını netleştirir.\r\n" +
                $"• Gauss: Merkez ağırlıklı olduğu için en doğal ve yumuşak geçişli netleştirmeyi verir.";

            lblDurum.Text = sadeceKenar
                ? $"Kenar görüntüleri (Orijinal − Bulanık) {sablon}x{sablon} şablon için çıkarıldı."
                : $"Netleştirme tamamlandı: Orijinal + {kAgirlik:F2} × (Orijinal − Bulanık) | Şablon: {sablon}x{sablon}.";
        }

        private Bitmap UnsharpMaskUygula(Bitmap orijinal, Bitmap bulanik, double k, bool sadeceKenar)
        {
            int w = orijinal.Width, h = orijinal.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData oData = orijinal.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData bData = bulanik.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData sData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = oData.Stride;
            byte[] oBytes = new byte[stride * h];
            byte[] bBytes = new byte[stride * h];
            byte[] sBytes = new byte[stride * h];

            Marshal.Copy(oData.Scan0, oBytes, 0, oBytes.Length);
            Marshal.Copy(bData.Scan0, bBytes, 0, bBytes.Length);

            for (int i = 0; i < oBytes.Length; i++)
            {
                // Kenar Görüntüsü = Orijinal - Bulanık
                int kenar = oBytes[i] - bBytes[i];
                if (sadeceKenar)
                {
                    // Kenar farkını görünür kılmak için mutlak farkı 2.5x güçlendir
                    int gorunurKenar = (int)Math.Min(255, Math.Abs(kenar) * 2.5);
                    sBytes[i] = (byte)gorunurKenar;
                }
                else
                {
                    // Netleştirilmiş = Orijinal + k * Kenar
                    double net = oBytes[i] + k * kenar;
                    sBytes[i] = (byte)Math.Min(255, Math.Max(0, net));
                }
            }

            Marshal.Copy(sBytes, 0, sData.Scan0, sBytes.Length);
            orijinal.UnlockBits(oData);
            bulanik.UnlockBits(bData);
            sonuc.UnlockBits(sData);
            return sonuc;
        }

        private Bitmap MeanBulanikUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData sData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            int stride = sData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(sData.Scan0, src, 0, src.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int b = 0, g = 0, red = 0, c = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        int row = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = row + nx * 3;
                            b += src[idx]; g += src[idx + 1]; red += src[idx + 2]; c++;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)(b / c); dst[dIdx + 1] = (byte)(g / c); dst[dIdx + 2] = (byte)(red / c);
                }
            }
            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData); sonuc.UnlockBits(dData);
            return sonuc;
        }

        private Bitmap MedianBulanikUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2, len = k * k;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData sData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            int stride = sData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(sData.Scan0, src, 0, src.Length);
            byte[] lb = new byte[len], lg = new byte[len], lr = new byte[len];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int n = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        int row = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = row + nx * 3;
                            lb[n] = src[idx]; lg[n] = src[idx + 1]; lr[n] = src[idx + 2]; n++;
                        }
                    }
                    Array.Sort(lb); Array.Sort(lg); Array.Sort(lr);
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = lb[len / 2]; dst[dIdx + 1] = lg[len / 2]; dst[dIdx + 2] = lr[len / 2];
                }
            }
            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData); sonuc.UnlockBits(dData);
            return sonuc;
        }

        private Bitmap GaussBulanikUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            double sigma = k / 2.5;
            double[,] kernel = new double[k, k];
            double sumW = 0;
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                {
                    double val = Math.Exp(-(x * x + y * y) / (2 * sigma * sigma));
                    kernel[y + r, x + r] = val;
                    sumW += val;
                }

            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData sData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            int stride = sData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(sData.Scan0, src, 0, src.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    double b = 0, g = 0, red = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        int row = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = row + nx * 3;
                            double wgt = kernel[ky + r, kx + r];
                            b += src[idx] * wgt; g += src[idx + 1] * wgt; red += src[idx + 2] * wgt;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)(b / sumW); dst[dIdx + 1] = (byte)(g / sumW); dst[dIdx + 2] = (byte)(red / sumW);
                }
            }
            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData); sonuc.UnlockBits(dData);
            return sonuc;
        }

        private Bitmap HafifBulanikTestResmiUret()
        {
            int w = 360, h = 240;
            Bitmap keskin = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(keskin))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(241, 245, 249));
                g.FillRectangle(new SolidBrush(Color.FromArgb(30, 58, 138)), 25, 30, 135, 110);
                g.FillEllipse(new SolidBrush(Color.FromArgb(234, 88, 12)), 195, 30, 130, 130);
                g.DrawString("NETLEŞTİRME", new Font("Segoe UI", 18, FontStyle.Bold), Brushes.Black, 90, 175);
                for (int i = 0; i < 6; i++)
                    g.DrawLine(new Pen(Color.DarkGreen, 2), 35, 50 + i * 14, 145, 50 + i * 14);
            }
            // Netleştirme farkı net görünsün diye başlangıç görüntüsünü 3x3 hafif yumuşat
            Bitmap hafifBulanik = MeanBulanikUygula(keskin, 3);
            keskin.Dispose();
            return hafifBulanik;
        }
    }
}