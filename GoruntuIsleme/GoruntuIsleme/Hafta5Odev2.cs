using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta5Odev2 : Form
    {
        private Bitmap aktifResim;
        private bool hazir = false;

        public Hafta5Odev2()
        {
            InitializeComponent();
            aktifResim = VarsayilanGoruntuUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            hazir = true;
            Karsilastir();
        }

        private void btnOncekiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev1());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Form1());
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev3a());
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
                    Karsilastir();
                }
            }
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            Karsilastir();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            aktifResim = VarsayilanGoruntuUret();
            pbOrijinal.Image = aktifResim;
            lblBoyutRozet.Text = $"{aktifResim.Width}×{aktifResim.Height}";
            Karsilastir();
        }

        private void rbAlgo_CheckedChanged(object sender, EventArgs e)
        {
            if (hazir) Karsilastir();
        }

        private void Karsilastir()
        {
            if (aktifResim == null) return;

            Stopwatch sw = Stopwatch.StartNew();
            Bitmap ekstraImg;
            string ekstraAd;

            if (rbConservative.Checked)
            {
                ekstraImg = ConservativeSmoothingUygula(aktifResim);
                ekstraAd = "Conservative Smoothing";
            }
            else
            {
                ekstraImg = CrimminsSpeckleUygula(aktifResim);
                ekstraAd = "Crimmins Speckle";
            }
            sw.Stop();
            long ekstraMs = sw.ElapsedMilliseconds;

            sw.Restart();
            Bitmap klasikImg;
            string klasikAd;

            if (rbMean.Checked)
            {
                klasikImg = Mean3x3Uygula(aktifResim);
                klasikAd = "Mean (3x3)";
            }
            else if (rbMedian.Checked)
            {
                klasikImg = Median3x3Uygula(aktifResim);
                klasikAd = "Median (3x3)";
            }
            else
            {
                klasikImg = Gauss3x3Uygula(aktifResim);
                klasikAd = "Gauss (3x3)";
            }
            sw.Stop();
            long klasikMs = sw.ElapsedMilliseconds;

            pbEkstra.Image = ekstraImg;
            pbKlasik.Image = klasikImg;

            lblEkstraBaslik.Text = $"2. {ekstraAd}";
            lblEkstraRozet.Text = $"{ekstraMs} ms";
            lblKlasikBaslik.Text = $"3. {klasikAd}";
            lblKlasikRozet.Text = $"{klasikMs} ms";

            lblAnalizMetin.Text =
                $"ALGORİTMA KIYASI:\r\n" +
                $"• Ekstra : {ekstraAd} ({ekstraMs} ms)\r\n" +
                $"• Klasik : {klasikAd} ({klasikMs} ms)\r\n\r\n" +
                $"NASIL ÇALIŞIR?\r\n" +
                $"• Conservative Smoothing: Merkez piksel yalnızca 8 komşusunun min-max aralığı dışındaysa sınıra çekilir; ince çizgileri ve kenarları hiç bulanıklaştırmaz.\r\n" +
                $"• Crimmins Speckle: Komşularıyla parlaklık farkı olan benek (speckle) piksellerini kademeli olarak dengeler.\r\n" +
                $"• Klasik Mean/Gauss ise tüm resmi bulanıklaştırarak kenar keskinliğini azaltır.";

            lblDurum.Text = $"Karşılaştırıldı: {ekstraAd} ({ekstraMs} ms) vs {klasikAd} ({klasikMs} ms).";
        }

        private Bitmap VarsayilanGoruntuUret()
        {
            int w = 360, h = 280;
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(241, 245, 249));
                g.FillRectangle(new SolidBrush(Color.FromArgb(30, 58, 138)), 30, 35, 130, 95);
                g.FillEllipse(new SolidBrush(Color.FromArgb(234, 88, 12)), 195, 40, 125, 125);
                for (int i = 0; i < 12; i++)
                    g.DrawLine(new Pen(Color.FromArgb(15, 23, 42), 2), 30, 160 + i * 8, 330, 160 + i * 8);

                Random rnd = new Random(15);
                for (int i = 0; i < 2200; i++)
                    bmp.SetPixel(rnd.Next(w), rnd.Next(h), rnd.Next(2) == 0 ? Color.White : Color.Black);
            }
            return bmp;
        }

        private Bitmap ConservativeSmoothingUygula(Bitmap kaynak)
        {
            int w = kaynak.Width, h = kaynak.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);
            Array.Copy(src, dst, src.Length);

            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        byte minVal = 255, maxVal = 0;
                        for (int ky = -1; ky <= 1; ky++)
                        {
                            for (int kx = -1; kx <= 1; kx++)
                            {
                                if (kx == 0 && ky == 0) continue;
                                byte val = src[(y + ky) * stride + (x + kx) * 3 + c];
                                if (val < minVal) minVal = val;
                                if (val > maxVal) maxVal = val;
                            }
                        }
                        int idx = y * stride + x * 3 + c;
                        byte merkez = src[idx];
                        if (merkez > maxVal) dst[idx] = maxVal;
                        else if (merkez < minVal) dst[idx] = minVal;
                        else dst[idx] = merkez;
                    }
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private Bitmap CrimminsSpeckleUygula(Bitmap kaynak)
        {
            int w = kaynak.Width, h = kaynak.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] buf = new byte[stride * h];
            byte[] tmp = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, buf, 0, buf.Length);
            Array.Copy(buf, tmp, buf.Length);

            int[,] yonler = { { -1, 0 }, { 0, -1 }, { -1, -1 }, { -1, 1 } };

            for (int iter = 0; iter < 2; iter++)
            {
                for (int d = 0; d < 4; d++)
                {
                    int dy = yonler[d, 0], dx = yonler[d, 1];
                    for (int y = 1; y < h - 1; y++)
                    {
                        for (int x = 1; x < w - 1; x++)
                        {
                            for (int c = 0; c < 3; c++)
                            {
                                int idx = y * stride + x * 3 + c;
                                int p1 = (y - dy) * stride + (x - dx) * 3 + c;
                                int p2 = (y + dy) * stride + (x + dx) * 3 + c;
                                int val = buf[idx];

                                // Koyu benekleri (pepper) yükselt
                                if (buf[p1] >= val + 2) val++;
                                if (buf[p2] >= val + 2) val++;
                                // Açık benekleri (salt) düşür
                                if (buf[p1] <= val - 2) val--;
                                if (buf[p2] <= val - 2) val--;

                                tmp[idx] = (byte)Math.Max(0, Math.Min(255, val));
                            }
                        }
                    }
                    Array.Copy(tmp, buf, buf.Length);
                }
            }

            Marshal.Copy(buf, 0, dstData.Scan0, buf.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private Bitmap Mean3x3Uygula(Bitmap kaynak)
        {
            int w = kaynak.Width, h = kaynak.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int b = 0, g = 0, r = 0;
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = ny * stride + nx * 3;
                            b += src[idx]; g += src[idx + 1]; r += src[idx + 2];
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)(b / 9); dst[dIdx + 1] = (byte)(g / 9); dst[dIdx + 2] = (byte)(r / 9);
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private Bitmap Median3x3Uygula(Bitmap kaynak)
        {
            int w = kaynak.Width, h = kaynak.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);
            byte[] lb = new byte[9], lg = new byte[9], lr = new byte[9];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int n = 0;
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = ny * stride + nx * 3;
                            lb[n] = src[idx]; lg[n] = src[idx + 1]; lr[n] = src[idx + 2];
                            n++;
                        }
                    }
                    Array.Sort(lb); Array.Sort(lg); Array.Sort(lr);
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = lb[4]; dst[dIdx + 1] = lg[4]; dst[dIdx + 2] = lr[4];
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private Bitmap Gauss3x3Uygula(Bitmap kaynak)
        {
            int w = kaynak.Width, h = kaynak.Height;
            int[,] k = { { 1, 2, 1 }, { 2, 4, 2 }, { 1, 2, 1 } };
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int b = 0, g = 0, r = 0;
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = ny * stride + nx * 3;
                            int wgt = k[ky + 1, kx + 1];
                            b += src[idx] * wgt; g += src[idx + 1] * wgt; r += src[idx + 2] * wgt;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)(b / 16); dst[dIdx + 1] = (byte)(g / 16); dst[dIdx + 2] = (byte)(r / 16);
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }
    }
}