using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev6 : Form
    {
        private Bitmap orijinalResim;
        private Bitmap tuvalResim;
        private Bitmap onHesapliBulanik;
        private bool ciziyorMu = false;
        private Point sonMouseEkran = new Point(-100, -100);
        private bool hazir = false;

        private PictureBox pbOrijinal, pbTuval;
        private ModernHapRozet rozetBoyut, rozetFirca;
        private ModernSurgu trkFircaCap;
        private ComboBox cmbSekil, cmbKenar, cmbYogunluk, cmbAlgoritma;
        private Label lblBoyutDeger, lblBilgi, lblAltBilgi;

        public Hafta5Odev6()
        {
            Text = "Hafta 5 - Ödev 6 | Mouse Hareketini Takip Eden Blur Tool (Size/Shape/Edge/Intensity)";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();

            orijinalResim = VarsayilanGorselYukle();
            TuvaliSifirla();
            hazir = true;
            AyarGuncelle();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 5 - Ödev 6 | Mouse Hareketini Takip Eden Bulanıklaştırma Fırçası (Blur Tool)",
                "< Ödev 5", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev5()),
                "Ödev 7 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev7()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 310);

            Label lblBaslik = new Label
            {
                Text = "BLUR TOOL FIRÇA PARAMETRELERİ",
                Location = new Point(18, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Fotoğraf Seç", true, 168, 36);
            btnFotoSec.Location = new Point(18, 38);
            btnFotoSec.Click += (s, e) => FotoSec();

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("Tuvali Sıfırla", false, 92, 36);
            btnSifirla.Location = new Point(191, 38);
            btnSifirla.Click += (s, e) =>
            {
                TuvaliSifirla();
                OnHesapliBulanikUret();
                lblAltBilgi.Text = "Tuval orijinal haline sıfırlandı. Sağ görüntü üzerinde sol tuşa basılı tutarak bulanıklaştırın.";
            };

            lblBoyutDeger = new Label
            {
                Text = "1. Fırça Boyutu (Size): 56 px",
                Location = new Point(18, 84),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };

            trkFircaCap = new ModernSurgu
            {
                Location = new Point(18, 105),
                Width = 265,
                Minimum = 16,
                Maximum = 120,
                Value = 56
            };
            trkFircaCap.Scroll += AyarDegisti;

            Label lblSekil = EtiketOlustur("2. Fırça Şekli (Shape):", 140);
            cmbSekil = AcilirListeOlustur(160, new[] { "Daire Fırça (Circular)", "Kare Fırça (Square)" }, 0);
            cmbSekil.SelectedIndexChanged += AyarDegisti;

            Label lblKenar = EtiketOlustur("3. Kenar Geçişi (Edge Feathering):", 194);
            cmbKenar = AcilirListeOlustur(214, new[]
            {
                "Edge %100 (Merkezden Kenara Yumuşak)",
                "Edge %50 (Yarıdan Kenara Yumuşak)",
                "Edge %0 (Sert Kenarlı Tam Etki)"
            }, 1);
            cmbKenar.SelectedIndexChanged += AyarDegisti;

            Label lblYogunluk = EtiketOlustur("4. Bulanıklık Yoğunluğu (Intensity):", 248);
            cmbYogunluk = AcilirListeOlustur(268, new[]
            {
                "Düşük Yoğunluk (3×3 Matris)",
                "Orta Yoğunluk (5×5 Matris)",
                "Yüksek Yoğunluk (7×7 Matris)",
                "Çok Yüksek Yoğunluk (9×9 Matris)"
            }, 1);
            cmbYogunluk.SelectedIndexChanged += AyarDegisti;

            Label lblAlgoritma = EtiketOlustur("5. Bulanıklaştırma Algoritması:", 302);
            cmbAlgoritma = AcilirListeOlustur(322, new[]
            {
                "Mean (Ortalama Bulanıklaştırma)",
                "Median (Ortanca Bulanıklaştırma)",
                "Gauss (Ağırlıklı Bulanıklaştırma)"
            }, 2);
            cmbAlgoritma.SelectedIndexChanged += AyarDegisti;

            ModernKartPanel kartBilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(18, 362), new Size(265, 290), out lblBilgi);
            lblBilgi.Font = new Font("Segoe UI", 8.7f);
            lblBilgi.Text =
                "BLUR TOOL KULLANIMI\n\n" +
                "• Sağdaki etkileşimli tuval üzerinde fare\n" +
                "  hareket ettikçe fırça sınırı canlı çizilir.\n" +
                "• Sol tuşa basılı tutarak sürüklediğiniz\n" +
                "  bölgeler kümülatif olarak bulanıklaşır.\n\n" +
                "KENAR YUMUŞATMA (EDGE):\n" +
                "• %100: α = 1 − d/R (tam yumuşak geçiş)\n" +
                "• %50 : İç yarıda tam, dış yarıda azalan\n" +
                "• %0  : α = 1 (keskin fırça kenarı)";

            pnlSag.Controls.AddRange(new Control[]
            {
                lblBaslik, btnFotoSec, btnSifirla, lblBoyutDeger, trkFircaCap,
                lblSekil, cmbSekil, lblKenar, cmbKenar,
                lblYogunluk, cmbYogunluk, lblAlgoritma, cmbAlgoritma, kartBilgi
            });

            rozetBoyut = new ModernHapRozet();
            rozetFirca = new ModernHapRozet();

            TableLayoutPanel tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 2,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 87f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 13f));

            pbOrijinal = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 0, "1. Orijinal Referans Görüntü", null, null, rozetBoyut);

            pbTuval = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 0, "2. Etkileşimli Blur Tool Tuvali (Sürükleyerek Boyayın)", null, null, rozetFirca);
            pbTuval.Cursor = Cursors.Cross;
            pbTuval.MouseDown += PbTuval_MouseDown;
            pbTuval.MouseMove += PbTuval_MouseMove;
            pbTuval.MouseUp += PbTuval_MouseUp;
            pbTuval.MouseLeave += PbTuval_MouseLeave;
            pbTuval.Paint += PbTuval_Paint;

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Sağdaki tuval üzerinde farenin sol tuşuna basılı tutarak istediğiniz bölgeyi gerçek zamanlı bulanıklaştırın.",
                out lblAltBilgi);
            tbl.Controls.Add(altSerit, 0, 1);
            tbl.SetColumnSpan(altSerit, 2);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private static Label EtiketOlustur(string metin, int y)
        {
            return new Label
            {
                Text = metin,
                Location = new Point(18, y),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };
        }

        private static ComboBox AcilirListeOlustur(int y, object[] ogeler, int varsayilan)
        {
            ComboBox cmb = new ComboBox
            {
                Location = new Point(18, y),
                Width = 265,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmb.Items.AddRange(ogeler);
            cmb.SelectedIndex = varsayilan;
            return cmb;
        }

        private static Bitmap VarsayilanGorselYukle()
        {
            using Bitmap yuklenen = BitmapYardimcisi.OrnekGorselYukle("kisi_onplan.jpg")
                                 ?? BitmapYardimcisi.OrnekGorselYukle("lena_rgb.jpg");
            if (yuklenen != null)
            {
                using Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(yuklenen, 430);
                Bitmap bmp = new Bitmap(sinirli.Width, sinirli.Height, PixelFormat.Format24bppRgb);
                using Graphics g = Graphics.FromImage(bmp);
                g.DrawImage(sinirli, 0, 0, sinirli.Width, sinirli.Height);
                return bmp;
            }
            return HazirPortreSahnesiUret();
        }

        private void FotoSec()
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("Blur Tool İçin Fotoğraf Seçin");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            using Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(ham, 450);
            orijinalResim?.Dispose();
            orijinalResim = new Bitmap(sinirli.Width, sinirli.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(orijinalResim))
                g.DrawImage(sinirli, 0, 0, sinirli.Width, sinirli.Height);

            TuvaliSifirla();
            OnHesapliBulanikUret();
        }

        private void TuvaliSifirla()
        {
            tuvalResim?.Dispose();
            tuvalResim = new Bitmap(orijinalResim.Width, orijinalResim.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(tuvalResim))
                g.DrawImage(orijinalResim, 0, 0, orijinalResim.Width, orijinalResim.Height);

            pbOrijinal.Image = orijinalResim;
            pbTuval.Image = tuvalResim;
            rozetBoyut.MetinGuncelle($"{orijinalResim.Width}×{orijinalResim.Height}");
        }

        private void AyarDegisti(object sender, EventArgs e)
        {
            if (hazir) AyarGuncelle();
        }

        private int SeciliSablonBoyutu() => 3 + cmbYogunluk.SelectedIndex * 2;

        private void AyarGuncelle()
        {
            int cap = trkFircaCap.Value;
            lblBoyutDeger.Text = $"1. Fırça Boyutu (Size): {cap} px";
            string sekilAd = cmbSekil.SelectedIndex == 0 ? "Daire" : "Kare";
            string kenarAd = cmbKenar.SelectedIndex == 0 ? "%100" : (cmbKenar.SelectedIndex == 1 ? "%50" : "%0");
            int k = SeciliSablonBoyutu();
            string algoAd = cmbAlgoritma.SelectedIndex == 0 ? "Mean" : (cmbAlgoritma.SelectedIndex == 1 ? "Median" : "Gauss");

            rozetFirca.MetinGuncelle($"{algoAd} {k}×{k} • {sekilAd} {cap}px • {kenarAd}");
            OnHesapliBulanikUret();
            pbTuval.Invalidate();
        }

        private void OnHesapliBulanikUret()
        {
            Bitmap kaynak = tuvalResim ?? orijinalResim;
            if (kaynak == null) return;

            int k = SeciliSablonBoyutu();
            int algo = cmbAlgoritma.SelectedIndex;

            onHesapliBulanik?.Dispose();
            onHesapliBulanik = algo switch
            {
                0 => MeanUygula(kaynak, k),
                1 => MedianUygula(kaynak, k),
                _ => GaussUygula(kaynak, k)
            };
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

        private void PbTuval_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ciziyorMu = true;
                sonMouseEkran = e.Location;
                OnHesapliBulanikUret();
                FircaUygula(e.Location);
            }
        }

        private void PbTuval_MouseMove(object sender, MouseEventArgs e)
        {
            sonMouseEkran = e.Location;
            if (ciziyorMu)
                FircaUygula(e.Location);
            else
                pbTuval.Invalidate();
        }

        private void PbTuval_MouseUp(object sender, MouseEventArgs e)
        {
            if (ciziyorMu)
            {
                ciziyorMu = false;
                OnHesapliBulanikUret();
                pbTuval.Invalidate();
            }
        }

        private void PbTuval_MouseLeave(object sender, EventArgs e)
        {
            ciziyorMu = false;
            sonMouseEkran = new Point(-100, -100);
            pbTuval.Invalidate();
        }

        private void PbTuval_Paint(object sender, PaintEventArgs e)
        {
            if (sonMouseEkran.X < 0 || pbTuval.Image == null) return;
            float rw = pbTuval.Image.Width, rh = pbTuval.Image.Height;
            float cw = pbTuval.ClientSize.Width, ch = pbTuval.ClientSize.Height;
            float oran = Math.Min(cw / rw, ch / rh);
            float ekranCap = trkFircaCap.Value * oran;
            float r = ekranCap / 2f;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using Pen kalem = new Pen(Color.FromArgb(14, 165, 233), 2f) { DashStyle = DashStyle.Dash };
            if (cmbSekil.SelectedIndex == 0)
                e.Graphics.DrawEllipse(kalem, sonMouseEkran.X - r, sonMouseEkran.Y - r, ekranCap, ekranCap);
            else
                e.Graphics.DrawRectangle(kalem, sonMouseEkran.X - r, sonMouseEkran.Y - r, ekranCap, ekranCap);
        }

        private void FircaUygula(Point mouseKonum)
        {
            if (tuvalResim == null || onHesapliBulanik == null) return;
            PointF merkez = PikseleCevir(pbTuval, mouseKonum);
            if (merkez.X < 0) return;

            int w = tuvalResim.Width, h = tuvalResim.Height;
            float yariCap = Math.Max(1f, trkFircaCap.Value / 2f);
            bool daireMi = cmbSekil.SelectedIndex == 0;
            int kenarModu = cmbKenar.SelectedIndex; // 0: %100, 1: %50, 2: %0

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
                        float alpha = kenarModu switch
                        {
                            0 => 1.0f - normMesafe,
                            1 => normMesafe <= 0.5f ? 1.0f : 1.0f - ((normMesafe - 0.5f) / 0.5f),
                            _ => 1.0f
                        };

                        float karisim = alpha * 0.52f;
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
            lblAltBilgi.Text = $"Blur Tool aktif: Konum ({(int)merkez.X}, {(int)merkez.Y}) • {rozetFirca.Text}";
        }

        private static Bitmap MeanUygula(Bitmap kaynak, int k)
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
                        int ny = Math.Clamp(y + ky, 0, h - 1);
                        int row = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Clamp(x + kx, 0, w - 1);
                            int idx = row + nx * 3;
                            b += src[idx]; g += src[idx + 1]; red += src[idx + 2]; c++;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)(b / c);
                    dst[dIdx + 1] = (byte)(g / c);
                    dst[dIdx + 2] = (byte)(red / c);
                }
            }
            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData);
            sonuc.UnlockBits(dData);
            return sonuc;
        }

        private static Bitmap MedianUygula(Bitmap kaynak, int k)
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
                        int ny = Math.Clamp(y + ky, 0, h - 1);
                        int row = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Clamp(x + kx, 0, w - 1);
                            int idx = row + nx * 3;
                            lb[n] = src[idx]; lg[n] = src[idx + 1]; lr[n] = src[idx + 2]; n++;
                        }
                    }
                    Array.Sort(lb); Array.Sort(lg); Array.Sort(lr);
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = lb[len / 2];
                    dst[dIdx + 1] = lg[len / 2];
                    dst[dIdx + 2] = lr[len / 2];
                }
            }
            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData);
            sonuc.UnlockBits(dData);
            return sonuc;
        }

        private static Bitmap GaussUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            double sigma = k / 2.5;
            double[,] kernel = new double[k, k];
            double sumW = 0;
            for (int y = -r; y <= r; y++)
            {
                for (int x = -r; x <= r; x++)
                {
                    double val = Math.Exp(-(x * x + y * y) / (2 * sigma * sigma));
                    kernel[y + r, x + r] = val;
                    sumW += val;
                }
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
                        int ny = Math.Clamp(y + ky, 0, h - 1);
                        int row = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Clamp(x + kx, 0, w - 1);
                            int idx = row + nx * 3;
                            double wgt = kernel[ky + r, kx + r];
                            b += src[idx] * wgt; g += src[idx + 1] * wgt; red += src[idx + 2] * wgt;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)Math.Clamp((int)Math.Round(b / sumW), 0, 255);
                    dst[dIdx + 1] = (byte)Math.Clamp((int)Math.Round(g / sumW), 0, 255);
                    dst[dIdx + 2] = (byte)Math.Clamp((int)Math.Round(red / sumW), 0, 255);
                }
            }
            Marshal.Copy(dst, 0, dData.Scan0, dst.Length);
            kaynak.UnlockBits(sData);
            sonuc.UnlockBits(dData);
            return sonuc;
        }

        private static Bitmap HazirPortreSahnesiUret()
        {
            int w = 400, h = 440;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(224, 242, 254));
            using (SolidBrush zemin = new SolidBrush(Color.FromArgb(148, 163, 184)))
                g.FillRectangle(zemin, 25, 270, 350, 145);
            using (SolidBrush govde = new SolidBrush(Color.FromArgb(30, 58, 138)))
                g.FillEllipse(govde, 105, 235, 190, 200);
            using (SolidBrush ten = new SolidBrush(Color.FromArgb(245, 203, 167)))
                g.FillEllipse(ten, 140, 92, 120, 150);
            g.FillEllipse(Brushes.Black, 172, 148, 14, 10);
            g.FillEllipse(Brushes.Black, 214, 148, 14, 10);
            using (Pen agiz = new Pen(Color.Crimson, 3))
                g.DrawArc(agiz, 178, 182, 44, 24, 15, 150);

            g.FillRectangle(Brushes.White, 38, 32, 152, 44);
            g.DrawRectangle(Pens.Black, 38, 32, 152, 44);
            using Font f = new Font("Segoe UI", 11, FontStyle.Bold);
            g.DrawString("PLAKA 17 AB 99", f, Brushes.Black, 46, 45);
            return bmp;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            orijinalResim?.Dispose();
            tuvalResim?.Dispose();
            onHesapliBulanik?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
