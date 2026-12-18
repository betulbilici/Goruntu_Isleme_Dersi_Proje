using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta6Odev2 : Form
    {
        private Bitmap kaynakHamResim;
        private bool hazir = false;

        public Hafta6Odev2()
        {
            InitializeComponent();
            kaynakHamResim = VarsayilanSahneUret();
            cmbSablonSet.SelectedIndex = 0;       // 3x3 -> 5x5 -> 7x7
            cmbYontem.SelectedIndex = 0;          // Gauss
            cmbGirisBulaniklik.SelectedIndex = 0; // Orta bulanık giriş (5x5)
            hazir = true;
            KademeliNetlestir();
        }

        private void btnOncekiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev1());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Form1());
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev3());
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
                        kaynakHamResim = new Bitmap(ham, new Size(440, yeniH));
                        ham.Dispose();
                    }
                    else
                    {
                        kaynakHamResim = ham;
                    }
                    KademeliNetlestir();
                }
            }
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            KademeliNetlestir();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            cmbSablonSet.SelectedIndex = 0;
            cmbYontem.SelectedIndex = 0;
            cmbGirisBulaniklik.SelectedIndex = 0;
            tbKatsayi.Value = 14;
            kaynakHamResim = VarsayilanSahneUret();
            KademeliNetlestir();
        }

        private void AyarDegisti(object sender, EventArgs e)
        {
            if (hazir) KademeliNetlestir();
        }

        private void KademeliNetlestir()
        {
            if (kaynakHamResim == null) return;

            double kAgirlik = tbKatsayi.Value / 10.0;
            lblKatsayiDeger.Text = $"{kAgirlik:F2}";

            int[] sablonlar = cmbSablonSet.SelectedIndex == 0
                ? new int[] { 3, 5, 7 }
                : new int[] { 5, 7, 9 };

            bool gaussMu = cmbYontem.SelectedIndex == 0;

            // Bulanık giriş görüntüsünü hazırla
            Bitmap bulanikGiris;
            if (cmbGirisBulaniklik.SelectedIndex == 0)
                bulanikGiris = GaussBulanikUygula(kaynakHamResim, 5);
            else if (cmbGirisBulaniklik.SelectedIndex == 1)
                bulanikGiris = GaussBulanikUygula(kaynakHamResim, 7);
            else
                bulanikGiris = new Bitmap(kaynakHamResim);

            pbGiris.Image = bulanikGiris;
            lblBoyutRozet.Text = $"{bulanikGiris.Width}×{bulanikGiris.Height}";

            // Kademe 1: En küçük şablon
            Stopwatch sw = Stopwatch.StartNew();
            Bitmap asama1 = TekKademeNetlestir(bulanikGiris, sablonlar[0], kAgirlik, gaussMu);
            sw.Stop();
            long ms1 = sw.ElapsedMilliseconds;

            // Kademe 2: Orta şablon
            sw.Restart();
            Bitmap asama2 = TekKademeNetlestir(bulanikGiris, sablonlar[1], kAgirlik, gaussMu);
            sw.Stop();
            long ms2 = sw.ElapsedMilliseconds;

            // Kademe 3: En büyük şablon
            sw.Restart();
            Bitmap asama3 = TekKademeNetlestir(bulanikGiris, sablonlar[2], kAgirlik, gaussMu);
            sw.Stop();
            long ms3 = sw.ElapsedMilliseconds;

            pbAsama1.Image = asama1;
            pbAsama2.Image = asama2;
            pbAsama3.Image = asama3;

            lblAsama1Baslik.Text = $"2. Kademe 1 ({sablonlar[0]}x{sablonlar[0]} Şablon)";
            lblAsama2Baslik.Text = $"3. Kademe 2 ({sablonlar[1]}x{sablonlar[1]} Şablon)";
            lblAsama3Baslik.Text = $"4. Kademe 3 ({sablonlar[2]}x{sablonlar[2]} Şablon)";

            lblAsama1Rozet.Text = $"{sablonlar[0]}x{sablonlar[0]} • {ms1} ms";
            lblAsama2Rozet.Text = $"{sablonlar[1]}x{sablonlar[1]} • {ms2} ms";
            lblAsama3Rozet.Text = $"{sablonlar[2]}x{sablonlar[2]} • {ms3} ms";
            lblKademeRozet.Text = $"{sablonlar[0]}x{sablonlar[0]} → {sablonlar[1]}x{sablonlar[1]} → {sablonlar[2]}x{sablonlar[2]}";

            lblAnalizMetin.Text =
                $"KADEMELİ ŞABLON KARŞILAŞTIRMASI:\r\n" +
                $"• 1. Kademe ({sablonlar[0]}x{sablonlar[0]}) : {ms1} ms\r\n" +
                $"• 2. Kademe ({sablonlar[1]}x{sablonlar[1]}) : {ms2} ms\r\n" +
                $"• 3. Kademe ({sablonlar[2]}x{sablonlar[2]}) : {ms3} ms\r\n\r\n" +
                $"GÖZLEM VE SONUÇ:\r\n" +
                $"• Küçük şablon ({sablonlar[0]}x{sablonlar[0]}) yalnızca ince doku ve mikro kenarları keskinleştirir.\r\n" +
                $"• Şablon {sablonlar[1]}x{sablonlar[1]} ve {sablonlar[2]}x{sablonlar[2]} boyutuna büyüdükçe daha geniş komşuluk farkı alındığı için bulanık nesne sınırları çok daha güçlü belirginleşir ve yerel kontrast artar.";

            lblDurum.Text = $"Kademeli netleştirme tamamlandı ({lblKademeRozet.Text} | k = {kAgirlik:F2}).";
        }

        private Bitmap TekKademeNetlestir(Bitmap giris, int sablonBoyut, double k, bool gaussMu)
        {
            Bitmap bulanikRef = gaussMu
                ? GaussBulanikUygula(giris, sablonBoyut)
                : MeanBulanikUygula(giris, sablonBoyut);

            int w = giris.Width, h = giris.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData gData = giris.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData bData = bulanikRef.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData sData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = gData.Stride;
            byte[] gBytes = new byte[stride * h];
            byte[] bBytes = new byte[stride * h];
            byte[] sBytes = new byte[stride * h];

            Marshal.Copy(gData.Scan0, gBytes, 0, gBytes.Length);
            Marshal.Copy(bData.Scan0, bBytes, 0, bBytes.Length);

            for (int i = 0; i < gBytes.Length; i++)
            {
                int kenar = gBytes[i] - bBytes[i];
                double net = gBytes[i] + k * kenar;
                sBytes[i] = (byte)Math.Min(255, Math.Max(0, net));
            }

            Marshal.Copy(sBytes, 0, sData.Scan0, sBytes.Length);
            giris.UnlockBits(gData);
            bulanikRef.UnlockBits(bData);
            sonuc.UnlockBits(sData);
            bulanikRef.Dispose();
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

        private Bitmap GaussBulanikUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            double sigma = k / 2.4;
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

        private Bitmap VarsayilanSahneUret()
        {
            int w = 360, h = 240;
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(241, 245, 249));
                g.FillRectangle(new SolidBrush(Color.FromArgb(15, 23, 42)), 25, 25, 130, 115);
                g.FillEllipse(new SolidBrush(Color.FromArgb(2, 132, 199)), 195, 25, 135, 115);
                g.DrawString("KADEMELİ", new Font("Segoe UI", 22, FontStyle.Bold), Brushes.Crimson, 92, 165);
                for (int i = 0; i < 6; i++)
                    g.DrawLine(new Pen(Color.Gold, 3), 38, 42 + i * 16, 142, 42 + i * 16);
            }
            return bmp;
        }
    }
}