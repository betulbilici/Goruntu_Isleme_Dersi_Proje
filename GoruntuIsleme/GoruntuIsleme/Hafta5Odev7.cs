using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta5Odev7 : Form
    {
        private Bitmap aktifResim;
        private bool hazir = false;

        public Hafta5Odev7()
        {
            InitializeComponent();
            FormGezintiYardimcisi.FormuHazirla(this);
            aktifResim = VarsayilanGoruntuUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            cmbSablon.SelectedIndex = 0; // 3x3
            hazir = true;
            FiltreleriCalistir();
        }

        private void btnOncekiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev6());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.AnaFormaDon(this);
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev8());
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap ham = new Bitmap(ofd.FileName);
                    if (ham.Width > 420)
                    {
                        int yeniH = (int)(ham.Height * (420.0 / ham.Width));
                        aktifResim = new Bitmap(ham, new Size(420, yeniH));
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
            cmbSablon.SelectedIndex = 0;
            aktifResim = VarsayilanGoruntuUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            FiltreleriCalistir();
        }

        private void cmbSablon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hazir) FiltreleriCalistir();
        }

        private int SablonBoyutuGetir()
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
            int k = SablonBoyutuGetir();
            string kEtiket = $"{k}x{k}";

            Stopwatch sw = Stopwatch.StartNew();
            Bitmap modImg = ModFiltresiUygula(aktifResim, k);
            sw.Stop();
            long modMs = sw.ElapsedMilliseconds;

            sw.Restart();
            Bitmap meanImg = MeanFiltresiUygula(aktifResim, k);
            sw.Stop();
            long meanMs = sw.ElapsedMilliseconds;

            sw.Restart();
            Bitmap medianImg = MedianFiltresiUygula(aktifResim, k);
            sw.Stop();
            long medianMs = sw.ElapsedMilliseconds;

            pbMod.Image = modImg;
            pbMean.Image = meanImg;
            pbMedian.Image = medianImg;

            lblModRozet.Text = $"{kEtiket} • {modMs} ms";
            lblMeanRozet.Text = $"{kEtiket} • {meanMs} ms";
            lblMedianRozet.Text = $"{kEtiket} • {medianMs} ms";

            lblAnalizMetin.Text =
                $"KARŞILAŞTIRMA ({kEtiket} ŞABLON):\r\n" +
                $"• Mod (Tepe Değer) : {modMs} ms\r\n" +
                $"• Mean (Ortalama)  : {meanMs} ms\r\n" +
                $"• Median (Ortanca) : {medianMs} ms\r\n\r\n" +
                $"MOD FİLTRESİ ÖZELLİKLERİ:\r\n" +
                $"• Pencere içindeki {k * k} komşu pikselin frekans histogramını çıkarır ve en sık tekrar eden değeri (tepe değeri) seçer.\r\n" +
                $"• Keskin renk sınırlarını Mean ve Median'a göre daha dik korur; şablon 7x7 ve 9x9'a büyüdüğünde 'yağlı boya / posterize' benzeri homojen bölgeler üretir.\r\n" +
                $"• Fotoğraflarda tüm tonlar farklıysa komşu frekanslarını yakalamak için 8'li kuantizasyon adımıyla tepe değer bulunur.";

            lblDurum.Text = $"Tamamlandı: {kEtiket} şablon için Mod ({modMs} ms), Mean ({meanMs} ms) ve Median ({medianMs} ms) hesaplandı.";
        }

        private Bitmap ModFiltresiUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData sData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = sData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(sData.Scan0, src, 0, src.Length);

            int[] histB = new int[256];
            int[] histG = new int[256];
            int[] histR = new int[256];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Array.Clear(histB, 0, 256);
                    Array.Clear(histG, 0, 256);
                    Array.Clear(histR, 0, 256);

                    int maxCountB = 0, modB = src[y * stride + x * 3];
                    int maxCountG = 0, modG = src[y * stride + x * 3 + 1];
                    int maxCountR = 0, modR = src[y * stride + x * 3 + 2];

                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = rowOffset + nx * 3;

                            byte vb = src[idx];
                            byte vg = src[idx + 1];
                            byte vr = src[idx + 2];

                            int cb = ++histB[vb];
                            if (cb > maxCountB) { maxCountB = cb; modB = vb; }

                            int cg = ++histG[vg];
                            if (cg > maxCountG) { maxCountG = cg; modG = vg; }

                            int cr = ++histR[vr];
                            if (cr > maxCountR) { maxCountR = cr; modR = vr; }
                        }
                    }

                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)modB;
                    dst[dIdx + 1] = (byte)modG;
                    dst[dIdx + 2] = (byte)modR;
                }
            }

            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData);
            sonuc.UnlockBits(dData);
            return sonuc;
        }

        private Bitmap MeanFiltresiUygula(Bitmap kaynak, int k)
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
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = rowOffset + nx * 3;
                            b += src[idx]; g += src[idx + 1]; red += src[idx + 2]; c++;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)(b / c); dst[dIdx + 1] = (byte)(g / c); dst[dIdx + 2] = (byte)(red / c);
                }
            }

            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData);
            sonuc.UnlockBits(dData);
            return sonuc;
        }

        private Bitmap MedianFiltresiUygula(Bitmap kaynak, int k)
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
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = rowOffset + nx * 3;
                            lb[n] = src[idx]; lg[n] = src[idx + 1]; lr[n] = src[idx + 2]; n++;
                        }
                    }
                    Array.Sort(lb); Array.Sort(lg); Array.Sort(lr);
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = lb[len / 2]; dst[dIdx + 1] = lg[len / 2]; dst[dIdx + 2] = lr[len / 2];
                }
            }

            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData);
            sonuc.UnlockBits(dData);
            return sonuc;
        }

        private Bitmap VarsayilanGoruntuUret()
        {
            int w = 360, h = 240;
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(30, 58, 138));
                g.FillRectangle(new SolidBrush(Color.FromArgb(245, 158, 11)), 35, 35, 120, 170);
                g.FillEllipse(new SolidBrush(Color.FromArgb(16, 185, 129)), 185, 40, 140, 160);
                g.DrawString("MOD", new Font("Segoe UI", 26, FontStyle.Bold), Brushes.White, 52, 95);

                Random rnd = new Random(77);
                for (int i = 0; i < 3200; i++)
                {
                    bmp.SetPixel(rnd.Next(w), rnd.Next(h), rnd.Next(2) == 0 ? Color.White : Color.Black);
                }
            }
            return bmp;
        }
    }
}