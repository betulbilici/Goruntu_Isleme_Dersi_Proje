using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev5 : Form
    {
        private Bitmap orijinalResim;
        private Bitmap cizimliResim;
        private readonly List<PointF> cokgenNoktalar = new List<PointF>();
        private bool cokgenKapali = false;

        private PictureBox pbKaynak, pbSonuc;
        private ModernHapRozet rozetKose, rozetMean;
        private ModernSurgu trkSablon;
        private Label lblSablon, lblBilgi, lblAltBilgi;

        public Hafta5Odev5()
        {
            Text = "Hafta 5 - Ödev 5 | Çoklu Nokta (Çokgen) ile Bina Dışı Mean Bulanıklaştırma";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekSahneYukle(otomatikBinaSec: true);
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 5 - Ödev 5 | Çoklu Nokta ile Seçilen Binanın Dışında Kalan Alanı Mean ile Bulanıklaştırma",
                "< Ödev 4", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev4()),
                "Ödev 6 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev6()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 305);

            Label lblBaslik = new Label
            {
                Text = "ÇOKGEN SEÇİMİ VE DIŞ BULANIKLIK",
                Location = new Point(18, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Fotoğraf Seç", true, 260, 36);
            btnFotoSec.Location = new Point(18, 38);
            btnFotoSec.Click += (s, e) => FotoSec();

            ModernHapButon btnOrnekBina = FormGezintiYardimcisi.ModernButonOlustur("Örnek Bina Seç", false, 168, 36);
            btnOrnekBina.Location = new Point(18, 82);
            btnOrnekBina.Click += (s, e) => OrnekSahneYukle(otomatikBinaSec: true);

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("Sıfırla", false, 86, 36);
            btnSifirla.Location = new Point(192, 82);
            btnSifirla.Click += (s, e) => SecimiSifirla();

            ModernHapButon btnUygula = FormGezintiYardimcisi.ModernButonOlustur("Çokgeni Kapat ve Uygula", true, 260, 36);
            btnUygula.NormalArkaPlan = FormGezintiYardimcisi.BirincilMavi;
            btnUygula.HoverArkaPlan = Color.FromArgb(2, 132, 199);
            btnUygula.Location = new Point(18, 126);
            btnUygula.Click += (s, e) => CokgeniKapatVeUygula();

            lblSablon = new Label
            {
                Text = "Dış Alan Mean Şablonu: 9×9",
                Location = new Point(18, 178),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };

            trkSablon = new ModernSurgu
            {
                Location = new Point(18, 200),
                Width = 260,
                Minimum = 1,
                Maximum = 6,
                Value = 4
            };
            trkSablon.Scroll += (s, e) =>
            {
                int k = trkSablon.Value * 2 + 1;
                lblSablon.Text = $"Dış Alan Mean Şablonu: {k}×{k}";
                rozetMean.MetinGuncelle($"Mean {k}×{k}");
                if (cokgenKapali && cokgenNoktalar.Count >= 3)
                    DisAlaniBulaniklastir();
            };

            ModernKartPanel kartBilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(18, 246), new Size(260, 320), out lblBilgi);
            lblBilgi.Font = new Font("Segoe UI", 8.8f);
            lblBilgi.Text =
                "ÇOKLU NOKTA KULLANIMI\n\n" +
                "• Sol Tık: Bina/nesne çevresine sınırsız\n" +
                "  sayıda çokgen köşesi ekler.\n" +
                "• Sağ Tık veya 'Çokgeni Kapat ve Uygula':\n" +
                "  Son noktayı ilk noktaya bağlayarak\n" +
                "  çokgeni kapatır.\n\n" +
                "ALGORİTMA:\n" +
                "• Ray-Casting poligon testi ile seçilen\n" +
                "  binanın içindeki pikseller orijinal\n" +
                "  netliğinde korunur.\n" +
                "• Çokgen dışında kalan tüm arka plan\n" +
                "  piksellerine seçili boyutta (3×3..13×13)\n" +
                "  Mean filtresi uygulanır (Alan derinliği\n" +
                "  / arka plan odak dışı efekti).";

            pnlSag.Controls.AddRange(new Control[]
            {
                lblBaslik, btnFotoSec, btnOrnekBina, btnSifirla, btnUygula,
                lblSablon, trkSablon, kartBilgi
            });

            rozetKose = new ModernHapRozet();
            rozetKose.MetinGuncelle("0 Köşe");

            rozetMean = new ModernHapRozet();
            rozetMean.MetinGuncelle("Mean 9×9");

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
                tbl, 0, 0, "1. Kaynak Görüntü (Çoklu Nokta Bina Seçimi)", null, null, rozetKose);
            pbKaynak.Cursor = Cursors.Cross;
            pbKaynak.MouseClick += PbKaynak_MouseClick;

            pbSonuc = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 0, "2. Bina İçi Net / Dış Alan Mean Bulanık Sonuç", null, null, rozetMean);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Sol tıkla bina köşelerini işaretleyin, sağ tıkla veya butonla çokgeni kapatarak dış alanı bulanıklaştırın.",
                out lblAltBilgi);
            tbl.Controls.Add(altSerit, 0, 1);
            tbl.SetColumnSpan(altSerit, 2);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private void FotoSec()
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("Bina veya Odak Nesnesi İçeren Fotoğraf Seçin");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            using Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(ham, 500);
            orijinalResim?.Dispose();
            orijinalResim = new Bitmap(sinirli.Width, sinirli.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(orijinalResim))
                g.DrawImage(sinirli, 0, 0, sinirli.Width, sinirli.Height);

            SecimiSifirla();
        }

        private void OrnekSahneYukle(bool otomatikBinaSec)
        {
            orijinalResim?.Dispose();
            orijinalResim = BinaManzaraUret();
            cokgenNoktalar.Clear();
            cokgenKapali = false;

            if (otomatikBinaSec)
            {
                // Çatı + bina gövdesi etrafında 7 noktalı çokgen
                cokgenNoktalar.Add(new PointF(210, 92));
                cokgenNoktalar.Add(new PointF(314, 175));
                cokgenNoktalar.Add(new PointF(298, 176));
                cokgenNoktalar.Add(new PointF(298, 396));
                cokgenNoktalar.Add(new PointF(122, 396));
                cokgenNoktalar.Add(new PointF(122, 176));
                cokgenNoktalar.Add(new PointF(106, 175));
                cokgenKapali = true;
                rozetKose.MetinGuncelle($"{cokgenNoktalar.Count} Köşe");
                CokgeniCiz();
                DisAlaniBulaniklastir();
            }
            else
            {
                SecimiSifirla();
            }
        }

        private void SecimiSifirla()
        {
            if (orijinalResim == null) return;
            cokgenNoktalar.Clear();
            cokgenKapali = false;
            CokgeniCiz();
            pbSonuc.Image?.Dispose();
            pbSonuc.Image = new Bitmap(orijinalResim);
            rozetKose.MetinGuncelle("0 Köşe");
            lblAltBilgi.Text = "Seçim sıfırlandı. Sol tıkla bina köşelerini işaretleyin, sağ tıkla çokgeni kapatın.";
        }

        private void CokgeniKapatVeUygula()
        {
            if (cokgenNoktalar.Count < 3)
            {
                MessageBox.Show("Çokgen oluşturmak için sol görüntü üzerinde en az 3 köşe seçmelisiniz.", "En Az 3 Köşe Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cokgenKapali = true;
            CokgeniCiz();
            DisAlaniBulaniklastir();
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

            if (e.Button == MouseButtons.Right)
            {
                CokgeniKapatVeUygula();
                return;
            }

            if (cokgenKapali)
            {
                cokgenNoktalar.Clear();
                cokgenKapali = false;
            }

            PointF pt = PikseleCevir(pbKaynak, e.Location);
            if (pt.X < 0) return;

            cokgenNoktalar.Add(pt);
            rozetKose.MetinGuncelle($"{cokgenNoktalar.Count} Köşe");
            CokgeniCiz();
            lblAltBilgi.Text = $"{cokgenNoktalar.Count} köşe eklendi. Yeni köşe için sol tık, çokgeni kapatıp uygulamak için sağ tık yapın.";
        }

        private void CokgeniCiz()
        {
            cizimliResim?.Dispose();
            cizimliResim = new Bitmap(orijinalResim);
            using (Graphics g = Graphics.FromImage(cizimliResim))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (cokgenKapali && cokgenNoktalar.Count >= 3)
                {
                    using SolidBrush icDolgu = new SolidBrush(Color.FromArgb(42, 16, 185, 129));
                    using Pen kapaliKalem = new Pen(Color.FromArgb(16, 185, 129), 2.4f);
                    g.FillPolygon(icDolgu, cokgenNoktalar.ToArray());
                    g.DrawPolygon(kapaliKalem, cokgenNoktalar.ToArray());
                }
                else if (cokgenNoktalar.Count > 1)
                {
                    using Pen acikKalem = new Pen(Color.FromArgb(14, 165, 233), 2.4f);
                    g.DrawLines(acikKalem, cokgenNoktalar.ToArray());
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
            int r = trkSablon.Value;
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
                    if (!NoktaCokgenIcindeMi(x, y, cokgenNoktalar))
                    {
                        disPikselSayisi++;
                        int sumB = 0, sumG = 0, sumR = 0, count = 0;
                        for (int ky = -r; ky <= r; ky++)
                        {
                            int ny = Math.Clamp(y + ky, 0, h - 1);
                            int rowOffset = ny * stride;
                            for (int kx = -r; kx <= r; kx++)
                            {
                                int nx = Math.Clamp(x + kx, 0, w - 1);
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

            pbSonuc.Image?.Dispose();
            pbSonuc.Image = sonuc;
            lblAltBilgi.Text = $"Tamamlandı: {cokgenNoktalar.Count} köşeli bina alanı net korundu, dışındaki {disPikselSayisi:N0} arka plan pikseli {k}×{k} Mean ile bulanıklaştırıldı.";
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

        private static Bitmap BinaManzaraUret()
        {
            int w = 420, h = 460;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(125, 211, 252));

            g.FillEllipse(Brushes.Gold, 310, 32, 55, 55);
            g.FillEllipse(Brushes.White, 38, 42, 95, 38);
            g.FillEllipse(Brushes.White, 75, 32, 85, 44);
            using (SolidBrush cimen = new SolidBrush(Color.FromArgb(34, 197, 94)))
                g.FillRectangle(cimen, 0, 390, w, 70);

            // Arka plan dağlar ve ağaçlar (bulanıklık etkisini net göstermek için detaylı doku)
            Point[] solDag = { new Point(0, 390), new Point(78, 225), new Point(165, 390) };
            Point[] sagDag = { new Point(250, 390), new Point(352, 210), new Point(420, 390) };
            using (SolidBrush dagFirca = new SolidBrush(Color.FromArgb(100, 116, 139)))
            {
                g.FillPolygon(dagFirca, solDag);
                g.FillPolygon(dagFirca, sagDag);
            }

            g.FillRectangle(Brushes.SaddleBrown, 42, 315, 14, 78);
            g.FillEllipse(Brushes.ForestGreen, 15, 258, 68, 68);
            g.FillRectangle(Brushes.SaddleBrown, 355, 310, 14, 82);
            g.FillEllipse(Brushes.DarkGreen, 328, 250, 70, 70);

            // Merkezdeki Odak Bina
            Point[] cati = { new Point(110, 175), new Point(210, 95), new Point(310, 175) };
            using (SolidBrush catiFirca = new SolidBrush(Color.FromArgb(185, 28, 28)))
                g.FillPolygon(catiFirca, cati);
            using (SolidBrush govdeFirca = new SolidBrush(Color.FromArgb(248, 250, 252)))
                g.FillRectangle(govdeFirca, 125, 175, 170, 218);
            using (Pen govdeKalem = new Pen(Color.FromArgb(51, 65, 85), 2))
                g.DrawRectangle(govdeKalem, 125, 175, 170, 218);

            using (SolidBrush pencereFirca = new SolidBrush(Color.FromArgb(2, 132, 199)))
            {
                for (int r = 0; r < 2; r++)
                    for (int c = 0; c < 2; c++)
                        g.FillRectangle(pencereFirca, 150 + c * 75, 200 + r * 65, 45, 42);
            }
            using (SolidBrush kapiFirca = new SolidBrush(Color.FromArgb(120, 53, 15)))
                g.FillRectangle(kapiFirca, 190, 333, 40, 60);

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
