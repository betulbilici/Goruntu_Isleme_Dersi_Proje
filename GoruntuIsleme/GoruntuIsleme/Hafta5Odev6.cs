using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta5Odev6 : Form
    {
        private Bitmap orijinalResim;
        private Bitmap tuvalResim;
        private Bitmap onHesapliBulanik;
        private bool ciziyorMu = false;
        private Point sonMouseEkran = new Point(-100, -100);
        private bool hazir = false;

        public Hafta5Odev6()
        {
            InitializeComponent();
            FormGezintiYardimcisi.FormuHazirla(this);
            cmbSekil.SelectedIndex = 0;     // Daire
            cmbKenar.SelectedIndex = 1;     // %50 Feathering
            cmbYogunluk.SelectedIndex = 1;  // 5x5
            cmbAlgoritma.SelectedIndex = 0; // Mean

            orijinalResim = HazirPortreSahnesiUret();
            TuvaliSifirla();
            hazir = true;
            AyarGuncelle();
        }

        private void btnOncekiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev5());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.AnaFormaDon(this);
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev7());
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap ham = new Bitmap(ofd.FileName);
                    int yeniW = ham.Width > 450 ? 450 : ham.Width;
                    int yeniH = ham.Width > 450 ? (int)(ham.Height * (450.0 / ham.Width)) : ham.Height;
                    orijinalResim = new Bitmap(yeniW, yeniH, PixelFormat.Format24bppRgb);
                    using (Graphics g = Graphics.FromImage(orijinalResim))
                    {
                        g.DrawImage(ham, 0, 0, yeniW, yeniH);
                    }
                    ham.Dispose();
                    TuvaliSifirla();
                    OnHesapliBulanikUret();
                }
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            TuvaliSifirla();
            lblDurum.Text = "Tuval temizlendi. Mouse sol tuşuna basılı tutarak yeniden bulanıklaştırabilirsiniz.";
        }

        private void TuvaliSifirla()
        {
            tuvalResim = new Bitmap(orijinalResim.Width, orijinalResim.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(tuvalResim))
            {
                g.DrawImage(orijinalResim, 0, 0, orijinalResim.Width, orijinalResim.Height);
            }
            pbOrijinal.Image = orijinalResim;
            pbTuval.Image = tuvalResim;
            lblResimBoyutRozet.Text = $"{orijinalResim.Width}×{orijinalResim.Height}";
        }

        private void AyarDegisti(object sender, EventArgs e)
        {
            if (!hazir) return;
            AyarGuncelle();
        }

        private void AyarGuncelle()
        {
            int cap = tbFircaCap.Value;
            lblBoyutDeger.Text = $"{cap} px";
            string sekilAd = cmbSekil.SelectedIndex == 0 ? "Daire" : "Kare";
            string kenarAd = cmbKenar.SelectedIndex == 0 ? "%100" : (cmbKenar.SelectedIndex == 1 ? "%50" : "%0");
            string kAd = cmbYogunluk.SelectedIndex == 0 ? "3x3" : (cmbYogunluk.SelectedIndex == 1 ? "5x5" : "7x7");
            string algoAd = cmbAlgoritma.SelectedIndex == 0 ? "Mean" : (cmbAlgoritma.SelectedIndex == 1 ? "Median" : "Gauss");

            lblFircaRozet.Text = $"{sekilAd} • {cap}px • {kenarAd}";
            lblAktifModRozet.Text = $"{algoAd} • {kAd}";
            OnHesapliBulanikUret();
            pbTuval.Invalidate();
        }

        private void OnHesapliBulanikUret()
        {
            Bitmap kaynak = tuvalResim ?? orijinalResim;
            if (kaynak == null) return;

            int k = cmbYogunluk.SelectedIndex == 0 ? 3 : (cmbYogunluk.SelectedIndex == 1 ? 5 : 7);
            int algo = cmbAlgoritma.SelectedIndex;

            if (onHesapliBulanik != null) onHesapliBulanik.Dispose();

            if (algo == 0)
                onHesapliBulanik = MeanUygula(kaynak, k);
            else if (algo == 1)
                onHesapliBulanik = MedianUygula(kaynak, k);
            else
                onHesapliBulanik = GaussUygula(kaynak, k);
        }
        private PointF PikseleCevir(PictureBox pb, Point mouseKonum)
        {
            if (pb.Image == null) return new PointF(-1, -1);
            float rw = pb.Image.Width, rh = pb.Image.Height;
            float cw = pb.ClientSize.Width, ch = pb.ClientSize.Height;
            float oran = Math.Min(cw / rw, ch / rh);
            float offX = (cw - rw * oran) / 2f;
            float offY = (ch - rh * oran) / 2f;

            float px = (mouseKonum.X - offX) / oran;
            float py = (mouseKonum.Y - offY) / oran;
            if (px < 0 || px >= rw || py < 0 || py >= rh) return new PointF(-1, -1);
            return new PointF(px, py);
        }

        private void pbTuval_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ciziyorMu = true;
                sonMouseEkran = e.Location;
                OnHesapliBulanikUret();
                FircaUygula(e.Location);
            }
        }

        private void pbTuval_MouseMove(object sender, MouseEventArgs e)
        {
            sonMouseEkran = e.Location;
            if (ciziyorMu)
            {
                FircaUygula(e.Location);
            }
            else
            {
                pbTuval.Invalidate();
            }
        }

        private void pbTuval_MouseUp(object sender, MouseEventArgs e)
        {
            ciziyorMu = false;
            pbTuval.Invalidate();
        }

        private void pbTuval_MouseLeave(object sender, EventArgs e)
        {
            ciziyorMu = false;
            sonMouseEkran = new Point(-100, -100);
            pbTuval.Invalidate();
        }

        private void pbTuval_Paint(object sender, PaintEventArgs e)
        {
            if (sonMouseEkran.X < 0 || pbTuval.Image == null) return;
            float rw = pbTuval.Image.Width, rh = pbTuval.Image.Height;
            float cw = pbTuval.ClientSize.Width, ch = pbTuval.ClientSize.Height;
            float oran = Math.Min(cw / rw, ch / rh);
            float ekranCap = tbFircaCap.Value * oran;
            float r = ekranCap / 2f;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (Pen kalem = new Pen(Color.FromArgb(2, 132, 199), 2f))
            {
                kalem.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                if (cmbSekil.SelectedIndex == 0)
                    e.Graphics.DrawEllipse(kalem, sonMouseEkran.X - r, sonMouseEkran.Y - r, ekranCap, ekranCap);
                else
                    e.Graphics.DrawRectangle(kalem, sonMouseEkran.X - r, sonMouseEkran.Y - r, ekranCap, ekranCap);
            }
        }

        private void FircaUygula(Point mouseKonum)
        {
            if (tuvalResim == null || onHesapliBulanik == null) return;
            PointF merkez = PikseleCevir(pbTuval, mouseKonum);
            if (merkez.X < 0) return;

            int w = tuvalResim.Width, h = tuvalResim.Height;
            float yariCap = tbFircaCap.Value / 2f;
            bool daireMi = cmbSekil.SelectedIndex == 0;
            int kenarModu = cmbKenar.SelectedIndex; // 0: %100, 1: %50, 2: %0 (sert)

            int minX = Math.Max(0, (int)(merkez.X - yariCap));
            int maxX = Math.Min(w - 1, (int)(merkez.X + yariCap));
            int minY = Math.Max(0, (int)(merkez.Y - yariCap));
            int maxY = Math.Min(h - 1, (int)(merkez.Y + yariCap));

            BitmapData dstData = tuvalResim.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            BitmapData blurData = onHesapliBulanik.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            int stride = dstData.Stride;
            byte[] dst = new byte[stride * h];
            byte[] blur = new byte[stride * h];
            Marshal.Copy(dstData.Scan0, dst, 0, dst.Length);
            Marshal.Copy(blurData.Scan0, blur, 0, blur.Length);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = Math.Abs(x - merkez.X);
                    float dy = Math.Abs(y - merkez.Y);
                    float normMesafe = daireMi
                        ? (float)Math.Sqrt(dx * dx + dy * dy) / yariCap
                        : Math.Max(dx, dy) / yariCap;

                    if (normMesafe <= 1.0f)
                    {
                        float alpha;
                        if (kenarModu == 0)
                        {
                            // Edge %100 (tam yumuşak): merkezden kenara doğrusal azalır
                            alpha = 1.0f - normMesafe;
                        }
                        else if (kenarModu == 1)
                        {
                            // Edge %50 (yarıdan itibaren yumuşak)
                            alpha = (normMesafe <= 0.5f) ? 1.0f : (1.0f - ((normMesafe - 0.5f) / 0.5f));
                        }
                        else
                        {
                            // Edge %0 (sert kenar): tüm fırça alanında tam etki
                            alpha = 1.0f;
                        }

                        float karisim = alpha * 0.45f;
                        int idx = y * stride + x * 3;
                        dst[idx] = (byte)(dst[idx] * (1f - karisim) + blur[idx] * karisim);
                        dst[idx + 1] = (byte)(dst[idx + 1] * (1f - karisim) + blur[idx + 1] * karisim);
                        dst[idx + 2] = (byte)(dst[idx + 2] * (1f - karisim) + blur[idx + 2] * karisim);
                    }
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            tuvalResim.UnlockBits(dstData);
            onHesapliBulanik.UnlockBits(blurData);

            pbTuval.Refresh();
            lblDurum.Text = $"Fırça uygulanıyor: Konum ({(int)merkez.X}, {(int)merkez.Y}) • {lblAktifModRozet.Text} • {lblFircaRozet.Text}";
        }

        private Bitmap MeanUygula(Bitmap kaynak, int k)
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
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = ny * stride + nx * 3;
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

        private Bitmap MedianUygula(Bitmap kaynak, int k)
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
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = ny * stride + nx * 3;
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

        private Bitmap GaussUygula(Bitmap kaynak, int k)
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
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                            int idx = ny * stride + nx * 3;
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

        private Bitmap HazirPortreSahnesiUret()
        {
            int w = 400, h = 460;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(224, 242, 254));
                g.FillRectangle(new SolidBrush(Color.FromArgb(148, 163, 184)), 25, 280, 350, 150);
                // Portre figürü
                g.FillEllipse(new SolidBrush(Color.FromArgb(30, 58, 138)), 105, 240, 190, 210);
                g.FillEllipse(new SolidBrush(Color.FromArgb(245, 203, 167)), 140, 95, 120, 150);
                g.FillEllipse(Brushes.Black, 172, 150, 14, 10);
                g.FillEllipse(Brushes.Black, 214, 150, 14, 10);
                g.DrawArc(new Pen(Color.Crimson, 3), 178, 185, 44, 24, 15, 150);
                // Arka plan detay yazıları (fırça ile sansürleme testi için)
                g.FillRectangle(Brushes.White, 40, 35, 145, 45);
                g.DrawRectangle(Pens.Black, 40, 35, 145, 45);
                g.DrawString("PLAKA 17 AB 99", new Font("Segoe UI", 11, FontStyle.Bold), Brushes.Black, 48, 48);
            }
            return bmp;
        }
    }
}