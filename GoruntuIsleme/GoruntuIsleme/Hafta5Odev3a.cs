using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta5Odev3a : Form
    {
        private Bitmap orijinalResim;
        private Bitmap cizimliResim;
        private List<PointF> koseler = new List<PointF>();

        public Hafta5Odev3a()
        {
            InitializeComponent();
            orijinalResim = HazirTabelaSahnesiUret();
            cizimliResim = new Bitmap(orijinalResim);
            pbKaynak.Image = cizimliResim;
            pbSonuc.Image = new Bitmap(orijinalResim);
        }

        private void btnOncekiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev2());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Form1());
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev4());
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap ham = new Bitmap(ofd.FileName);
                    if (ham.Width > 550)
                    {
                        int yeniH = (int)(ham.Height * (550.0 / ham.Width));
                        orijinalResim = new Bitmap(ham, new Size(550, yeniH));
                        ham.Dispose();
                    }
                    else
                    {
                        orijinalResim = ham;
                    }
                    SecimiSifirla();
                }
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            SecimiSifirla();
        }

        private void SecimiSifirla()
        {
            koseler.Clear();
            cizimliResim = new Bitmap(orijinalResim);
            pbKaynak.Image = cizimliResim;
            pbSonuc.Image = new Bitmap(orijinalResim);
            lblSecimSayac.Text = "0 / 4 Köşe";
            lblDurum.Text = "Seçim sıfırlandı. Tabelanın 4 köşesine sırayla tıklayın.";
        }

        private void tbAyar_Scroll(object sender, EventArgs e)
        {
            int kBoyut = tbBulanik.Value * 2 + 1;
            lblDagilimDeger.Text = $"{tbDagilim.Value} px";
            lblBulanikDeger.Text = $"{kBoyut}x{kBoyut}";
            if (koseler.Count == 4)
                BuzluCamUygula();
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            if (koseler.Count < 4)
            {
                MessageBox.Show("Lütfen önce sol resimdeki tabelanın 4 köşesine tıklayın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            BuzluCamUygula();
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

        private void pbKaynak_MouseClick(object sender, MouseEventArgs e)
        {
            if (orijinalResim == null || koseler.Count >= 4) return;
            PointF pt = PikseleCevir(pbKaynak, e.Location);
            if (pt.X < 0) return;

            koseler.Add(pt);
            lblSecimSayac.Text = $"{koseler.Count} / 4 Köşe";

            using (Graphics g = Graphics.FromImage(cizimliResim))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                int r = Math.Max(4, orijinalResim.Width / 90);
                g.FillEllipse(Brushes.Crimson, pt.X - r, pt.Y - r, r * 2, r * 2);
                g.DrawEllipse(new Pen(Color.White, 2), pt.X - r, pt.Y - r, r * 2, r * 2);
                g.DrawString(koseler.Count.ToString(), new Font("Segoe UI", 11, FontStyle.Bold), Brushes.Crimson, pt.X + r + 2, pt.Y - r);

                if (koseler.Count > 1)
                {
                    g.DrawLine(new Pen(Color.DeepSkyBlue, 2), koseler[koseler.Count - 2], pt);
                }
                if (koseler.Count == 4)
                {
                    g.DrawLine(new Pen(Color.DeepSkyBlue, 2), pt, koseler[0]);
                }
            }
            pbKaynak.Refresh();

            if (koseler.Count < 4)
            {
                lblDurum.Text = $"Köşe {koseler.Count}/4 seçildi. Tabelanın sıradaki köşesine tıklayın.";
            }
            else
            {
                BuzluCamUygula();
            }
        }

        private void BuzluCamUygula()
        {
            int w = orijinalResim.Width, h = orijinalResim.Height;
            int dagilim = tbDagilim.Value;
            int yariCap = tbBulanik.Value;

            Bitmap kirilmis = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData srcData = orijinalResim.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData kirData = kirilmis.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            byte[] buf = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);
            Array.Copy(src, buf, src.Length);
            Array.Copy(src, dst, src.Length);

            Random rnd = new Random(100);

            // 1. Aşama: Çokgen içindeki piksellere rastgele cam kırılması (jitter) uygula
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (NoktaCokgenIcindeMi(x, y, koseler))
                    {
                        int rx = Math.Max(0, Math.Min(w - 1, x + rnd.Next(-dagilim, dagilim + 1)));
                        int ry = Math.Max(0, Math.Min(h - 1, y + rnd.Next(-dagilim, dagilim + 1)));
                        int sIdx = ry * stride + rx * 3;
                        int bIdx = y * stride + x * 3;
                        buf[bIdx] = src[sIdx];
                        buf[bIdx + 1] = src[sIdx + 1];
                        buf[bIdx + 2] = src[sIdx + 2];
                    }
                }
            }

            // 2. Aşama: Çokgen içindeki bölgeye Mean yumuşatma + hafif buzlu beyazlık ekle
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (NoktaCokgenIcindeMi(x, y, koseler))
                    {
                        int sumB = 0, sumG = 0, sumR = 0, count = 0;
                        for (int ky = -yariCap; ky <= yariCap; ky++)
                        {
                            int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                            for (int kx = -yariCap; kx <= yariCap; kx++)
                            {
                                int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                                int idx = ny * stride + nx * 3;
                                sumB += buf[idx];
                                sumG += buf[idx + 1];
                                sumR += buf[idx + 2];
                                count++;
                            }
                        }
                        int dIdx = y * stride + x * 3;
                        // Buzlu cam parlaklığı için %12 beyaz ton harmanlama
                        dst[dIdx] = (byte)Math.Min(255, (sumB / count) * 0.88 + 255 * 0.12);
                        dst[dIdx + 1] = (byte)Math.Min(255, (sumG / count) * 0.88 + 255 * 0.12);
                        dst[dIdx + 2] = (byte)Math.Min(255, (sumR / count) * 0.88 + 255 * 0.12);
                    }
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            orijinalResim.UnlockBits(srcData);
            kirilmis.UnlockBits(kirData);
            sonuc.UnlockBits(dstData);
            kirilmis.Dispose();

            pbSonuc.Image = sonuc;
            lblDurum.Text = $"Tamamlandı: Seçilen tabela bölgesine buzlu cam efekti uygulandı (Dağılım: {dagilim} px, Şablon: {yariCap * 2 + 1}x{yariCap * 2 + 1}).";
        }

        private bool NoktaCokgenIcindeMi(float px, float py, List<PointF> poligon)
        {
            bool icinde = false;
            for (int i = 0, j = poligon.Count - 1; i < poligon.Count; j = i++)
            {
                if (((poligon[i].Y > py) != (poligon[j].Y > py)) &&
                    (px < (poligon[j].X - poligon[i].X) * (py - poligon[i].Y) / (poligon[j].Y - poligon[i].Y + 1e-6f) + poligon[i].X))
                {
                    icinde = !icinde;
                }
            }
            return icinde;
        }

        private Bitmap HazirTabelaSahnesiUret()
        {
            int w = 420, h = 480;
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // Gökyüzü ve Bina Cephesi
                g.Clear(Color.FromArgb(186, 230, 253));
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 116, 139)), 35, 50, 350, 390);
                for (int row = 0; row < 4; row++)
                {
                    for (int col = 0; col < 3; col++)
                    {
                        g.FillRectangle(new SolidBrush(Color.FromArgb(51, 65, 85)), 65 + col * 105, 80 + row * 85, 70, 50);
                    }
                }
                // Eğik Reklam Tabelası
                Point[] tabela = {
                    new Point(75, 175),
                    new Point(345, 145),
                    new Point(345, 295),
                    new Point(75, 275)
                };
                g.FillPolygon(new SolidBrush(Color.FromArgb(220, 38, 38)), tabela);
                g.DrawPolygon(new Pen(Color.White, 4), tabela);
                g.DrawString("REKLAM", new Font("Segoe UI", 28, FontStyle.Bold), Brushes.White, 120, 185);
                g.DrawString("TABELASI", new Font("Segoe UI", 22, FontStyle.Bold), Brushes.Gold, 130, 230);
                // Zemin
                g.FillRectangle(new SolidBrush(Color.FromArgb(71, 85, 105)), 0, 440, w, 40);
            }
            return bmp;
        }
    }
}