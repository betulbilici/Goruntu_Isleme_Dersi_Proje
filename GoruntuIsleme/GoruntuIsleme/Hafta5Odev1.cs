using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev1 : Form
    {
        private Bitmap aktifResim;
        private Bitmap temizReferans;
        private bool yukleniyor = false;

        private PictureBox pbOrijinal, pbMean, pbMedian, pbGauss;
        private ModernHapRozet rozetOrijinal, rozetMean, rozetMedian, rozetGauss;
        private ComboBox cmbResimTipi, cmbSablon;
        private Label lblAnalizMetin, lblAltBilgi;

        public Hafta5Odev1()
        {
            Text = "Hafta 5 - Ödev 1 | Mean, Median ve Gauss Filtrelerinin 4 Görüntü Tipinde Karşılaştırılması";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekTipiYukle(0);
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 5 - Ödev 1 | Mean, Median ve Gauss Filtrelerinin Karşılaştırılması (3×3..9×9)",
                "< Hafta 4", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta4Odev1()),
                "Ödev 2 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev2()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 310);

            Label lblKaynak = new Label
            {
                Text = "4 TEST GÖRÜNTÜ TİPİ VE ŞABLON",
                Location = new Point(18, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Kendi Fotoğrafını Seç", true, 265, 36);
            btnFotoSec.Location = new Point(18, 38);
            btnFotoSec.Click += (s, e) => FotoSec();

            ModernHapButon btnUygula = FormGezintiYardimcisi.ModernButonOlustur("Filtreleri Çalıştır", true, 172, 36);
            btnUygula.NormalArkaPlan = FormGezintiYardimcisi.BirincilMavi;
            btnUygula.HoverArkaPlan = Color.FromArgb(2, 132, 199);
            btnUygula.Location = new Point(18, 82);
            btnUygula.Click += (s, e) => FiltreleriCalistir();

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("Sıfırla", false, 86, 36);
            btnSifirla.Location = new Point(197, 82);
            btnSifirla.Click += (s, e) =>
            {
                yukleniyor = true;
                cmbResimTipi.SelectedIndex = 0;
                cmbSablon.SelectedIndex = 0;
                yukleniyor = false;
                OrnekTipiYukle(0);
            };

            Label lblTip = new Label
            {
                Text = "Ödevdeki 4 Zorunlu Görüntü Tipi:",
                Location = new Point(18, 128),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbResimTipi = new ComboBox
            {
                Location = new Point(18, 150),
                Width = 265,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbResimTipi.Items.AddRange(new object[]
            {
                "1. İnsan Yüzü, Saç ve Kirpik (Fotoğraf)",
                "2. Tekrar Eden Çizgiler ve Izgara",
                "3. Manzara Görüntüsü (Fotoğraf)",
                "4. Tuz-Biber Gürültülü Fotoğraf"
            });
            cmbResimTipi.SelectedIndex = 0;
            cmbResimTipi.SelectedIndexChanged += (s, e) =>
            {
                if (!yukleniyor) OrnekTipiYukle(cmbResimTipi.SelectedIndex);
            };

            Label lblSablon = new Label
            {
                Text = "Şablon (Matris) Boyutu:",
                Location = new Point(18, 186),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9f),
                ForeColor = FormGezintiYardimcisi.AcikYazi
            };

            cmbSablon = new ComboBox
            {
                Location = new Point(18, 208),
                Width = 265,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f)
            };
            cmbSablon.Items.AddRange(new object[]
            {
                "3×3 Matris (İnce Detay Koruma)",
                "5×5 Matris (Dengeli Yumuşatma)",
                "7×7 Matris (Güçlü Bulanıklaştırma)",
                "9×9 Matris (Geniş Komşuluk Etkisi)"
            });
            cmbSablon.SelectedIndex = 0;
            cmbSablon.SelectedIndexChanged += (s, e) =>
            {
                if (!yukleniyor) FiltreleriCalistir();
            };

            ModernKartPanel kartAnaliz = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(18, 248), new Size(265, 410), out lblAnalizMetin);
            lblAnalizMetin.Font = new Font("Segoe UI", 8.6f);

            pnlSag.Controls.AddRange(new Control[]
            {
                lblKaynak, btnFotoSec, btnUygula, btnSifirla,
                lblTip, cmbResimTipi, lblSablon, cmbSablon, kartAnaliz
            });

            rozetOrijinal = new ModernHapRozet();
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
                tbl, 0, 0, "1. Giriş Görüntüsü", null, null, rozetOrijinal);
            pbMean = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 0, "2. Mean (Ortalama) Filtresi", null, null, rozetMean);
            pbMedian = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 1, "3. Median (Ortanca) Filtresi", null, null, rozetMedian);
            pbGauss = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 1, "4. Gauss (Ağırlıklı) Filtresi", null, null, rozetGauss);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "4 zorunlu görüntü tipi ve 3×3..9×9 şablon boyutlarında Mean, Median ve Gauss karşılaştırması.",
                out lblAltBilgi);
            tbl.Controls.Add(altSerit, 0, 2);
            tbl.SetColumnSpan(altSerit, 2);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private void FotoSec()
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("Karşılaştırma İçin Fotoğraf Seçin");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            Bitmap sinirli = BitmapYardimcisi.BoyutSinirla(ham, 420);
            aktifResim?.Dispose();
            temizReferans?.Dispose();
            aktifResim = Format24Hazirla(sinirli);
            temizReferans = new Bitmap(aktifResim);
            sinirli.Dispose();

            pbOrijinal.Image = aktifResim;
            rozetOrijinal.MetinGuncelle($"{aktifResim.Width}×{aktifResim.Height}");
            FiltreleriCalistir(ozelFotoMu: true);
        }

        private void OrnekTipiYukle(int tip)
        {
            aktifResim?.Dispose();
            temizReferans?.Dispose();

            OrnekResimVeReferansUret(tip, out aktifResim, out temizReferans);
            pbOrijinal.Image = aktifResim;
            rozetOrijinal.MetinGuncelle($"{aktifResim.Width}×{aktifResim.Height}");
            FiltreleriCalistir();
        }

        private int SeciliSablonBoyutu()
        {
            return cmbSablon.SelectedIndex switch
            {
                0 => 3,
                1 => 5,
                2 => 7,
                _ => 9
            };
        }

        private void FiltreleriCalistir(bool ozelFotoMu = false)
        {
            if (aktifResim == null) return;
            int k = SeciliSablonBoyutu();
            string kEtiket = $"{k}×{k}";
            double sigma = k / 3.0;

            Stopwatch sw = Stopwatch.StartNew();
            Bitmap meanImg = MeanFiltresiUygula(aktifResim, k);
            sw.Stop();
            long meanMs = sw.ElapsedMilliseconds;

            sw.Restart();
            Bitmap medianImg = MedianFiltresiUygula(aktifResim, k);
            sw.Stop();
            long medianMs = sw.ElapsedMilliseconds;

            sw.Restart();
            Bitmap gaussImg = GaussFiltresiUygula(aktifResim, k, sigma);
            sw.Stop();
            long gaussMs = sw.ElapsedMilliseconds;

            pbMean.Image?.Dispose();
            pbMedian.Image?.Dispose();
            pbGauss.Image?.Dispose();

            pbMean.Image = meanImg;
            pbMedian.Image = medianImg;
            pbGauss.Image = gaussImg;

            Bitmap refBmp = temizReferans ?? aktifResim;
            double psnrMean = HesaplaPSNR(refBmp, meanImg);
            double psnrMedian = HesaplaPSNR(refBmp, medianImg);
            double psnrGauss = HesaplaPSNR(refBmp, gaussImg);

            rozetMean.MetinGuncelle($"{kEtiket} • {psnrMean:F1} dB");
            rozetMedian.MetinGuncelle($"{kEtiket} • {psnrMedian:F1} dB");
            rozetGauss.MetinGuncelle($"{kEtiket} • {psnrGauss:F1} dB");

            string enIyiAd = "Gauss";
            double enIyiPsnr = psnrGauss;
            if (psnrMedian > enIyiPsnr) { enIyiPsnr = psnrMedian; enIyiAd = "Median"; }
            if (psnrMean > enIyiPsnr) { enIyiPsnr = psnrMean; enIyiAd = "Mean"; }

            int tip = ozelFotoMu ? -1 : cmbResimTipi.SelectedIndex;
            string dinamikYorum = DinamikYorumUret(tip, k, enIyiAd, enIyiPsnr);

            lblAnalizMetin.Text =
                $"KARŞILAŞTIRMA ({kEtiket} | σ={sigma:F2})\n" +
                $"• Mean   : {meanMs} ms | PSNR: {psnrMean:F2} dB\n" +
                $"• Median : {medianMs} ms | PSNR: {psnrMedian:F2} dB\n" +
                $"• Gauss  : {gaussMs} ms | PSNR: {psnrGauss:F2} dB\n" +
                $"• En Yüksek Sadakat: {enIyiAd} ({enIyiPsnr:F2} dB)\n\n" +
                $"AKTİF GÖRÜNTÜ YORUMU:\n{dinamikYorum}";

            lblAltBilgi.Text = $"[{kEtiket}] En başarılı filtre: {enIyiAd} ({enIyiPsnr:F2} dB) — Süreler: Mean {meanMs} ms, Median {medianMs} ms, Gauss {gaussMs} ms.";
        }

        private static string DinamikYorumUret(int tip, int k, string enIyiAd, double enIyiPsnr)
        {
            string matrisNotu = k <= 3
                ? "3×3 şablonda mikro dokular (kirpik, saç teli, ince çizgiler) korunur."
                : k == 5
                    ? "5×5 şablonda gürültü bastırma ile kenar netliği dengelenir."
                    : $"{k}×{k} geniş şablonda ince yapılar komşularla karışarak silikleşir ve Median sıralama maliyeti artar.";

            string tipNotu = tip switch
            {
                0 => "• Yüz, saç ve kirpik fotoğrafında Gauss merkez ağırlıklı yapısıyla kirpik/saç geçişlerini en doğal koruyan filtredir (3×3 Gauss ideal).\n• Mean keskin saç sınırlarını bulandırır; büyük Median ise ince kirpik tellerini bloklaştırarak yok eder.",
                1 => "• Tekrar eden ince çizgi ve ızgaralarda 3×3 Gauss çizgi kontrastını korur.\n• Şablon boyutu çizgi aralığını aştığında (7×7, 9×9) Mean çizgileri griye bulandırır, Median ise ince çizgi hatlarını tamamen silebilir.",
                2 => "• Manzara fotoğrafında ufuk çizgisi ve ağaç/dağ geçişlerinde Gauss (3×3 veya 5×5) halesiz yumuşatma sağlar.\n• Mean geniş gökyüzü-dağ sınırında kenar yayılması (blurring) oluşturur.",
                3 => "• Tuz-biber (impuls) gürültüsünde açık ara kazanan Median filtresidir (temiz referansa göre en yüksek PSNR).\n• Mean ve Gauss uç (0/255) pikselleri komşulara dağıtarak gri lekeler bırakırken Median gürültüyü komşu medyanıyla tam temizler.",
                _ => $"• Yüklenen özel fotoğrafta {k}×{k} şablon için en yüksek yapısal benzerliği {enIyiAd} ({enIyiPsnr:F2} dB) sağladı."
            };

            return $"{tipNotu}\n\nMATRİS BOYUTU ETKİSİ:\n• {matrisNotu}";
        }

        private static Bitmap Format24Hazirla(Bitmap kaynak)
        {
            Bitmap bmp = new Bitmap(kaynak.Width, kaynak.Height, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.DrawImage(kaynak, 0, 0, kaynak.Width, kaynak.Height);
            return bmp;
        }

        private static void OrnekResimVeReferansUret(int tip, out Bitmap giris, out Bitmap referans)
        {
            if (tip == 0)
            {
                // 1. İnsan Yüzü, Saç ve Kirpik (Gerçek Fotoğraf: Lena / Kişi Önplan)
                using Bitmap yuklenen = BitmapYardimcisi.OrnekGorselYukle("lena_rgb.jpg")
                                     ?? BitmapYardimcisi.OrnekGorselYukle("kisi_onplan.jpg");
                if (yuklenen != null)
                {
                    using Bitmap boy = BitmapYardimcisi.BoyutSinirla(yuklenen, 380);
                    giris = Format24Hazirla(boy);
                    referans = new Bitmap(giris);
                    return;
                }
            }
            else if (tip == 2)
            {
                // 3. Manzara Görüntüsü (Gerçek Fotoğraf)
                using Bitmap yuklenen = BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");
                if (yuklenen != null)
                {
                    using Bitmap boy = BitmapYardimcisi.BoyutSinirla(yuklenen, 380);
                    giris = Format24Hazirla(boy);
                    referans = new Bitmap(giris);
                    return;
                }
            }
            else if (tip == 3)
            {
                // 4. Tuz-Biber Gürültülü Gerçek Fotoğraf (Temiz Referans ile PSNR ölçümü!)
                using Bitmap temizKaynak = BitmapYardimcisi.OrnekGorselYukle("lena_rgb.jpg")
                                        ?? BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");
                Bitmap temiz;
                if (temizKaynak != null)
                {
                    using Bitmap boy = BitmapYardimcisi.BoyutSinirla(temizKaynak, 360);
                    temiz = Format24Hazirla(boy);
                }
                else
                {
                    temiz = YedekSahneUret();
                }

                referans = new Bitmap(temiz);
                giris = TuzBiberGurultusuEkle(temiz, oran: 0.085);
                temiz.Dispose();
                return;
            }

            // 2. Tekrar Eden Çizgiler ve Izgara Deseni (veya yedek)
            int w = 360, h = 270;
            Bitmap cizgili = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(cizgili))
            {
                g.SmoothingMode = SmoothingMode.None;
                g.Clear(Color.White);

                // Sık dikey çizgiler (sol yarı)
                using Pen koyuKalem = new Pen(Color.FromArgb(15, 23, 42), 2);
                for (int x = 10; x < w / 2 - 8; x += 6)
                    g.DrawLine(koyuKalem, x, 14, x, h / 2 - 10);

                // İnce 1px ve 3px tekrarlayan yatay çizgiler (sağ üst)
                using Pen maviInce = new Pen(Color.FromArgb(2, 132, 199), 1);
                using Pen kirmiziOrta = new Pen(Color.FromArgb(220, 38, 38), 2);
                for (int y = 16; y < h / 2 - 10; y += 5)
                    g.DrawLine((y % 10 == 1) ? kirmiziOrta : maviInce, w / 2 + 8, y, w - 14, y);

                // Çapraz ızgara ve satranç dokusu (alt yarı)
                g.SmoothingMode = SmoothingMode.AntiAlias;
                for (int x = 14; x < w / 2 - 10; x += 8)
                    g.DrawLine(Pens.DarkSlateBlue, x, h / 2 + 8, x + 45, h - 16);
                for (int y = h / 2 + 10; y < h - 14; y += 8)
                    g.DrawLine(Pens.Crimson, 14, y, w / 2 - 10, y);

                for (int r = 0; r < 11; r++)
                    for (int c = 0; c < 18; c++)
                        if ((r + c) % 2 == 0)
                            g.FillRectangle(Brushes.Black, w / 2 + 10 + c * 9, h / 2 + 12 + r * 10, 9, 10);
            }

            giris = cizgili;
            referans = new Bitmap(cizgili);
        }

        private static Bitmap YedekSahneUret()
        {
            Bitmap bmp = new Bitmap(360, 260, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.FromArgb(65, 105, 150));
            g.FillEllipse(Brushes.Gold, 40, 45, 110, 110);
            g.FillRectangle(Brushes.Coral, 185, 55, 135, 130);
            return bmp;
        }

        private static Bitmap TuzBiberGurultusuEkle(Bitmap temiz, double oran)
        {
            int w = temiz.Width, h = temiz.Height;
            Bitmap gurultulu = Format24Hazirla(temiz);
            BitmapData data = gurultulu.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int stride = data.Stride;
            byte[] buf = new byte[stride * h];
            Marshal.Copy(data.Scan0, buf, 0, buf.Length);

            Random rnd = new Random(42);
            int adet = (int)(w * h * oran);
            for (int i = 0; i < adet; i++)
            {
                int x = rnd.Next(w);
                int y = rnd.Next(h);
                byte val = rnd.Next(2) == 0 ? (byte)255 : (byte)0;
                int idx = y * stride + x * 3;
                buf[idx] = val;
                buf[idx + 1] = val;
                buf[idx + 2] = val;
            }

            Marshal.Copy(buf, 0, data.Scan0, buf.Length);
            gurultulu.UnlockBits(data);
            return gurultulu;
        }

        private static Bitmap MeanFiltresiUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] srcBytes = new byte[stride * h];
            byte[] dstBytes = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, srcBytes, 0, srcBytes.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int sumB = 0, sumG = 0, sumR = 0, count = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Clamp(y + ky, 0, h - 1);
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Clamp(x + kx, 0, w - 1);
                            int idx = rowOffset + nx * 3;
                            sumB += srcBytes[idx];
                            sumG += srcBytes[idx + 1];
                            sumR += srcBytes[idx + 2];
                            count++;
                        }
                    }
                    int dstIdx = y * stride + x * 3;
                    dstBytes[dstIdx] = (byte)(sumB / count);
                    dstBytes[dstIdx + 1] = (byte)(sumG / count);
                    dstBytes[dstIdx + 2] = (byte)(sumR / count);
                }
            }

            Marshal.Copy(dstBytes, 0, dstData.Scan0, dstBytes.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private static Bitmap MedianFiltresiUygula(Bitmap kaynak, int k)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            int pencereBoyutu = k * k;
            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] srcBytes = new byte[stride * h];
            byte[] dstBytes = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, srcBytes, 0, srcBytes.Length);

            byte[] listB = new byte[pencereBoyutu];
            byte[] listG = new byte[pencereBoyutu];
            byte[] listR = new byte[pencereBoyutu];
            int mid = pencereBoyutu / 2;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int n = 0;
                    for (int ky = -r; ky <= r; ky++)
                    {
                        int ny = Math.Clamp(y + ky, 0, h - 1);
                        int rowOffset = ny * stride;
                        for (int kx = -r; kx <= r; kx++)
                        {
                            int nx = Math.Clamp(x + kx, 0, w - 1);
                            int idx = rowOffset + nx * 3;
                            listB[n] = srcBytes[idx];
                            listG[n] = srcBytes[idx + 1];
                            listR[n] = srcBytes[idx + 2];
                            n++;
                        }
                    }
                    Array.Sort(listB);
                    Array.Sort(listG);
                    Array.Sort(listR);

                    int dstIdx = y * stride + x * 3;
                    dstBytes[dstIdx] = listB[mid];
                    dstBytes[dstIdx + 1] = listG[mid];
                    dstBytes[dstIdx + 2] = listR[mid];
                }
            }

            Marshal.Copy(dstBytes, 0, dstData.Scan0, dstBytes.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private static Bitmap GaussFiltresiUygula(Bitmap kaynak, int k, double sigma)
        {
            int w = kaynak.Width, h = kaynak.Height, r = k / 2;
            double[,] kernel = new double[k, k];
            double toplamAgirlik = 0;

            for (int ky = -r; ky <= r; ky++)
            {
                for (int kx = -r; kx <= r; kx++)
                {
                    double deger = Math.Exp(-(kx * kx + ky * ky) / (2.0 * sigma * sigma));
                    kernel[ky + r, kx + r] = deger;
                    toplamAgirlik += deger;
                }
            }

            Bitmap sonuc = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonuc.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            byte[] srcBytes = new byte[stride * h];
            byte[] dstBytes = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, srcBytes, 0, srcBytes.Length);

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
                            sumB += srcBytes[idx] * wgt;
                            sumG += srcBytes[idx + 1] * wgt;
                            sumR += srcBytes[idx + 2] * wgt;
                        }
                    }
                    int dstIdx = y * stride + x * 3;
                    dstBytes[dstIdx] = (byte)Math.Clamp((int)Math.Round(sumB / toplamAgirlik), 0, 255);
                    dstBytes[dstIdx + 1] = (byte)Math.Clamp((int)Math.Round(sumG / toplamAgirlik), 0, 255);
                    dstBytes[dstIdx + 2] = (byte)Math.Clamp((int)Math.Round(sumR / toplamAgirlik), 0, 255);
                }
            }

            Marshal.Copy(dstBytes, 0, dstData.Scan0, dstBytes.Length);
            kaynak.UnlockBits(srcData);
            sonuc.UnlockBits(dstData);
            return sonuc;
        }

        private static double HesaplaPSNR(Bitmap referans, Bitmap islenmis)
        {
            int w = Math.Min(referans.Width, islenmis.Width);
            int h = Math.Min(referans.Height, islenmis.Height);

            BitmapData d1 = referans.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData d2 = islenmis.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            byte[] b1 = new byte[d1.Stride * h];
            byte[] b2 = new byte[d2.Stride * h];
            Marshal.Copy(d1.Scan0, b1, 0, b1.Length);
            Marshal.Copy(d2.Scan0, b2, 0, b2.Length);

            referans.UnlockBits(d1);
            islenmis.UnlockBits(d2);

            double mse = 0;
            long ornekSayisi = 0;
            for (int y = 0; y < h; y++)
            {
                int r1 = y * d1.Stride;
                int r2 = y * d2.Stride;
                for (int x = 0; x < w; x++)
                {
                    int db = b1[r1 + x * 3] - b2[r2 + x * 3];
                    int dg = b1[r1 + x * 3 + 1] - b2[r2 + x * 3 + 1];
                    int dr = b1[r1 + x * 3 + 2] - b2[r2 + x * 3 + 2];
                    mse += (dr * dr + dg * dg + db * db) / 3.0;
                    ornekSayisi++;
                }
            }

            if (ornekSayisi == 0) return 0;
            mse /= ornekSayisi;
            if (mse < 1e-6) return 99.0;
            return 10.0 * Math.Log10((255.0 * 255.0) / mse);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            aktifResim?.Dispose();
            temizReferans?.Dispose();
            pbMean?.Image?.Dispose();
            pbMedian?.Image?.Dispose();
            pbGauss?.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
