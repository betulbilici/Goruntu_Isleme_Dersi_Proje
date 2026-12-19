using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta5Odev8 : Form
    {
        private Bitmap aktifResim;
        private bool hazir = false;

        public Hafta5Odev8()
        {
            InitializeComponent();
            FormGezintiYardimcisi.FormuHazirla(this);
            aktifResim = VarsayilanGoruntuUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            cmbPiramitBoyut.SelectedIndex = 0; // 7x7 (1, 3, 5, 7)
            cmbYapiTipi.SelectedIndex = 0;     // İç içe katmanlı piramit
            hazir = true;
            PiramitFiltresiUygula();
        }

        private void btnOncekiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev7());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.AnaFormaDon(this);
        }

        private void btnBasadon_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev1());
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
                    PiramitFiltresiUygula();
                }
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            cmbPiramitBoyut.SelectedIndex = 0;
            cmbYapiTipi.SelectedIndex = 0;
            aktifResim = VarsayilanGoruntuUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            PiramitFiltresiUygula();
        }

        private void AyarDegisti(object sender, EventArgs e)
        {
            if (hazir) PiramitFiltresiUygula();
        }

        private void PiramitFiltresiUygula()
        {
            if (aktifResim == null) return;

            int k = cmbPiramitBoyut.SelectedIndex == 0 ? 7 : (cmbPiramitBoyut.SelectedIndex == 1 ? 5 : 3);
            int r = k / 2;
            bool icIceKatmanMi = cmbYapiTipi.SelectedIndex == 0;

            int[,] kernel = new int[k, k];
            int toplamAgirlik = 0;

            // 1D temel vektör: 3x3 -> [1,3,1], 5x5 -> [1,3,5,3,1], 7x7 -> [1,3,5,7,5,3,1]
            int[] vektor1D = new int[k];
            for (int i = 0; i < k; i++)
            {
                int merkezeUzaklik = Math.Abs(i - r);
                int katmanNo = r - merkezeUzaklik; // Dıştan içe: 0, 1, 2, 3
                vektor1D[i] = 2 * katmanNo + 1;    // 1, 3, 5, 7
            }

            for (int y = 0; y < k; y++)
            {
                for (int x = 0; x < k; x++)
                {
                    int agirlik;
                    if (icIceKatmanMi)
                    {
                        // Dış çerçeve 1, bir iç halka 3, sonraki halka 5, tam merkez 7
                        int kabukUzaklik = Math.Max(Math.Abs(x - r), Math.Abs(y - r));
                        int katman = r - kabukUzaklik;
                        agirlik = 2 * katman + 1;
                    }
                    else
                    {
                        // 1D piramit vektörünün dış çarpımı (v * v^T)
                        agirlik = vektor1D[y] * vektor1D[x];
                    }
                    kernel[y, x] = agirlik;
                    toplamAgirlik += agirlik;
                }
            }

            // Matrisi sağ panelde göster
            StringBuilder sb = new StringBuilder();
            for (int y = 0; y < k; y++)
            {
                for (int x = 0; x < k; x++)
                {
                    sb.Append($"{kernel[y, x],3} ");
                }
                sb.AppendLine();
            }
            sb.AppendLine();
            sb.AppendLine($"• Şablon Boyutu  : {k}x{k}");
            sb.AppendLine($"• Toplam Ağırlık : {toplamAgirlik} (1 / {toplamAgirlik})");
            sb.AppendLine($"• Merkez Ağırlık : {kernel[r, r]} / {toplamAgirlik} (%{kernel[r, r] * 100.0 / toplamAgirlik:F1})");
            sb.AppendLine();
            sb.AppendLine("TEKNİK ÖZET:");
            sb.AppendLine("• Mean filtresinde tüm ağırlıklar 1 iken, Piramit şablonda kenardan merkeze doğrusal (1, 3, 5, 7) artış uygulanır.");
            sb.AppendLine("• Üstel Gauss eğrisine kıyasla tam sayı ağırlıklarıyla daha hızlı hesaplanır.");

            lblMatrisDegerler.Text = sb.ToString();
            lblPiramitRozet.Text = $"{k}x{k} Piramit";
            lblKatmanRozet.Text = k == 7 ? "Katman: 1-3-5-7" : (k == 5 ? "Katman: 1-3-5" : "Katman: 1-3");

            // Konvolüsyon uygula
            Stopwatch sw = Stopwatch.StartNew();
            int w = aktifResim.Width, h = aktifResim.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData sData = aktifResim.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = sData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(sData.Scan0, src, 0, src.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int b = 0, g = 0, red = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = rowOffset + nx * 3;
                            int wgt = kernel[ky + r, kx + r];
                            b += src[idx] * wgt;
                            g += src[idx + 1] * wgt;
                            red += src[idx + 2] * wgt;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)(b / toplamAgirlik);
                    dst[dIdx + 1] = (byte)(g / toplamAgirlik);
                    dst[dIdx + 2] = (byte)(red / toplamAgirlik);
                }
            }

            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            aktifResim.UnlockBits(sData);
            sonuc.UnlockBits(dData);
            sw.Stop();

            pbSonuc.Image = sonuc;
            lblDurum.Text = $"Tamamlandı: {k}x{k} Piramit şablon (Toplam ağırlık: {toplamAgirlik}) {sw.ElapsedMilliseconds} ms içinde uygulandı.";
        }

        private Bitmap VarsayilanGoruntuUret()
        {
            int w = 380, h = 420;
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(241, 245, 249));
                g.FillRectangle(new SolidBrush(Color.FromArgb(2, 132, 199)), 28, 28, 150, 150);
                g.FillEllipse(new SolidBrush(Color.FromArgb(234, 88, 12)), 202, 28, 150, 150);
                for (int i = 0; i < 10; i++)
                {
                    g.DrawLine(new Pen(Color.FromArgb(15, 23, 42), 3), 28, 205 + i * 18, 352, 205 + i * 18);
                }
                g.FillRectangle(Brushes.White, 85, 245, 210, 85);
                g.DrawRectangle(new Pen(Color.Crimson, 3), 85, 245, 210, 85);
                g.DrawString("1 • 3 • 5 • 7", new Font("Segoe UI", 22, FontStyle.Bold), Brushes.Crimson, 102, 268);
            }
            return bmp;
        }
    }
}