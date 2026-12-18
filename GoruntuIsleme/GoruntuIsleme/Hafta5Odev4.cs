using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta5Odev4 : Form
    {
        private Bitmap aktifResim;
        private bool hazir = false;

        public Hafta5Odev4()
        {
            InitializeComponent();
            aktifResim = TestGoruntusuUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            cmbSablon.SelectedIndex = 1; // Varsayılan 5x5
            hazir = true;
            DinamikGaussUygula();
        }

        private void btnOncekiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev3a());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Form1());
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev5());
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap ham = new Bitmap(ofd.FileName);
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
                    DinamikGaussUygula();
                }
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            tbSigma.Value = 15;
            cmbSablon.SelectedIndex = 1;
            aktifResim = TestGoruntusuUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            DinamikGaussUygula();
        }

        private void tbSigma_Scroll(object sender, EventArgs e)
        {
            if (hazir) DinamikGaussUygula();
        }

        private void cmbSablon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hazir) DinamikGaussUygula();
        }

        private void DinamikGaussUygula()
        {
            if (aktifResim == null) return;

            double sigma = tbSigma.Value / 10.0;
            int k = cmbSablon.SelectedIndex == 0 ? 3 : (cmbSablon.SelectedIndex == 1 ? 5 : 7);
            int r = k / 2;

            lblSigmaDeger.Text = $"{sigma:F2}";
            lblGaussRozet.Text = $"σ = {sigma:F2}";

            // 1. Dinamik Gauss Çekirdeğini Hesapla
            double[,] kernel = new double[k, k];
            double toplam = 0;
            double ikiSigmaKare = 2.0 * sigma * sigma;

            for (int y = -r; y <= r; y++)
            {
                for (int x = -r; x <= r; x++)
                {
                    double val = Math.Exp(-(x * x + y * y) / ikiSigmaKare);
                    kernel[y + r, x + r] = val;
                    toplam += val;
                }
            }

            // Normalize edilmiş çekirdek matrisini sağ panele yazdır
            StringBuilder sb = new StringBuilder();
            for (int y = 0; y < k; y++)
            {
                for (int x = 0; x < k; x++)
                {
                    kernel[y, x] /= toplam;
                    sb.Append($"{kernel[y, x]:F3} ");
                }
                sb.AppendLine();
            }
            sb.AppendLine();
            sb.AppendLine($"• Merkez Ağırlığı : %{kernel[r, r] * 100:F1}");
            sb.AppendLine($"• Çekirdek Toplamı: 1.000");
            sb.AppendLine();
            sb.AppendLine("YORUM:");
            sb.AppendLine(sigma < 1.0
                ? "• Küçük σ: Ağırlık merkezde toplanır (Birim matrise yaklaşır), görüntü çok az bulanıklaşır."
                : "• Büyük σ: Ağırlıklar komşulara eşit yayılır (Mean filtresine yaklaşır), bulanıklık artar.");

            lblMatrisDegerler.Text = sb.ToString();

            // 2. Dinamik Çekirdeği Görüntüye Uygula
            int w = aktifResim.Width, h = aktifResim.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = aktifResim.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);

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
                            sumB += src[idx] * wgt;
                            sumG += src[idx + 1] * wgt;
                            sumR += src[idx + 2] * wgt;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)Math.Min(255, Math.Max(0, sumB));
                    dst[dIdx + 1] = (byte)Math.Min(255, Math.Max(0, sumG));
                    dst[dIdx + 2] = (byte)Math.Min(255, Math.Max(0, sumR));
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            aktifResim.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);

            pbSonuc.Image = sonuc;
            lblDurum.Text = $"Dinamik {k}x{k} Gauss çekirdeği σ = {sigma:F2} için üretildi (Merkez ağırlığı: %{kernel[r, r] * 100:F1}).";
        }

        private Bitmap TestGoruntusuUret()
        {
            int w = 380, h = 420;
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(241, 245, 249));
                // Keskin geometrik kenarlar ve ince yazılar (σ değişimini net görmek için)
                g.FillRectangle(new SolidBrush(Color.FromArgb(15, 23, 42)), 30, 30, 145, 145);
                g.FillEllipse(new SolidBrush(Color.FromArgb(2, 132, 199)), 205, 30, 145, 145);
                for (int r = 0; r < 5; r++)
                {
                    for (int c = 0; c < 5; c++)
                    {
                        if ((r + c) % 2 == 0)
                            g.FillRectangle(Brushes.Crimson, 30 + c * 32, 205 + r * 32, 32, 32);
                    }
                }
                g.DrawString("GAUSS", new Font("Segoe UI", 24, FontStyle.Bold), Brushes.Black, 210, 225);
                g.DrawString("σ TEST", new Font("Segoe UI", 22, FontStyle.Bold), Brushes.DarkGreen, 210, 275);
                g.DrawEllipse(new Pen(Color.Black, 3), 205, 205, 145, 155);
            }
            return bmp;
        }
    }
}