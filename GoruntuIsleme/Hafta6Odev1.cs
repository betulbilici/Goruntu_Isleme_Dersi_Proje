using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev1 : Form
    {
        private Bitmap aktifResim;
        private bool hazir = false;

        private PictureBox pbOrijinal, pbMean, pbMedian, pbGauss;
        private ModernHapRozet rozetBoyut, rozetMean, rozetMedian, rozetGauss;
        private ComboBox cmbOrnek, cmbSablon;
        private ModernSurgu trkKatsayi;
        private CheckBox chkKenarGoster;
        private Label lblKatsayi, lblAnalizMetin, lblAltBilgi;

        public Hafta6Odev1()
        {
            Text = "Hafta 6 - Ödev 1 | Mean, Median ve Gauss Bulanıklaştırma ile Kenar Görüntüsü Netleştirme";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekSec(0);
            hazir = true;
            NetlestirVeKarsilastir();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 6 - Ödev 1 | Mean, Median ve Gauss Tabanlı Kenar Görüntüsüyle Netleştirme (Unsharp)",
                "< Hafta 5", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev8()),
                "Ödev 2 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev2()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 310);

            Label lblBaslik = new Label
            {
                Text = "UNSHARP MASKING PARAMETRELERİ",
                Location = new Point(18, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Fotoğraf Seç", true, 168, 36);
            btnFotoSec.Location = new Point(18, 38);
            btnFotoSec.Click += (s, e) => FotoSec();

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("Sıfırla", false, 92, 36);
            btnSifirla.Location = new Point(191, 38);
            btnSifirla.Click += (s, e) =>
            {
                hazir = false;
                cmbOrnek.SelectedIndex = 0;
                cmbSablon.SelectedIndex = 0;
                trkKatsayi.Value = 15;
                chkKenarGoster.Checked = false;
                OrnekSec(0);
                hazir = true;
                NetlestirVeKarsilastir();
            };

            Label lblOrnek = new Label
            {
                Text = "Örnek Bulanık Görüntü:",
                Location = new Point(18, 84),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbOrnek = new ComboBox
            {
                Location = new Point(18, 104),
                Width = 265,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbOrnek.Items.AddRange(new object[]
            {
                "1. Hafif Bulanık Portre (Lena)",
                "2. Hafif Bulanık Manzara",
                "3. Geometrik & Yazı Test Sahnesi"
            });
            cmbOrnek.SelectedIndex = 0;
            cmbOrnek.SelectedIndexChanged += (s, e) =>
            {
                if (!hazir) return;
                OrnekSec(cmbOrnek.SelectedIndex);
                NetlestirVeKarsilastir();
            };

            Label lblSablon = new Label
            {
                Text = "Bulanıklaştırma Şablonu:",
                Location = new Point(18, 140),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbSablon = new ComboBox
            {
                Location = new Point(18, 160),
                Width = 265,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbSablon.Items.AddRange(new object[]
            {
                "3×3 Matris",
                "5×5 Matris",
                "7×7 Matris"
            });
            cmbSablon.SelectedIndex = 0;
            cmbSablon.SelectedIndexChanged += (s, e) =>
            {
                if (hazir) NetlestirVeKarsilastir();
            };

            lblKatsayi = new Label
            {
                Text = "Netleştirme Ağırlığı (k): 1.50",
                Location = new Point(18, 198),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };

            trkKatsayi = new ModernSurgu
            {
                Location = new Point(18, 220),
                Width = 265,
                Minimum = 2,
                Maximum = 25,
                Value = 15
            };
            trkKatsayi.Scroll += (s, e) =>
            {
                if (hazir) NetlestirVeKarsilastir();
            };

            chkKenarGoster = new CheckBox
            {
                Text = "Sadece Kenar Görüntüsünü Göster",
                Location = new Point(18, 254),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            chkKenarGoster.CheckedChanged += (s, e) =>
            {
                if (hazir) NetlestirVeKarsilastir();
            };

            ModernKartPanel kartAnaliz = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(18, 286), new Size(265, 370), out lblAnalizMetin);
            lblAnalizMetin.Font = new Font("Segoe UI", 8.7f);

            pnlSag.Controls.AddRange(new Control[]
            {
                lblBaslik, btnFotoSec, btnSifirla, lblOrnek, cmbOrnek,
                lblSablon, cmbSablon, lblKatsayi, trkKatsayi, chkKenarGoster, kartAnaliz
            });

            rozetBoyut = new ModernHapRozet();
            rozetMean = new ModernHapRozet();
            rozetMedian = new ModernHapRozet();
            rozetGauss = new ModernHapRozet();

            TableLayoutPanel tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 3,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 44f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 44f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 12f));

            pbOrijinal = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 0, "1. Giriş Görüntüsü", null, null, rozetBoyut);
            pbMean = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 0, "2. Mean Tabanlı Netleştirme", null, null, rozetMean);
            pbMedian = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 1, "3. Median Tabanlı Netleştirme", null, null, rozetMedian);
            pbGauss = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 1, "4. Gauss Tabanlı Netleştirme", null, null, rozetGauss);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Formül: f_net = f_orijinal + k · (f_orijinal − f_bulanık)",
                out lblAltBilgi);
            tbl.Controls.Add(altSerit, 0, 2);
            tbl.SetColumnSpan(altSerit, 2);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private void FotoSec()
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("Netleştirilecek Fotoğrafı Seçin");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            using Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(ham, 420);
            aktifResim?.Dispose();
            aktifResim = Format24(sinirli);
            pbOrijinal.Image = aktifResim;
            rozetBoyut.MetinGuncelle($"{aktifResim.Width}×{aktifResim.Height}");
            NetlestirVeKarsilastir();
        }

        private void OrnekSec(int index)
        {
            aktifResim?.Dispose();
            Bitmap kaynak = null;
            if (index == 0)
                kaynak = BitmapYardimcisi.OrnekGorselYukle("lena_rgb.jpg") ?? BitmapYardimcisi.OrnekGorselYukle("kisi_onplan.jpg");
            else if (index == 1)
                kaynak = BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");

            if (kaynak != null)
            {
                using (kaynak)
                using (Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(kaynak, 390))
                using (Bitmap f24 = Format24(sinirli))
                {
                    // Netleştirme farkını açıkça gözlemlemek için girişi hafif 3x3 yumuşat
                    aktifResim = MeanBulanikUygula(f24, 3);
                }
            }
            else
            {
                aktifResim = HafifBulanikTestResmiUret();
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

        private void NetlestirVeKarsilastir()
        {
            if (aktifResim == null) return;

            double kAgirlik = trkKatsayi.Value / 10.0;
            lblKatsayi.Text = $"Netleştirme Ağırlığı (k): {kAgirlik:F2}";
            int sablon = 3 + cmbSablon.SelectedIndex * 2;
            bool sadeceKenar = chkKenarGoster.Checked;

            Stopwatch sw = Stopwatch.StartNew();
            using Bitmap bulanikMean = MeanBulanikUygula(aktifResim, sablon);
            Bitmap netMean = UnsharpMaskUygula(aktifResim, bulanikMean, kAgirlik, sadeceKenar);
            sw.Stop();
            long meanMs = sw.ElapsedMilliseconds;

            sw.Restart();
            using Bitmap bulanikMedian = MedianBulanikUygula(aktifResim, sablon);
            Bitmap netMedian = UnsharpMaskUygula(aktifResim, bulanikMedian, kAgirlik, sadeceKenar);
            sw.Stop();
            long medianMs = sw.ElapsedMilliseconds;

            sw.Restart();
            using Bitmap bulanikGauss = GaussBulanikUygula(aktifResim, sablon);
            Bitmap netGauss = UnsharpMaskUygula(aktifResim, bulanikGauss, kAgirlik, sadeceKenar);
            sw.Stop();
            long gaussMs = sw.ElapsedMilliseconds;

            pbMean.Image?.Dispose();
            pbMedian.Image?.Dispose();
            pbGauss.Image?.Dispose();

            pbMean.Image = netMean;
            pbMedian.Image = netMedian;
            pbGauss.Image = netGauss;

            string modKisa = sadeceKenar ? "Kenar" : $"k={kAgirlik:F1}";
            rozetMean.MetinGuncelle($"Mean • {modKisa} • {meanMs} ms");
            rozetMedian.MetinGuncelle($"Median • {modKisa} • {medianMs} ms");
            rozetGauss.MetinGuncelle($"Gauss • {modKisa} • {gaussMs} ms");

            lblAnalizMetin.Text =
                $"UNSHARP MASKING ANALİZİ ({sablon}×{sablon})\n" +
                $"• Formül : Orijinal + {kAgirlik:F2} × (Orijinal − Bulanık)\n" +
                $"• Mean   : {meanMs} ms\n" +
                $"• Median : {medianMs} ms\n" +
                $"• Gauss  : {gaussMs} ms\n\n" +
                "YÖNTEM KARŞILAŞTIRMASI:\n" +
                "• Mean Tabanlı: Eşit ağırlıklı kutu ortalaması kullandığı için yüksek kontrastlı kenarlarda parlak hale (overshoot/halo) oluşturabilir.\n" +
                "• Median Tabanlı: Dürtü/tuz-biber gürültüsünü kenar sanıp güçlendirmez; gürültülü görüntülerde en temiz keskinleştirmeyi üretir.\n" +
                "• Gauss Tabanlı: Merkez ağırlıklı çan eğrisi sayesinde halesiz, en doğal ve dengeli netleştirmeyi sağlar.";

            lblAltBilgi.Text = sadeceKenar
                ? $"Kenar görüntüleri |Orijinal − Bulanık| ({sablon}×{sablon} şablon) Mean, Median ve Gauss için çıkarıldı."
                : $"Netleştirme tamamlandı: Orijinal + {kAgirlik:F2} × (Orijinal − Bulanık) | Şablon: {sablon}×{sablon}.";
        }

        private static Bitmap UnsharpMaskUygula(Bitmap orijinal, Bitmap bulanik, double k, bool sadeceKenar)
        {
            int w = orijinal.Width, h = orijinal.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData oData = orijinal.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData bData = bulanik.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData sData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = oData.Stride;
            byte[] oBytes = new byte[stride * h];
            byte[] bBytes = new byte[stride * h];
            byte[] sBytes = new byte[stride * h];

            Marshal.Copy(oData.Scan0, oBytes, 0, oBytes.Length);
            Marshal.Copy(bData.Scan0, bBytes, 0, bBytes.Length);

            for (int i = 0; i < oBytes.Length; i++)
            {
                int kenar = oBytes[i] - bBytes[i];
                if (sadeceKenar)
                {
                    sBytes[i] = (byte)Math.Min(255, (int)(Math.Abs(kenar) * 2.5));
                }
                else
                {
                    double net = oBytes[i] + k * kenar;
                    sBytes[i] = (byte)Math.Clamp((int)Math.Round(net), 0, 255);
                }
            }

            Marshal.Copy(sBytes, 0, sData.Scan0, sBytes.Length);
            orijinal.UnlockBits(oData);
            bulanik.UnlockBits(bData);
            sonuc.UnlockBits(sData);
            return sonuc;
        }

        private static Bitmap MeanBulanikUygula(Bitmap kaynak, int k)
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

        private static Bitmap MedianBulanikUygula(Bitmap kaynak, int k)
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

        private static Bitmap GaussBulanikUygula(Bitmap kaynak, int k)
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

        private static Bitmap HafifBulanikTestResmiUret()
        {
            int w = 360, h = 240;
            using Bitmap keskin = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(keskin))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(241, 245, 249));
                using (SolidBrush mavi = new SolidBrush(Color.FromArgb(30, 58, 138)))
                    g.FillRectangle(mavi, 25, 30, 135, 110);
                using (SolidBrush turuncu = new SolidBrush(Color.FromArgb(234, 88, 12)))
                    g.FillEllipse(turuncu, 195, 30, 130, 130);
                using Font f = new Font("Segoe UI", 18, FontStyle.Bold);
                g.DrawString("NETLEŞTİRME", f, Brushes.Black, 90, 175);
                using Pen cizgi = new Pen(Color.DarkGreen, 2);
                for (int i = 0; i < 6; i++)
                    g.DrawLine(cizgi, 35, 50 + i * 14, 145, 50 + i * 14);
            }
            return MeanBulanikUygula(keskin, 3);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            aktifResim?.Dispose();
            pbMean?.Image?.Dispose();
            pbMedian?.Image?.Dispose();
            pbGauss?.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
