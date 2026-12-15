using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta5Odev5 : Form
    {
        private Bitmap orijinalResim;
        private Bitmap cizimliResim;
        private List<PointF> cokgenNoktalar = new List<PointF>();
        private bool cokgenKapali = false;

        public Hafta5Odev5()
        {
            InitializeComponent();
            orijinalResim = BinaManzaraUret();
            SecimiSifirla();
        }

        private void btnOncekiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev4());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Form1());
        }

        private void btnSonrakiOdev_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev6());
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap ham = new Bitmap(ofd.FileName);
                    if (ham.Width > 500)
                    {
                        int yeniH = (int)(ham.Height * (500.0 / ham.Width));
                        orijinalResim = new Bitmap(ham, new Size(500, yeniH));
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
            cokgenNoktalar.Clear();
            cokgenKapali = false;
            cizimliResim = new Bitmap(orijinalResim);
            pbKaynak.Image = cizimliResim;
            pbSonuc.Image = new Bitmap(orijinalResim);
            lblKoseSayac.Text = "0 Köşe";
            lblDurum.Text = "Sol tıkla bina/nesne köşelerini işaretleyin, sağ tıkla veya butonla çokgeni kapatın.";
        }

        private void tbSablon_Scroll(object sender, EventArgs e)
        {
            int k = tbSablon.Value * 2 + 1;
            lblSablonDeger.Text = $"{k}x{k}";
            lblAlanRozet.Text = $"Mean {k}x{k}";
            if (cokgenKapali && cokgenNoktalar.Count >= 3)
            {
                DisAlaniBulaniklastir();
            }
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            CokgeniKapatVeUygula();
        }

        private void CokgeniKapatVeUygula()
        {
            if (cokgenNoktalar.Count < 3)
            {
                MessageBox.Show("Çokgen oluşturmak için en az 3 köşe seçmelisiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!cokgenKapali)
            {
                cokgenKapali = true;
                CokgeniCiz();
            }
            DisAlaniBulaniklastir();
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
            if (orijinalResim == null) return;

            if (e.Button == MouseButtons.Right)
            {
                CokgeniKapatVeUygula();
                return;
            }

            if (cokgenKapali) return;

            PointF pt = PikseleCevir(pbKaynak, e.Location);
            if (pt.X < 0) return;

            cokgenNoktalar.Add(pt);
            lblKoseSayac.Text = $"{cokgenNoktalar.Count} Köşe";
            CokgeniCiz();
            lblDurum.Text = $"{cokgenNoktalar.Count} köşe eklendi. Yeni köşe için sol tık, bitirmek için sağ tık yapın.";
        }

        private void CokgeniCiz()
        {
            cizimliResim = new Bitmap(orijinalResim);
            using (Graphics g = Graphics.FromImage(cizimliResim))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                if (cokgenKapali && cokgenNoktalar.Count >= 3)
                {
                    g.FillPolygon(new SolidBrush(Color.FromArgb(45, 16, 185, 129)), cokgenNoktalar.ToArray());
                    g.DrawPolygon(new Pen(Color.LimeGreen, 2.5f), cokgenNoktalar.ToArray());
                }
                else if (cokgenNoktalar.Count > 1)
                {
                    g.DrawLines(new Pen(Color.DeepSkyBlue, 2.5f), cokgenNoktalar.ToArray());
                }

                for (int i = 0; i < cokgenNoktalar.Count; i++)
                {
                    PointF p = cokgenNoktalar[i];
                    g.FillEllipse(Brushes.Crimson, p.X - 4, p.Y - 4, 8, 8);
                    g.DrawEllipse(Pens.White, p.X - 4, p.Y - 4, 8, 8);
                }
            }
            pbKaynak.Image = cizimliResim;
        }

        private void DisAlaniBulaniklastir()
        {
            int w = orijinalResim.Width, h = orijinalResim.Height;
            int r = tbSablon.Value;
            int k = r * 2 + 1;

            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = orijinalResim.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);
            Array.Copy(src, dst, src.Length);

            int disPikselSayisi = 0;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Çokgen dışındaki piksellere Mean filtresi uygula, içindekilere dokunma
                    if (!NoktaCokgenIcindeMi(x, y, cokgenNoktalar))
                    {
                        disPikselSayisi++;
                        int sumB = 0, sumG = 0, sumR = 0, count = 0;
                        for (int ky = -r; ky <= r; ky++)
                        {
                            int ny = Math.Max(0, Math.Min(h - 1, y + ky));
                            int rowOffset = ny * stride;
                            for (int kx = -r; kx <= r; kx++)
                            {
                                int nx = Math.Max(0, Math.Min(w - 1, x + kx));
                                int idx = rowOffset + nx * 3;
                                sumB += src[idx];
                                sumG += src[idx + 1];
                                sumR += src[idx + 2];
                                count++;
                            }
                        }
                        int dIdx = y * stride + x * 3;
                        dst[dIdx] = (byte)(sumB / count);
                        dst[dIdx + 1] = (byte)(sumG / count);
                        dst[dIdx + 2] = (byte)(sumR / count);
                    }
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            orijinalResim.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);

            pbSonuc.Image = sonuc;
            lblDurum.Text = $"Tamamlandı: {cokgenNoktalar.Count} köşeli alan net korundu, dışındaki {disPikselSayisi:N0} piksel {k}x{k} Mean ile bulanıklaştırıldı.";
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

        private Bitmap BinaManzaraUret()
        {
            int w = 420, h = 480;
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // Arka plan: Gökyüzü, bulutlar, güneş ve ağaçlar
                g.Clear(Color.FromArgb(125, 211, 252));
                g.FillEllipse(Brushes.Gold, 310, 35, 55, 55);
                g.FillEllipse(Brushes.White, 40, 45, 95, 40);
                g.FillEllipse(Brushes.White, 75, 35, 85, 45);
                g.FillRectangle(new SolidBrush(Color.FromArgb(34, 197, 94)), 0, 390, w, 90);

                // Sol ve sağ arka plan ağaçları
                g.FillRectangle(Brushes.SaddleBrown, 42, 310, 14, 85);
                g.FillEllipse(Brushes.ForestGreen, 15, 255, 68, 68);
                g.FillRectangle(Brushes.SaddleBrown, 355, 305, 14, 90);
                g.FillEllipse(Brushes.DarkGreen, 328, 245, 70, 70);

                // Merkezdeki Odak Bina (Çokgen ile seçilecek hedef)
                Point[] cati = { new Point(110, 175), new Point(210, 95), new Point(310, 175) };
                g.FillPolygon(new SolidBrush(Color.FromArgb(185, 28, 28)), cati);
                g.FillRectangle(new SolidBrush(Color.FromArgb(248, 250, 252)), 125, 175, 170, 220);
                g.DrawRectangle(new Pen(Color.FromArgb(51, 65, 85), 2), 125, 175, 170, 220);

                for (int r = 0; r < 2; r++)
                {
                    for (int c = 0; c < 2; c++)
                    {
                        g.FillRectangle(new SolidBrush(Color.FromArgb(2, 132, 199)), 150 + c * 75, 200 + r * 65, 45, 42);
                    }
                }
                g.FillRectangle(new SolidBrush(Color.FromArgb(120, 53, 15)), 190, 335, 40, 60);
            }
            return bmp;
        }
    }
}