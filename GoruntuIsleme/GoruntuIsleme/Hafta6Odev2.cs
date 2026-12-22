using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev2 : Form
    {
        private Bitmap kaynakHamResim;
        private bool hazir = false;

        private PictureBox pbGiris, pbAsama1, pbAsama2, pbAsama3;
        private ModernHapRozet rozetGiris, rozetAsama1, rozetAsama2, rozetAsama3;
        private ComboBox cmbSablonSet, cmbYontem, cmbGirisBulaniklik;
        private ModernSurgu trkKatsayi;
        private Label lblKatsayi, lblAnalizMetin, lblAltBilgi;

        public Hafta6Odev2()
        {
            Text = "Hafta 6 - Ödev 2 | Matris Boyutunu Kademeli Büyüterek Bulanık Resimleri Netleştirme";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            VarsayilanResimYukle();
            hazir = true;
            KademeliNetlestir();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 6 - Ödev 2 | Matris Boyutunu Kademeli Büyüterek (3×3 → 5×5 → 7×7 / 9×9) Netleştirme",
                "< Ödev 1", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev1()),
                "Ödev 3 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev3()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 310);

            Label lblBaslik = new Label
            {
                Text = "KADEMELİ MATRİS BOYUTU AYARLARI",
                Location = new Point(18, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Bulanık Fotoğraf Seç", true, 168, 36);
            btnFotoSec.Location = new Point(18, 38);
            btnFotoSec.Click += (s, e) => FotoSec();

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("Sıfırla", false, 92, 36);
            btnSifirla.Location = new Point(191, 38);
            btnSifirla.Click += (s, e) =>
            {
                hazir = false;
                cmbSablonSet.SelectedIndex = 0;
                cmbYontem.SelectedIndex = 0;
                cmbGirisBulaniklik.SelectedIndex = 0;
                trkKatsayi.Value = 15;
                VarsayilanResimYukle();
                hazir = true;
                KademeliNetlestir();
            };

            Label lblSet = new Label
            {
                Text = "Kademeli Matris Boyutu Serisi:",
                Location = new Point(18, 84),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbSablonSet = new ComboBox
            {
                Location = new Point(18, 104),
                Width = 265,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbSablonSet.Items.AddRange(new object[]
            {
                "Seri 1: 3×3 → 5×5 → 7×7 Matris",
                "Seri 2: 5×5 → 7×7 → 9×9 Matris"
            });
            cmbSablonSet.SelectedIndex = 0;
            cmbSablonSet.SelectedIndexChanged += AyarDegisti;

            Label lblYontem = new Label
            {
                Text = "Kenar Çıkarma Referans Filtresi:",
                Location = new Point(18, 140),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbYontem = new ComboBox
            {
                Location = new Point(18, 160),
                Width = 265,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbYontem.Items.AddRange(new object[]
            {
                "Gauss Tabanlı Netleştirme",
                "Mean Tabanlı Netleştirme"
            });
            cmbYontem.SelectedIndex = 0;
            cmbYontem.SelectedIndexChanged += AyarDegisti;

            Label lblGirisMod = new Label
            {
                Text = "Giriş Bulanıklık Seviyesi:",
                Location = new Point(18, 196),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbGirisBulaniklik = new ComboBox
            {
                Location = new Point(18, 216),
                Width = 265,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbGirisBulaniklik.Items.AddRange(new object[]
            {
                "Orta Bulanık Giriş (5×5 Gauss)",
                "Yüksek Bulanık Giriş (7×7 Gauss)",
                "Ham Resim (Ek Bulanıklık Yok)"
            });
            cmbGirisBulaniklik.SelectedIndex = 0;
            cmbGirisBulaniklik.SelectedIndexChanged += AyarDegisti;

            lblKatsayi = new Label
            {
                Text = "Netleştirme Gücü (k): 1.50",
                Location = new Point(18, 254),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };

            trkKatsayi = new ModernSurgu
            {
                Location = new Point(18, 276),
                Width = 265,
                Minimum = 4,
                Maximum = 28,
                Value = 15
            };
            trkKatsayi.Scroll += AyarDegisti;

            ModernKartPanel kartAnaliz = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(18, 314), new Size(265, 345), out lblAnalizMetin);
            lblAnalizMetin.Font = new Font("Segoe UI", 8.7f);

            pnlSag.Controls.AddRange(new Control[]
            {
                lblBaslik, btnFotoSec, btnSifirla, lblSet, cmbSablonSet,
                lblYontem, cmbYontem, lblGirisMod, cmbGirisBulaniklik,
                lblKatsayi, trkKatsayi, kartAnaliz
            });

            rozetGiris = new ModernHapRozet();
            rozetAsama1 = new ModernHapRozet();
            rozetAsama2 = new ModernHapRozet();
            rozetAsama3 = new ModernHapRozet();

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

            pbGiris = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 0, "1. Bulanık Giriş Görüntüsü", null, null, rozetGiris);
            pbAsama1 = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 0, "2. 1. Kademe Netleştirme (Küçük Matris)", null, null, rozetAsama1);
            pbAsama2 = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 1, "3. 2. Kademe Netleştirme (Orta Matris)", null, null, rozetAsama2);
            pbAsama3 = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 1, "4. 3. Kademe Netleştirme (Büyük Matris)", null, null, rozetAsama3);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Matris boyutu büyüdükçe daha geniş frekans bandındaki bulanık kenarlar geri kazanılır.",
                out lblAltBilgi);
            tbl.Controls.Add(altSerit, 0, 2);
            tbl.SetColumnSpan(altSerit, 2);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private void VarsayilanResimYukle()
        {
            kaynakHamResim?.Dispose();
            using Bitmap yuklenen = BitmapYardimcisi.OrnekGorselYukle("lena_rgb.jpg")
                                 ?? BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");
            if (yuklenen != null)
            {
                using Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(yuklenen, 390);
                kaynakHamResim = Format24(sinirli);
            }
            else
            {
                kaynakHamResim = VarsayilanSahneUret();
            }
        }

        private void FotoSec()
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("Kademeli Netleştirilecek Fotoğrafı Seçin");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            using Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(ham, 420);
            kaynakHamResim?.Dispose();
            kaynakHamResim = Format24(sinirli);

            // Kullanıcının seçtiği fotoğrafı yapay olarak tekrar bulanıklaştırmamak için "Ham Resim" moduna geç
            hazir = false;
            cmbGirisBulaniklik.SelectedIndex = 2;
            hazir = true;
            KademeliNetlestir();
        }

        private static Bitmap Format24(Bitmap kaynak)
        {
            Bitmap bmp = new Bitmap(kaynak.Width, kaynak.Height, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.DrawImage(kaynak, 0, 0, kaynak.Width, kaynak.Height);
            return bmp;
        }

        private void AyarDegisti(object sender, EventArgs e)
        {
            if (hazir) KademeliNetlestir();
        }

        private void KademeliNetlestir()
        {
            if (kaynakHamResim == null) return;

            double kAgirlik = trkKatsayi.Value / 10.0;
            lblKatsayi.Text = $"Netleştirme Gücü (k): {kAgirlik:F2}";

            int[] sablonlar = cmbSablonSet.SelectedIndex == 0
                ? new[] { 3, 5, 7 }
                : new[] { 5, 7, 9 };

            bool gaussMu = cmbYontem.SelectedIndex == 0;

            Bitmap bulanikGiris = cmbGirisBulaniklik.SelectedIndex switch
            {
                0 => GaussBulanikUygula(kaynakHamResim, 5),
                1 => GaussBulanikUygula(kaynakHamResim, 7),
                _ => new Bitmap(kaynakHamResim)
            };

            pbGiris.Image?.Dispose();
            pbGiris.Image = bulanikGiris;
            rozetGiris.MetinGuncelle($"{bulanikGiris.Width}×{bulanikGiris.Height}");

            Stopwatch sw = Stopwatch.StartNew();
            Bitmap asama1 = TekKademeNetlestir(bulanikGiris, sablonlar[0], kAgirlik, gaussMu);
            sw.Stop();
            long ms1 = sw.ElapsedMilliseconds;

            sw.Restart();
            Bitmap asama2 = TekKademeNetlestir(bulanikGiris, sablonlar[1], kAgirlik, gaussMu);
            sw.Stop();
            long ms2 = sw.ElapsedMilliseconds;

            sw.Restart();
            Bitmap asama3 = TekKademeNetlestir(bulanikGiris, sablonlar[2], kAgirlik, gaussMu);
            sw.Stop();
            long ms3 = sw.ElapsedMilliseconds;

            pbAsama1.Image?.Dispose();
            pbAsama2.Image?.Dispose();
            pbAsama3.Image?.Dispose();

            pbAsama1.Image = asama1;
            pbAsama2.Image = asama2;
            pbAsama3.Image = asama3;

            rozetAsama1.MetinGuncelle($"{sablonlar[0]}×{sablonlar[0]} • {ms1} ms");
            rozetAsama2.MetinGuncelle($"{sablonlar[1]}×{sablonlar[1]} • {ms2} ms");
            rozetAsama3.MetinGuncelle($"{sablonlar[2]}×{sablonlar[2]} • {ms3} ms");

            string seriMetin = $"{sablonlar[0]}×{sablonlar[0]} → {sablonlar[1]}×{sablonlar[1]} → {sablonlar[2]}×{sablonlar[2]}";

            lblAnalizMetin.Text =
                $"KADEMELİ MATRİS ANALİZİ\n" +
                $"• Seri: {seriMetin}\n" +
                $"• 1. Kademe ({sablonlar[0]}×{sablonlar[0]}): {ms1} ms\n" +
                $"• 2. Kademe ({sablonlar[1]}×{sablonlar[1]}): {ms2} ms\n" +
                $"• 3. Kademe ({sablonlar[2]}×{sablonlar[2]}): {ms3} ms\n\n" +
                "GÖZLEM VE SONUÇ:\n" +
                $"• Küçük şablon ({sablonlar[0]}×{sablonlar[0]}) yalnızca dar komşuluktaki yüksek frekanslı ince dokuları keskinleştirir; geniş bulanıklıkta etkisi sınırlı kalır.\n" +
                $"• Matris boyutu {sablonlar[1]}×{sablonlar[1]} ve {sablonlar[2]}×{sablonlar[2]}'a büyüdükçe bulanık yayılmış nesne sınırlarının tamamı kapsanır ve kenar kontrastı çok daha güçlü geri kazanılır.";

            lblAltBilgi.Text = $"Kademeli netleştirme tamamlandı ({seriMetin} | {(gaussMu ? "Gauss" : "Mean")} | k = {kAgirlik:F2}).";
        }

        private static Bitmap TekKademeNetlestir(Bitmap giris, int sablonBoyut, double k, bool gaussMu)
        {
            using Bitmap bulanikRef = gaussMu
                ? GaussBulanikUygula(giris, sablonBoyut)
                : MeanBulanikUygula(giris, sablonBoyut);

            int w = giris.Width, h = giris.Height;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData gData = giris.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData bData = bulanikRef.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData sData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = gData.Stride;
            byte[] gBytes = new byte[stride * h];
            byte[] bBytes = new byte[stride * h];
            byte[] sBytes = new byte[stride * h];

            Marshal.Copy(gData.Scan0, gBytes, 0, gBytes.Length);
            Marshal.Copy(bData.Scan0, bBytes, 0, bBytes.Length);

            for (int i = 0; i < gBytes.Length; i++)
            {
                int kenar = gBytes[i] - bBytes[i];
                double net = gBytes[i] + k * kenar;
                sBytes[i] = (byte)Math.Clamp((int)Math.Round(net), 0, 255);
            }

            Marshal.Copy(sBytes, 0, sData.Scan0, sBytes.Length);
            giris.UnlockBits(gData);
            bulanikRef.UnlockBits(bData);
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

        private static Bitmap GaussBulanikUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            double sigma = k / 2.4;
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

        private static Bitmap VarsayilanSahneUret()
        {
            int w = 360, h = 240;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(241, 245, 249));
            using (SolidBrush koyu = new SolidBrush(Color.FromArgb(15, 23, 42)))
                g.FillRectangle(koyu, 25, 25, 130, 115);
            using (SolidBrush mavi = new SolidBrush(Color.FromArgb(2, 132, 199)))
                g.FillEllipse(mavi, 195, 25, 135, 115);
            using Font f = new Font("Segoe UI", 22, FontStyle.Bold);
            g.DrawString("KADEMELİ", f, Brushes.Crimson, 92, 165);
            using Pen altin = new Pen(Color.Gold, 3);
            for (int i = 0; i < 6; i++)
                g.DrawLine(altin, 38, 42 + i * 16, 142, 42 + i * 16);
            return bmp;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            kaynakHamResim?.Dispose();
            pbGiris?.Image?.Dispose();
            pbAsama1?.Image?.Dispose();
            pbAsama2?.Image?.Dispose();
            pbAsama3?.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
