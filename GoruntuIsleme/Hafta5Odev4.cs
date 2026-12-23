using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev4 : Form
    {
        private Bitmap aktifResim;
        private bool hazir = false;

        private PictureBox pbOrijinal, pbSonuc;
        private ModernHapRozet rozetBoyut, rozetGauss;
        private ComboBox cmbOrnek, cmbSablon;
        private ModernSurgu trkSigma;
        private Label lblSigma, lblMatrisDegerler, lblAltBilgi;

        public Hafta5Odev4()
        {
            Text = "Hafta 5 - Ödev 3b/4 | Gauss Filtresinde Standart Sapma (σ) Değişiminin Etkisi";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekGorselSec(0);
            hazir = true;
            DinamikGaussUygula();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 5 - Ödev 3b/4 | Gauss Filtresinde Standart Sapma (σ) Değişimi ve Çekirdek Matrisi",
                "< Ödev 3a", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev3a()),
                "Ödev 5 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev5()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 315);

            Label lblBaslik = new Label
            {
                Text = "GAUSS STANDART SAPMA (σ) AYARLARI",
                Location = new Point(18, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Fotoğraf Seç", true, 174, 36);
            btnFotoSec.Location = new Point(18, 38);
            btnFotoSec.Click += (s, e) => FotoSec();

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("Sıfırla", false, 88, 36);
            btnSifirla.Location = new Point(199, 38);
            btnSifirla.Click += (s, e) =>
            {
                hazir = false;
                cmbOrnek.SelectedIndex = 0;
                cmbSablon.SelectedIndex = 1;
                trkSigma.Value = 140;
                OrnekGorselSec(0);
                hazir = true;
                DinamikGaussUygula();
            };

            Label lblOrnek = new Label
            {
                Text = "Test Görüntüsü Seç:",
                Location = new Point(18, 84),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbOrnek = new ComboBox
            {
                Location = new Point(18, 104),
                Width = 269,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbOrnek.Items.AddRange(new object[]
            {
                "1. Portre Fotoğrafı (Lena - Yüz/Saç)",
                "2. Manzara Fotoğrafı (Ufuk/Detay)",
                "3. Keskin Geometrik & Yazı Deseni"
            });
            cmbOrnek.SelectedIndex = 0;
            cmbOrnek.SelectedIndexChanged += (s, e) =>
            {
                if (!hazir) return;
                OrnekGorselSec(cmbOrnek.SelectedIndex);
                DinamikGaussUygula();
            };

            Label lblSablon = new Label
            {
                Text = "Gauss Şablon Boyutu:",
                Location = new Point(18, 138),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbSablon = new ComboBox
            {
                Location = new Point(18, 158),
                Width = 269,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbSablon.Items.AddRange(new object[]
            {
                "3×3 Gauss Çekirdeği",
                "5×5 Gauss Çekirdeği",
                "7×7 Gauss Çekirdeği",
                "9×9 Gauss Çekirdeği",
                "11×11 Gauss Çekirdeği"
            });
            cmbSablon.SelectedIndex = 1;
            cmbSablon.SelectedIndexChanged += (s, e) =>
            {
                if (hazir) DinamikGaussUygula();
            };

            lblSigma = new Label
            {
                Text = "Standart Sapma (σ): 1.40",
                Location = new Point(18, 194),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };

            trkSigma = new ModernSurgu
            {
                Location = new Point(18, 216),
                Width = 269,
                Minimum = 25,
                Maximum = 500,
                Value = 140
            };
            trkSigma.Scroll += (s, e) =>
            {
                if (hazir) DinamikGaussUygula();
            };

            ModernKartPanel kartMatris = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(18, 252), new Size(269, 405), out lblMatrisDegerler);
            lblMatrisDegerler.Font = new Font("Consolas", 8.2f);

            pnlSag.Controls.AddRange(new Control[]
            {
                lblBaslik, btnFotoSec, btnSifirla, lblOrnek, cmbOrnek,
                lblSablon, cmbSablon, lblSigma, trkSigma, kartMatris
            });

            rozetBoyut = new ModernHapRozet();
            rozetGauss = new ModernHapRozet();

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

            pbOrijinal = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 0, "1. Orijinal Görüntü", null, null, rozetBoyut);
            pbSonuc = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 0, "2. Dinamik σ ile Gauss Bulanıklaştırma", null, null, rozetGauss);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "G(x,y) = exp(-(x² + y²) / (2σ²)) çekirdeği σ değiştikçe anlık olarak yeniden hesaplanır.",
                out lblAltBilgi);
            tbl.Controls.Add(altSerit, 0, 1);
            tbl.SetColumnSpan(altSerit, 2);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private void FotoSec()
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("Gauss σ Testi İçin Fotoğraf Seçin");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            using Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(ham, 430);
            aktifResim?.Dispose();
            aktifResim = Format24(sinirli);
            pbOrijinal.Image = aktifResim;
            rozetBoyut.MetinGuncelle($"{aktifResim.Width}×{aktifResim.Height}");
            DinamikGaussUygula();
        }

        private void OrnekGorselSec(int index)
        {
            aktifResim?.Dispose();
            Bitmap yuklenen = null;
            if (index == 0)
                yuklenen = BitmapYardimcisi.OrnekGorselYukle("lena_rgb.jpg") ?? BitmapYardimcisi.OrnekGorselYukle("kisi_onplan.jpg");
            else if (index == 1)
                yuklenen = BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");

            if (yuklenen != null)
            {
                using (yuklenen)
                using (Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(yuklenen, 410))
                {
                    aktifResim = Format24(sinirli);
                }
            }
            else
            {
                aktifResim = TestGoruntusuUret();
            }

            pbOrijinal.Image = aktifResim;
            rozetBoyut.MetinGuncelle($"{aktifResim.Width}×{aktifResim.Height}");
        }

        private static Bitmap Format24(Bitmap kaynak)
        {
            Bitmap bmp = new Bitmap(kaynak.Width, kaynak.Height, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.DrawImage(kaynak, 0, 0, kaynak.Width, kaynak.Height);
            return bmp;
        }

        private void DinamikGaussUygula()
        {
            if (aktifResim == null) return;

            double sigma = trkSigma.Value / 100.0;
            int k = 3 + cmbSablon.SelectedIndex * 2;
            int r = k / 2;

            lblSigma.Text = $"Standart Sapma (σ): {sigma:F2}";
            rozetGauss.MetinGuncelle($"{k}×{k} • σ = {sigma:F2}");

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

            for (int y = 0; y < k; y++)
                for (int x = 0; x < k; x++)
                    kernel[y, x] /= toplam;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"NORMALİZE ÇEKİRDEK ({k}×{k}):");
            if (k <= 7)
            {
                for (int y = 0; y < k; y++)
                {
                    for (int x = 0; x < k; x++)
                        sb.Append($"{kernel[y, x]:F3} ");
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine($"Merkez satır özeti (y={r}):");
                for (int x = 0; x < k; x++)
                    sb.Append($"{kernel[r, x]:F2} ");
                sb.AppendLine();
            }

            double merkezYuzde = kernel[r, r] * 100.0;
            double koseYuzde = kernel[0, 0] * 100.0;
            double esitMeanYuzde = 100.0 / (k * k);

            sb.AppendLine();
            sb.AppendLine($"• Merkez Ağırlığı: %{merkezYuzde:F2}");
            sb.AppendLine($"• Köşe Ağırlığı  : %{koseYuzde:F2}");
            sb.AppendLine($"• Mean Eşdeğeri  : %{esitMeanYuzde:F2}");
            sb.AppendLine();
            sb.AppendLine("σ ANALİZİ:");
            if (sigma < 0.75)
                sb.AppendLine("• Çok küçük σ: Çan eğrisi daralır, ağırlık merkezde toplanır (birim dürtüye yaklaşır); görüntü neredeyse hiç bulanıklaşmaz.");
            else if (sigma <= 2.2)
                sb.AppendLine("• Dengeli σ: Merkez pikseli baskın kalırken komşular mesafeyle yumuşakça azalır; doğal Gauss yumuşatması elde edilir.");
            else
                sb.AppendLine("• Büyük σ: Çan eğrisi düzleşir, köşe ve merkez ağırlıkları birbirine yaklaşır; filtre Mean (kutu ortalama) filtresi gibi davranır.");

            lblMatrisDegerler.Text = sb.ToString();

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
                        int ny = Math.Clamp(y + ky, 0, h - 1);
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Clamp(x + kx, 0, w - 1);
                            int idx = rowOffset + nx * 3;
                            double wgt = kernel[ky + r, kx + r];
                            sumB += src[idx] * wgt;
                            sumG += src[idx + 1] * wgt;
                            sumR += src[idx + 2] * wgt;
                        }
                    }
                    int dIdx = y * stride + x * 3;
                    dst[dIdx] = (byte)Math.Clamp((int)Math.Round(sumB), 0, 255);
                    dst[dIdx + 1] = (byte)Math.Clamp((int)Math.Round(sumG), 0, 255);
                    dst[dIdx + 2] = (byte)Math.Clamp((int)Math.Round(sumR), 0, 255);
                }
            }

            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            aktifResim.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);

            pbSonuc.Image?.Dispose();
            pbSonuc.Image = sonuc;
            lblAltBilgi.Text = $"{k}×{k} Gauss çekirdeği σ = {sigma:F2} için uygulandı — Merkez ağırlığı: %{merkezYuzde:F1}, Köşe ağırlığı: %{koseYuzde:F2} (Mean eşdeğeri: %{esitMeanYuzde:F1}).";
        }

        private static Bitmap TestGoruntusuUret()
        {
            int w = 380, h = 420;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(241, 245, 249));
            using (SolidBrush koyu = new SolidBrush(Color.FromArgb(15, 23, 42)))
                g.FillRectangle(koyu, 30, 30, 145, 145);
            using (SolidBrush mavi = new SolidBrush(Color.FromArgb(2, 132, 199)))
                g.FillEllipse(mavi, 205, 30, 145, 145);

            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++)
                    if ((r + c) % 2 == 0)
                        g.FillRectangle(Brushes.Crimson, 30 + c * 32, 205 + r * 32, 32, 32);

            using Font f1 = new Font("Segoe UI", 24, FontStyle.Bold);
            using Font f2 = new Font("Segoe UI", 22, FontStyle.Bold);
            g.DrawString("GAUSS", f1, Brushes.Black, 210, 225);
            g.DrawString("σ TEST", f2, Brushes.DarkGreen, 210, 275);
            using Pen halka = new Pen(Color.Black, 3);
            g.DrawEllipse(halka, 205, 205, 145, 155);
            return bmp;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            aktifResim?.Dispose();
            pbSonuc?.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
