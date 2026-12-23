using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev3a : Form
    {
        private Bitmap orijinalResim;
        private Bitmap cizimliResim;
        private readonly List<PointF> koseler = new List<PointF>();

        private PictureBox pbKaynak, pbSonuc;
        private ModernHapRozet rozetSecim, rozetEfekt;
        private ModernSurgu trkDagilim, trkBulanik;
        private Label lblDagilim, lblBulanik, lblBilgi, lblAltBilgi;

        public Hafta5Odev3a()
        {
            Text = "Hafta 5 - Ödev 3a | 4 Köşe Seçimi ile Tabelayı Buzlu Cama Çevirme";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekSahneYukle(otomatik4Kose: true);
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 5 - Ödev 3a | 4 Köşe Tıklama ile Tabelayı Buzlu Cama Çevirme",
                "< Ödev 2", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev2()),
                "Ödev 4 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev4()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 305);

            Label lblBaslik = new Label
            {
                Text = "TABELA SEÇİMİ VE BUZLU CAM",
                Location = new Point(18, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Fotoğraf Seç", true, 260, 36);
            btnFotoSec.Location = new Point(18, 38);
            btnFotoSec.Click += (s, e) => FotoSec();

            ModernHapButon btnOtoSec = FormGezintiYardimcisi.ModernButonOlustur("Örnek Tabela (4 Köşe)", false, 168, 36);
            btnOtoSec.Location = new Point(18, 82);
            btnOtoSec.Click += (s, e) => OrnekSahneYukle(otomatik4Kose: true);

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("Sıfırla", false, 86, 36);
            btnSifirla.Location = new Point(192, 82);
            btnSifirla.Click += (s, e) => SecimiSifirla();

            ModernHapButon btnUygula = FormGezintiYardimcisi.ModernButonOlustur("Buzlu Cam Uygula", true, 260, 36);
            btnUygula.NormalArkaPlan = FormGezintiYardimcisi.BirincilMavi;
            btnUygula.HoverArkaPlan = Color.FromArgb(2, 132, 199);
            btnUygula.Location = new Point(18, 126);
            btnUygula.Click += (s, e) =>
            {
                if (koseler.Count < 4)
                {
                    MessageBox.Show("Lütfen önce sol görüntü üzerindeki tabelanın 4 köşesine sırayla tıklayın.", "4 Köşe Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                BuzluCamUygula();
            };

            lblDagilim = new Label
            {
                Text = "Cam Kırılma Dağılımı (Jitter): 8 px",
                Location = new Point(18, 178),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };

            trkDagilim = new ModernSurgu
            {
                Location = new Point(18, 200),
                Width = 260,
                Minimum = 1,
                Maximum = 20,
                Value = 8
            };
            trkDagilim.Scroll += AyarDegisti;

            lblBulanik = new Label
            {
                Text = "Yumuşatma Şablonu (Mean): 7×7",
                Location = new Point(18, 238),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };

            trkBulanik = new ModernSurgu
            {
                Location = new Point(18, 260),
                Width = 260,
                Minimum = 1,
                Maximum = 7,
                Value = 3
            };
            trkBulanik.Scroll += AyarDegisti;

            ModernKartPanel kartBilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(18, 304), new Size(260, 290), out lblBilgi);
            lblBilgi.Font = new Font("Segoe UI", 8.8f);
            lblBilgi.Text =
                "NASIL ÇALIŞIR?\n\n" +
                "1. Sol görüntüde gizlenmek istenen\n" +
                "   tabelanın 4 köşesine tıklanır.\n" +
                "2. Ray-Casting (Işın Geçişi) testi ile\n" +
                "   yalnızca dörtgen içindeki pikseller\n" +
                "   tespit edilir; dış bölgeye dokunulmaz.\n" +
                "3. İç bölgede rastgele komşu piksel\n" +
                "   kaydırması (cam kırılması / jitter)\n" +
                "   ve Mean yumuşatma + hafif buzlu\n" +
                "   beyazlık harmanlanarak gerçekçi\n" +
                "   buzlu cam efekti oluşturulur.";

            pnlSag.Controls.AddRange(new Control[]
            {
                lblBaslik, btnFotoSec, btnOtoSec, btnSifirla, btnUygula,
                lblDagilim, trkDagilim, lblBulanik, trkBulanik, kartBilgi
            });

            rozetSecim = new ModernHapRozet();
            rozetSecim.MetinGuncelle("0 / 4 Köşe");

            rozetEfekt = new ModernHapRozet();
            rozetEfekt.MetinGuncelle("8 px • 7×7");

            TableLayoutPanel tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 2,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 87f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 13f));

            pbKaynak = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 0, "1. Kaynak Görüntü (4 Köşe Seçimi)", null, null, rozetSecim);
            pbKaynak.Cursor = Cursors.Cross;
            pbKaynak.MouseClick += PbKaynak_MouseClick;

            pbSonuc = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 0, "2. Buzlu Cam Uygulanan Tabela Sonucu", null, null, rozetEfekt);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Sol görüntüdeki tabelanın 4 köşesine tıklayarak yalnızca seçili dörtgeni buzlu cama çevirin.",
                out lblAltBilgi);
            tbl.Controls.Add(altSerit, 0, 1);
            tbl.SetColumnSpan(altSerit, 2);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private void AyarDegisti(object sender, EventArgs e)
        {
            int kBoyut = trkBulanik.Value * 2 + 1;
            lblDagilim.Text = $"Cam Kırılma Dağılımı (Jitter): {trkDagilim.Value} px";
            lblBulanik.Text = $"Yumuşatma Şablonu (Mean): {kBoyut}×{kBoyut}";
            rozetEfekt.MetinGuncelle($"{trkDagilim.Value} px • {kBoyut}×{kBoyut}");
            if (koseler.Count == 4)
                BuzluCamUygula();
        }

        private void FotoSec()
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("Tabela İçeren Fotoğraf Seçin");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            using Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(ham, 520);
            orijinalResim?.Dispose();
            orijinalResim = new Bitmap(sinirli.Width, sinirli.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(orijinalResim))
                g.DrawImage(sinirli, 0, 0, sinirli.Width, sinirli.Height);

            SecimiSifirla();
        }

        private void OrnekSahneYukle(bool otomatik4Kose)
        {
            orijinalResim?.Dispose();
            orijinalResim = HazirTabelaSahnesiUret();
            koseler.Clear();

            if (otomatik4Kose)
            {
                koseler.Add(new PointF(75, 175));
                koseler.Add(new PointF(345, 145));
                koseler.Add(new PointF(345, 295));
                koseler.Add(new PointF(75, 275));
                CizimiYenile();
                rozetSecim.MetinGuncelle("4 / 4 Köşe");
                BuzluCamUygula();
            }
            else
            {
                SecimiSifirla();
            }
        }

        private void SecimiSifirla()
        {
            if (orijinalResim == null) return;
            koseler.Clear();
            CizimiYenile();
            pbSonuc.Image?.Dispose();
            pbSonuc.Image = new Bitmap(orijinalResim);
            rozetSecim.MetinGuncelle("0 / 4 Köşe");
            lblAltBilgi.Text = "Seçim sıfırlandı. Sol görüntüdeki tabelanın 4 köşesine sırayla sol tıklayın.";
        }

        private void CizimiYenile()
        {
            cizimliResim?.Dispose();
            cizimliResim = new Bitmap(orijinalResim);
            using (Graphics g = Graphics.FromImage(cizimliResim))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int r = Math.Max(4, orijinalResim.Width / 85);
                using Pen cizgi = new Pen(Color.FromArgb(14, 165, 233), 2.2f);
                using Pen halka = new Pen(Color.White, 2f);
                using Font f = new Font("Segoe UI", 10.5f, FontStyle.Bold);

                if (koseler.Count == 4)
                {
                    using SolidBrush icDolgu = new SolidBrush(Color.FromArgb(40, 14, 165, 233));
                    g.FillPolygon(icDolgu, koseler.ToArray());
                    g.DrawPolygon(cizgi, koseler.ToArray());
                }
                else if (koseler.Count > 1)
                {
                    g.DrawLines(cizgi, koseler.ToArray());
                }

                for (int i = 0; i < koseler.Count; i++)
                {
                    PointF pt = koseler[i];
                    g.FillEllipse(Brushes.Crimson, pt.X - r, pt.Y - r, r * 2, r * 2);
                    g.DrawEllipse(halka, pt.X - r, pt.Y - r, r * 2, r * 2);
                    g.DrawString((i + 1).ToString(), f, Brushes.Crimson, pt.X + r + 2, pt.Y - r - 2);
                }
            }
            pbKaynak.Image = cizimliResim;
        }

        private static PointF PikseleCevir(PictureBox pb, Point mouseKonum)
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

        private void PbKaynak_MouseClick(object sender, MouseEventArgs e)
        {
            if (orijinalResim == null) return;
            if (koseler.Count >= 4)
                koseler.Clear();

            PointF pt = PikseleCevir(pbKaynak, e.Location);
            if (pt.X < 0) return;

            koseler.Add(pt);
            rozetSecim.MetinGuncelle($"{koseler.Count} / 4 Köşe");
            CizimiYenile();

            if (koseler.Count < 4)
                lblAltBilgi.Text = $"Köşe {koseler.Count}/4 seçildi. Tabelanın sıradaki köşesine tıklayın.";
            else
                BuzluCamUygula();
        }

        private void BuzluCamUygula()
        {
            int w = orijinalResim.Width, h = orijinalResim.Height;
            int dagilim = trkDagilim.Value;
            int yariCap = trkBulanik.Value;
            int kBoyut = yariCap * 2 + 1;

            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = orijinalResim.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            byte[] buf = new byte[stride * h];
            byte[] dst = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);
            Array.Copy(src, buf, src.Length);
            Array.Copy(src, dst, src.Length);

            Random rnd = new Random(100);
            bool[,] icerde = new bool[w, h];
            int seciliPiksel = 0;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (NoktaCokgenIcindeMi(x, y, koseler))
                    {
                        icerde[x, y] = true;
                        seciliPiksel++;
                        int rx = Math.Clamp(x + rnd.Next(-dagilim, dagilim + 1), 0, w - 1);
                        int ry = Math.Clamp(y + rnd.Next(-dagilim, dagilim + 1), 0, h - 1);
                        int sIdx = ry * stride + rx * 3;
                        int bIdx = y * stride + x * 3;
                        buf[bIdx] = src[sIdx];
                        buf[bIdx + 1] = src[sIdx + 1];
                        buf[bIdx + 2] = src[sIdx + 2];
                    }
                }
            }

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (icerde[x, y])
                    {
                        int sumB = 0, sumG = 0, sumR = 0, count = 0;
                        for (int ky = -yariCap; ky <= yariCap; ky++)
                        {
                            int ny = Math.Clamp(y + ky, 0, h - 1);
                            int row = ny * stride;
                            for (int kx = -yariCap; kx <= yariCap; kx++)
                            {
                                int nx = Math.Clamp(x + kx, 0, w - 1);
                                int idx = row + nx * 3;
                                sumB += buf[idx];
                                sumG += buf[idx + 1];
                                sumR += buf[idx + 2];
                                count++;
                            }
                        }
                        int dIdx = y * stride + x * 3;
                        dst[dIdx] = (byte)Math.Min(255, (sumB / count) * 0.88 + 255 * 0.12);
                        dst[dIdx + 1] = (byte)Math.Min(255, (sumG / count) * 0.88 + 255 * 0.12);
                        dst[dIdx + 2] = (byte)Math.Min(255, (sumR / count) * 0.88 + 255 * 0.12);
                    }
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            orijinalResim.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);

            pbSonuc.Image?.Dispose();
            pbSonuc.Image = sonuc;
            lblAltBilgi.Text = $"Tamamlandı: Seçilen 4 köşeli tabela içindeki {seciliPiksel:N0} piksele buzlu cam efekti uygulandı (Dağılım: {dagilim} px, Mean: {kBoyut}×{kBoyut}).";
        }

        private static bool NoktaCokgenIcindeMi(float px, float py, List<PointF> poligon)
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

        private static Bitmap HazirTabelaSahnesiUret()
        {
            int w = 420, h = 460;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(186, 230, 253));

            using (SolidBrush binaFirca = new SolidBrush(Color.FromArgb(100, 116, 139)))
                g.FillRectangle(binaFirca, 35, 45, 350, 375);

            using (SolidBrush camFirca = new SolidBrush(Color.FromArgb(51, 65, 85)))
            {
                for (int row = 0; row < 4; row++)
                    for (int col = 0; col < 3; col++)
                        g.FillRectangle(camFirca, 65 + col * 105, 75 + row * 82, 70, 48);
            }

            Point[] tabela =
            {
                new Point(75, 175),
                new Point(345, 145),
                new Point(345, 295),
                new Point(75, 275)
            };
            using (SolidBrush tabelaFirca = new SolidBrush(Color.FromArgb(220, 38, 38)))
                g.FillPolygon(tabelaFirca, tabela);
            using (Pen cerceve = new Pen(Color.White, 4))
                g.DrawPolygon(cerceve, tabela);
            using (Font f1 = new Font("Segoe UI", 27, FontStyle.Bold))
            using (Font f2 = new Font("Segoe UI", 21, FontStyle.Bold))
            {
                g.DrawString("REKLAM", f1, Brushes.White, 120, 182);
                g.DrawString("TABELASI", f2, Brushes.Gold, 128, 228);
            }

            using (SolidBrush zeminFirca = new SolidBrush(Color.FromArgb(71, 85, 105)))
                g.FillRectangle(zeminFirca, 0, 420, w, 40);

            return bmp;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            orijinalResim?.Dispose();
            cizimliResim?.Dispose();
            pbSonuc?.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
