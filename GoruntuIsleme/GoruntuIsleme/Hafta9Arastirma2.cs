using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Numerics;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    // Hafta 9 - Araştırma 2: HIPR2 Operatörlerinin Programlanması ve Türkçeleştirilmesi
    // (Logarithm Operator, Histogram Equalization, Fourier Transform, Frequency Filter)
    public class Hafta9Arastirma2 : Form
    {
        private PictureBox picPanel1, picPanel2, picPanel3, picPanel4;
        private Label lblBaslik1, lblBaslik2, lblBaslik3, lblBaslik4;
        private ModernHapRozet rozet1, rozet2, rozet3, rozet4;
        private ComboBox cmbOperator, cmbSahne, cmbFrekansFiltre;
        private ModernSurgu trkLogKatsayi, trkKesimD0, trkButterworthN;
        private CheckBox chkRenkliKoru;
        private Label lblLogParam, lblD0Param, lblNParam, lblHiprDoc, lblAltAnaliz;
        private Panel pnlLogAyar, pnlHistAyar, pnlFrekansAyar;

        private Bitmap kaynakResim;
        private bool programatikDegisim;

        public Hafta9Arastirma2()
        {
            Text = "Hafta 9 - Araştırma 2 | HIPR2 Operatörleri (Logaritma, Histogram Eşitleme, Fourier & Frekans Filtresi)";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekSahneYukle(0);

            FormClosed += (s, e) =>
            {
                kaynakResim?.Dispose();
                kaynakResim = null;
                foreach (PictureBox p in new[] { picPanel1, picPanel2, picPanel3, picPanel4 })
                    ResmiAta(p, null);
            };
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 9 - Araştırma 2 | HIPR2 Operatörleri ve Türkçe Dokümantasyon",
                "< Ödev 2", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev2()),
                "Ödev 3 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev3()),
                false,
                "HAFTA 9 • ARAŞTIRMA 2");

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 320);
            int x = 14;
            int w = 278;
            int y = 12;

            Label BaslikEkle(string metin)
            {
                Label lbl = new Label
                {
                    Text = metin,
                    Location = new Point(x, y),
                    Size = new Size(w, 18),
                    Font = new Font("Segoe UI Semibold", 8.6f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
                };
                pnlSag.Controls.Add(lbl);
                y += 22;
                return lbl;
            }

            BaslikEkle("GÖRÜNTÜ KAYNAĞI");

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Fotoğraf Seç", true, w, 34);
            btnFotoSec.Location = new Point(x, y);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);
            y += 40;

            cmbSahne = new ComboBox
            {
                Location = new Point(x, y),
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.8f)
            };
            cmbSahne.Items.AddRange(new object[]
            {
                "Örnek 1: Karanlık / Düşük Kontrast Sahne",
                "Örnek 2: Periyodik Çizgi & Doku Sahnesi",
                "Örnek 3: Geometrik Şekiller ve Kenarlar"
            });
            cmbSahne.SelectedIndex = 0;
            cmbSahne.SelectedIndexChanged += (s, e) =>
            {
                if (!programatikDegisim) OrnekSahneYukle(cmbSahne.SelectedIndex);
            };
            pnlSag.Controls.Add(cmbSahne);
            y += 34;

            BaslikEkle("HIPR2 OPERATÖRÜ SEÇİMİ");

            cmbOperator = new ComboBox
            {
                Location = new Point(x, y),
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            cmbOperator.Items.AddRange(new object[]
            {
                "1. Logarithm Operator (Logaritma)",
                "2. Histogram Equalization (Eşitleme)",
                "3. Fourier Transform (2B FFT)",
                "4. Frequency Filter (Frekans Filtresi)"
            });
            cmbOperator.SelectedIndex = 0;
            cmbOperator.SelectedIndexChanged += (s, e) =>
            {
                PanelGorunurlukGuncelle();
                IslemiCalistir();
            };
            pnlSag.Controls.Add(cmbOperator);
            y += 34;

            // Logaritma Parametre Paneli
            pnlLogAyar = new Panel { Location = new Point(x, y), Size = new Size(w, 60) };
            lblLogParam = new Label
            {
                Text = "Logaritma Kazancı (α): 1,00",
                Location = new Point(0, 0),
                Size = new Size(w, 18),
                Font = new Font("Segoe UI", 8.6f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            trkLogKatsayi = new ModernSurgu
            {
                Location = new Point(0, 22),
                Width = w,
                Minimum = 10,
                Maximum = 200,
                Value = 100
            };
            trkLogKatsayi.Scroll += (s, e) =>
            {
                lblLogParam.Text = $"Logaritma Kazancı (α): {trkLogKatsayi.Value / 100.0:0.00}";
                IslemiCalistir();
            };
            pnlLogAyar.Controls.AddRange(new Control[] { lblLogParam, trkLogKatsayi });
            pnlSag.Controls.Add(pnlLogAyar);

            // Histogram Eşitleme Parametre Paneli
            pnlHistAyar = new Panel { Location = new Point(x, y), Size = new Size(w, 40), Visible = false };
            chkRenkliKoru = new CheckBox
            {
                Text = "Renkli Görüntüde Parlaklık (Y) Kanalını Eşitle",
                Checked = true,
                Location = new Point(0, 6),
                Size = new Size(w, 26),
                Font = new Font("Segoe UI", 8.6f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            chkRenkliKoru.CheckedChanged += (s, e) => IslemiCalistir();
            pnlHistAyar.Controls.Add(chkRenkliKoru);
            pnlSag.Controls.Add(pnlHistAyar);

            // Frekans Filtresi Parametre Paneli
            pnlFrekansAyar = new Panel { Location = new Point(x, y), Size = new Size(w, 145), Visible = false };
            cmbFrekansFiltre = new ComboBox
            {
                Location = new Point(0, 0),
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.6f)
            };
            cmbFrekansFiltre.Items.AddRange(new object[]
            {
                "İdeal Alçak Geçiren (ILPF)",
                "Butterworth Alçak Geçiren (BLPF)",
                "İdeal Yüksek Geçiren (IHPF)",
                "Butterworth Yüksek Geçiren (BHPF)",
                "Bant Geçiren (Bandpass)"
            });
            cmbFrekansFiltre.SelectedIndex = 1;
            cmbFrekansFiltre.SelectedIndexChanged += (s, e) => IslemiCalistir();

            lblD0Param = new Label
            {
                Text = "Kesim Frekansı (D0): 28 px",
                Location = new Point(0, 32),
                Size = new Size(w, 18),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            trkKesimD0 = new ModernSurgu
            {
                Location = new Point(0, 52),
                Width = w,
                Minimum = 6,
                Maximum = 110,
                Value = 28
            };
            trkKesimD0.Scroll += (s, e) =>
            {
                lblD0Param.Text = $"Kesim Frekansı (D0): {trkKesimD0.Value} px";
                IslemiCalistir();
            };

            lblNParam = new Label
            {
                Text = "Butterworth Derecesi (n): 2",
                Location = new Point(0, 86),
                Size = new Size(w, 18),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            trkButterworthN = new ModernSurgu
            {
                Location = new Point(0, 106),
                Width = w,
                Minimum = 1,
                Maximum = 4,
                Value = 2
            };
            trkButterworthN.Scroll += (s, e) =>
            {
                lblNParam.Text = $"Butterworth Derecesi (n): {trkButterworthN.Value}";
                IslemiCalistir();
            };

            pnlFrekansAyar.Controls.AddRange(new Control[]
            {
                cmbFrekansFiltre, lblD0Param, trkKesimD0, lblNParam, trkButterworthN
            });
            pnlSag.Controls.Add(pnlFrekansAyar);

            y += 152;

            BaslikEkle("HIPR2 TÜRKÇE DOKÜMANTASYONU");
            ModernKartPanel kartDoc = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(x, y), new Size(w, 290), out lblHiprDoc);
            lblHiprDoc.Font = new Font("Segoe UI", 8.4f);
            pnlSag.Controls.Add(kartDoc);

            // Orta 2x2 Panel Alanı
            rozet1 = new ModernHapRozet(); rozet1.MetinGuncelle("Giriş");
            rozet2 = new ModernHapRozet(); rozet2.MetinGuncelle("Çıktı");
            rozet3 = new ModernHapRozet(); rozet3.MetinGuncelle("Analiz 1");
            rozet4 = new ModernHapRozet(); rozet4.MetinGuncelle("Analiz 2");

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
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 66f));

            picPanel1 = KartOlustur(tbl, 0, 0, "1. Giriş Görüntüsü", out lblBaslik1, rozet1);
            picPanel2 = KartOlustur(tbl, 1, 0, "2. İşlenmiş Çıktı", out lblBaslik2, rozet2);
            picPanel3 = KartOlustur(tbl, 0, 1, "3. Analiz / Spektrum", out lblBaslik3, rozet3);
            picPanel4 = KartOlustur(tbl, 1, 1, "4. İkinci Görünüm", out lblBaslik4, rozet4);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "HIPR2 operatörü hazır.", out lblAltAnaliz, "HIPR2");
            tbl.Controls.Add(altSerit, 0, 2);
            tbl.SetColumnSpan(altSerit, 2);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private static PictureBox KartOlustur(
            TableLayoutPanel tablo,
            int sutun,
            int satir,
            string baslik,
            out Label baslikLabel,
            ModernHapRozet sagRozet)
        {
            PictureBox pb = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tablo, sutun, satir, baslik, null, null, sagRozet);
            Control kart = pb.Parent;
            baslikLabel = null;
            foreach (Control c in kart.Controls)
            {
                if (c is Panel pnlUst)
                {
                    foreach (Control ic in pnlUst.Controls)
                    {
                        if (ic is Label lbl)
                        {
                            baslikLabel = lbl;
                            break;
                        }
                    }
                }
            }
            return pb;
        }

        private void PanelGorunurlukGuncelle()
        {
            int mod = cmbOperator.SelectedIndex;
            pnlLogAyar.Visible = mod == 0;
            pnlHistAyar.Visible = mod == 1;
            pnlFrekansAyar.Visible = mod == 3;
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("HIPR2 Operatörleri için Fotoğraf Seç");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            kaynakResim?.Dispose();
            kaynakResim = BitmapYardimcisi.BoyutSinirla(ham, 320);
            IslemiCalistir();
        }

        private void OrnekSahneYukle(int sahneNo)
        {
            kaynakResim?.Dispose();
            if (sahneNo == 0)
            {
                Bitmap yuklenen = BitmapYardimcisi.OrnekGorselYukle("gece_gorus.jpg")
                    ?? BitmapYardimcisi.OrnekGorselYukle("toplama_koyu.jpg");
                kaynakResim = yuklenen != null
                    ? BitmapYardimcisi.BoyutSinirla(yuklenen, 320)
                    : SentetikSahneUret(0);
                if (yuklenen != null && kaynakResim != yuklenen) yuklenen.Dispose();
            }
            else
            {
                kaynakResim = SentetikSahneUret(sahneNo);
            }
            IslemiCalistir();
        }

        private static Bitmap SentetikSahneUret(int tip)
        {
            const int w = 256, h = 256;
            Bitmap bmp = new Bitmap(w, h);
            if (tip == 0)
            {
                // Karanlık ve düşük kontrastlı sahne (Logaritma ve Histogram Eşitleme için ideal)
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        double r = Math.Sqrt((x - 128) * (x - 128) + (y - 128) * (y - 128));
                        int v = r < 68 ? (int)(18 + 24 * Math.Cos(r / 12.0)) : 8 + (x + y) / 28;
                        if (x > 40 && x < 90 && y > 40 && y < 90) v = 42;
                        if (x > 165 && x < 220 && y > 165 && y < 220) v = 225; // Parlak nokta dinamik aralığı bastırır
                        v = Math.Clamp(v, 0, 255);
                        bmp.SetPixel(x, y, Color.FromArgb(v, v, v));
                    }
                }
            }
            else if (tip == 1)
            {
                // Periyodik çizgili ve dokulu sahne (Fourier ve Frekans Filtresi için)
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        double dalga = 115 + 75 * Math.Sin(2 * Math.PI * x / 16.0) + 45 * Math.Cos(2 * Math.PI * (x + y) / 24.0);
                        int v = Math.Clamp((int)Math.Round(dalga), 0, 255);
                        bmp.SetPixel(x, y, Color.FromArgb(v, v, v));
                    }
                }
            }
            else
            {
                using Graphics g = Graphics.FromImage(bmp);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(22, 26, 36));
                using Brush b1 = new SolidBrush(Color.FromArgb(230, 230, 230));
                using Brush b2 = new SolidBrush(Color.FromArgb(140, 180, 230));
                g.FillRectangle(b1, 36, 40, 80, 80);
                g.FillEllipse(b2, 138, 128, 86, 86);
                using Pen p = new Pen(Color.White, 3f);
                g.DrawLine(p, 30, 210, 220, 45);
            }
            return bmp;
        }

        private void IslemiCalistir()
        {
            if (kaynakResim == null) return;
            Stopwatch sw = Stopwatch.StartNew();

            ResmiAta(picPanel1, (Bitmap)kaynakResim.Clone());
            rozet1.MetinGuncelle($"{kaynakResim.Width}×{kaynakResim.Height}");

            int mod = cmbOperator.SelectedIndex;
            if (mod == 0)
                LogaritmaUygula(sw);
            else if (mod == 1)
                HistogramEsitlemeUygula(sw);
            else if (mod == 2)
                FourierTransformUygula(sw);
            else
                FrequencyFilterUygula(sw);
        }

        // =========================================================================
        // 1. LOGARITHM OPERATOR (HIPR2: s = c * log(1 + r))
        // =========================================================================
        private void LogaritmaUygula(Stopwatch sw)
        {
            double alpha = trkLogKatsayi.Value / 100.0;
            int w = kaynakResim.Width, h = kaynakResim.Height;
            Bitmap cikti = new Bitmap(w, h);

            int[] histGiris = new int[256];
            int[] histCikis = new int[256];
            byte[] lut = new byte[256];
            double normPayda = Math.Log(1.0 + alpha * 255.0);
            for (int i = 0; i < 256; i++)
                lut[i] = (byte)Math.Clamp((int)Math.Round(255.0 * Math.Log(1.0 + alpha * i) / normPayda), 0, 255);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = kaynakResim.GetPixel(x, y);
                    int gIn = (c.R + c.G + c.B) / 3;
                    histGiris[gIn]++;
                    byte nr = lut[c.R], ng = lut[c.G], nb = lut[c.B];
                    int gOut = (nr + ng + nb) / 3;
                    histCikis[gOut]++;
                    cikti.SetPixel(x, y, Color.FromArgb(nr, ng, nb));
                }
            }

            lblBaslik1.Text = "1. Giriş Görüntüsü";
            lblBaslik2.Text = "2. Logaritma Çıktısı";
            lblBaslik3.Text = "3. Logaritmik Dönüşüm Eğrisi s(r)";
            lblBaslik4.Text = "4. Giriş vs Çıkış Histogramı";
            rozet2.MetinGuncelle($"α = {alpha:0.00}");
            rozet3.MetinGuncelle("LUT [0..255]");
            rozet4.MetinGuncelle("Dağılım");

            ResmiAta(picPanel2, cikti);
            ResmiAta(picPanel3, EgriCiz(lut, "s = c·ln(1 + α·r)"));
            ResmiAta(picPanel4, CiftHistogramCiz(histGiris, histCikis, "Gri: Giriş | Mavi: Log Çıkış"));

            lblHiprDoc.Text =
                "LOGARİTMİK OPERATÖR (Logarithm Operator)\n\n" +
                "• Tanım: Dinamik aralığı sıkıştırarak karanlık (düşük yoğunluklu) piksellerdeki ayrıntıları belirginleştirir, çok parlak noktaların baskısını azaltır.\n\n" +
                "• Formül: s = c · ln(1 + α·r), c = 255 / ln(1 + α·255).\n\n" +
                "• Kullanım: Fourier güç spektrumu görselleştirme ve aşırı karanlık/yüksek kontrastlı sahneleri açma.";
            lblAltAnaliz.Text = $"Logaritma Operatörü uygulandı (α = {alpha:0.00}) | Süre: {sw.ElapsedMilliseconds} ms";
        }

        // =========================================================================
        // 2. HISTOGRAM EQUALIZATION (HIPR2: CDF tabanlı dağılım eşitleme)
        // =========================================================================
        private void HistogramEsitlemeUygula(Stopwatch sw)
        {
            int w = kaynakResim.Width, h = kaynakResim.Height;
            int n = w * h;
            int[] histGiris = new int[256];
            int[] histCikis = new int[256];
            int[,] rDizi = new int[w, h], gDizi = new int[w, h], bDizi = new int[w, h], griDizi = new int[w, h];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = kaynakResim.GetPixel(x, y);
                    rDizi[x, y] = c.R;
                    gDizi[x, y] = c.G;
                    bDizi[x, y] = c.B;
                    int v = (int)Math.Clamp(Math.Round(0.299 * c.R + 0.587 * c.G + 0.114 * c.B), 0, 255);
                    griDizi[x, y] = v;
                    histGiris[v]++;
                }
            }

            byte[] cdfLut = CdfLutHesapla(histGiris, n);
            Bitmap cikti = new Bitmap(w, h);

            if (chkRenkliKoru.Checked)
            {
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int yEski = griDizi[x, y];
                        int yYeni = cdfLut[yEski];
                        double oran = yEski > 0 ? (yYeni / (double)yEski) : 1.0;
                        int nr = yEski == 0 ? yYeni : Math.Clamp((int)Math.Round(rDizi[x, y] * oran), 0, 255);
                        int ng = yEski == 0 ? yYeni : Math.Clamp((int)Math.Round(gDizi[x, y] * oran), 0, 255);
                        int nb = yEski == 0 ? yYeni : Math.Clamp((int)Math.Round(bDizi[x, y] * oran), 0, 255);
                        histCikis[(int)Math.Clamp(Math.Round(0.299 * nr + 0.587 * ng + 0.114 * nb), 0, 255)]++;
                        cikti.SetPixel(x, y, Color.FromArgb(nr, ng, nb));
                    }
                }
            }
            else
            {
                int[] hR = new int[256], hG = new int[256], hB = new int[256];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        hR[rDizi[x, y]]++;
                        hG[gDizi[x, y]]++;
                        hB[bDizi[x, y]]++;
                    }
                byte[] lutR = CdfLutHesapla(hR, n), lutG = CdfLutHesapla(hG, n), lutB = CdfLutHesapla(hB, n);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        byte nr = lutR[rDizi[x, y]], ng = lutG[gDizi[x, y]], nb = lutB[bDizi[x, y]];
                        histCikis[(nr + ng + nb) / 3]++;
                        cikti.SetPixel(x, y, Color.FromArgb(nr, ng, nb));
                    }
                }
            }

            lblBaslik1.Text = "1. Giriş Görüntüsü";
            lblBaslik2.Text = "2. Histogram Eşitlenmiş Çıktı";
            lblBaslik3.Text = "3. Giriş Histogramı & CDF";
            lblBaslik4.Text = "4. Çıkış Histogramı & CDF";
            rozet2.MetinGuncelle(chkRenkliKoru.Checked ? "Y Korumalı" : "RGB Kanal");
            rozet3.MetinGuncelle("Önce");
            rozet4.MetinGuncelle("Sonra");

            ResmiAta(picPanel2, cikti);
            ResmiAta(picPanel3, TekHistogramVeCdfCiz(histGiris, Color.FromArgb(100, 116, 139)));
            ResmiAta(picPanel4, TekHistogramVeCdfCiz(histCikis, FormGezintiYardimcisi.BirincilMavi));

            lblHiprDoc.Text =
                "HİSTOGRAM EŞİTLEME (Histogram Equalization)\n\n" +
                "• Tanım: Dar bir aralığa sıkışmış yoğunluk dağılımını [0..255] bandına yayarak global kontrastı otomatik artırır.\n\n" +
                "• Formül: T(k) = round(255 · (CDF(k) − CDF_min) / (N − CDF_min)).\n\n" +
                "• Not: Renkli fotoğraflarda her RGB kanalını ayrı eşitlemek renk kaymasına yol açabildiğinden parlaklık (Y) kanalını eşitlemek daha doğal sonuç verir.";
            lblAltAnaliz.Text = $"Histogram Eşitleme tamamlandı ({(chkRenkliKoru.Checked ? "Parlaklık Y" : "Bağımsız RGB")}) | Süre: {sw.ElapsedMilliseconds} ms";
        }

        private static byte[] CdfLutHesapla(int[] hist, int toplamPiksel)
        {
            int[] cdf = new int[256];
            int birikimli = 0, cdfMin = 0;
            for (int i = 0; i < 256; i++)
            {
                birikimli += hist[i];
                cdf[i] = birikimli;
                if (cdfMin == 0 && hist[i] > 0) cdfMin = birikimli;
            }
            byte[] lut = new byte[256];
            double payda = Math.Max(1.0, toplamPiksel - cdfMin);
            for (int i = 0; i < 256; i++)
                lut[i] = (byte)Math.Clamp((int)Math.Round((cdf[i] - cdfMin) * 255.0 / payda), 0, 255);
            return lut;
        }

        // =========================================================================
        // 3. FOURIER TRANSFORM (Saf C# 2B Radix-2 FFT, Genlik, Faz ve IFFT)
        // =========================================================================
        private void FourierTransformUygula(Stopwatch sw)
        {
            const int N = 256;
            double[,] gri = GoruntuKareMatrisine(kaynakResim, N);
            Complex[,] fft = Fft2D(gri, N, ileri: true);

            Bitmap genlikBmp = GenlikSpektrumuCiz(fft, N);
            Bitmap fazBmp = FazSpektrumuCiz(fft, N);
            double[,] geri = Ifft2DGercek(fft, N);
            Bitmap geriBmp = MatristenBitmap(geri, N);
            double psnr = PsnrHesapla(gri, geri, N);

            lblBaslik1.Text = "1. Giriş Görüntüsü";
            lblBaslik2.Text = "2. Log Genlik Spektrumu |F(u,v)|";
            lblBaslik3.Text = "3. Faz Spektrumu ∠F(u,v)";
            lblBaslik4.Text = "4. Ters FFT (IFFT) Geri Çatımı";
            rozet2.MetinGuncelle("FFTShift");
            rozet3.MetinGuncelle("[-π, +π]");
            rozet4.MetinGuncelle($"PSNR {psnr:0.0} dB");

            ResmiAta(picPanel2, genlikBmp);
            ResmiAta(picPanel3, fazBmp);
            ResmiAta(picPanel4, geriBmp);

            lblHiprDoc.Text =
                "2B FOURIER DÖNÜŞÜMÜ (Fourier Transform)\n\n" +
                "• Tanım: Görüntüyü uzamsal alandan frekans alanına taşır. Merkez (FFTShift) düşük frekansları (genel parlaklık), dış kenarlar yüksek frekansları (keskin kenar ve gürültü) temsil eder.\n\n" +
                "• Formül: F(u,v) = Σ Σ f(x,y)·e^(−j2π(ux/M + vy/N)).\n\n" +
                "• Doğrulama: Ters FFT (IFFT) ile görüntü kayıpsız geri elde edilir.";
            lblAltAnaliz.Text = $"256×256 2B Radix-2 FFT + IFFT tamamlandı (Geri çatım PSNR: {psnr:0.0} dB) | Süre: {sw.ElapsedMilliseconds} ms";
        }

        // =========================================================================
        // 4. FREQUENCY FILTER (Frekans Uzayında Alçak/Yüksek/Bant Geçiren Filtre)
        // =========================================================================
        private void FrequencyFilterUygula(Stopwatch sw)
        {
            const int N = 256;
            double[,] gri = GoruntuKareMatrisine(kaynakResim, N);
            Complex[,] fft = Fft2D(gri, N, ileri: true);

            int filtreTipi = cmbFrekansFiltre.SelectedIndex;
            double d0 = trkKesimD0.Value;
            int derece = trkButterworthN.Value;
            int merkez = N / 2;

            Complex[,] filtrelenmis = new Complex[N, N];
            Bitmap maskeBmp = new Bitmap(N, N);

            for (int v = 0; v < N; v++)
            {
                for (int u = 0; u < N; u++)
                {
                    int su = (u + merkez) % N;
                    int sv = (v + merkez) % N;
                    double dx = su - merkez;
                    double dy = sv - merkez;
                    double d = Math.Sqrt(dx * dx + dy * dy);

                    double hVal = filtreTipi switch
                    {
                        0 => d <= d0 ? 1.0 : 0.0, // ILPF
                        1 => 1.0 / (1.0 + Math.Pow(d / Math.Max(0.5, d0), 2.0 * derece)), // BLPF
                        2 => d > d0 ? 1.0 : 0.0, // IHPF
                        3 => d < 0.5 ? 0.0 : 1.0 / (1.0 + Math.Pow(d0 / d, 2.0 * derece)), // BHPF
                        _ => (d >= Math.Max(4, d0 * 0.45) && d <= d0 * 1.45) ? 1.0 : 0.0 // Bandpass
                    };

                    filtrelenmis[u, v] = fft[u, v] * hVal;
                    int mGri = Math.Clamp((int)Math.Round(hVal * 255.0), 0, 255);
                    maskeBmp.SetPixel(su, sv, Color.FromArgb(mGri, mGri, mGri));
                }
            }

            Bitmap spektrumBmp = GenlikSpektrumuCiz(filtrelenmis, N);
            double[,] ciktiMatris = Ifft2DGercek(filtrelenmis, N);
            Bitmap sonucBmp = MatristenBitmap(ciktiMatris, N);

            lblBaslik1.Text = "1. Giriş Görüntüsü";
            lblBaslik2.Text = "2. Frekans Filtre Maskesi H(u,v)";
            lblBaslik3.Text = "3. Maskelenmiş Spektrum |F·H|";
            lblBaslik4.Text = "4. Filtrelenmiş Uzamsal Çıktı";
            rozet2.MetinGuncelle($"D0 = {d0:0}");
            rozet3.MetinGuncelle("F(u,v)·H(u,v)");
            rozet4.MetinGuncelle(filtreTipi <= 1 ? "Yumuşatma" : (filtreTipi <= 3 ? "Kenar/Keskin" : "Bant"));

            ResmiAta(picPanel2, maskeBmp);
            ResmiAta(picPanel3, spektrumBmp);
            ResmiAta(picPanel4, sonucBmp);

            lblHiprDoc.Text =
                "FREKANS UZAYI FİLTRELEME (Frequency Filter)\n\n" +
                "• Tanım: Görüntünün 2B Fourier dönüşümü F(u,v), merkezli filtre maskesi H(u,v) ile çarpılıp ters Fourier dönüşümüyle uzamsal alana geri döndürülür.\n\n" +
                "• Alçak Geçiren (LPF): D0 içindeki düşük frekansları korur → gürültüyü azaltır, yumuşatır.\n\n" +
                "• Yüksek Geçiren (HPF): D0 dışındaki yüksek frekansları korur → kenar ve ince ayrıntıları vurgular.";
            lblAltAnaliz.Text = $"Frekans Filtresi ({cmbFrekansFiltre.SelectedItem}, D0={d0:0}, n={derece}) | Süre: {sw.ElapsedMilliseconds} ms";
        }

        // =========================================================================
        // SAF C# 2B RADİX-2 FFT VE YARDIMCI GRAFİK METOTLARI
        // =========================================================================
        private static double[,] GoruntuKareMatrisine(Bitmap bmp, int n)
        {
            using Bitmap olcekli = new Bitmap(bmp, n, n);
            double[,] m = new double[n, n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    Color c = olcekli.GetPixel(x, y);
                    m[x, y] = 0.299 * c.R + 0.587 * c.G + 0.114 * c.B;
                }
            return m;
        }

        private static Bitmap MatristenBitmap(double[,] m, int n)
        {
            Bitmap bmp = new Bitmap(n, n);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int v = Math.Clamp((int)Math.Round(m[x, y]), 0, 255);
                    bmp.SetPixel(x, y, Color.FromArgb(v, v, v));
                }
            return bmp;
        }

        private static Complex[,] Fft2D(double[,] giris, int n, bool ileri)
        {
            Complex[,] veri = new Complex[n, n];
            for (int y = 0; y < n; y++)
            {
                Complex[] satir = new Complex[n];
                for (int x = 0; x < n; x++) satir[x] = new Complex(giris[x, y], 0);
                Fft1D(satir, ileri);
                for (int x = 0; x < n; x++) veri[x, y] = satir[x];
            }
            for (int x = 0; x < n; x++)
            {
                Complex[] sutun = new Complex[n];
                for (int y = 0; y < n; y++) sutun[y] = veri[x, y];
                Fft1D(sutun, ileri);
                for (int y = 0; y < n; y++) veri[x, y] = sutun[y];
            }
            return veri;
        }

        private static double[,] Ifft2DGercek(Complex[,] frekans, int n)
        {
            Complex[,] veri = new Complex[n, n];
            for (int y = 0; y < n; y++)
            {
                Complex[] satir = new Complex[n];
                for (int x = 0; x < n; x++) satir[x] = frekans[x, y];
                Fft1D(satir, ileri: false);
                for (int x = 0; x < n; x++) veri[x, y] = satir[x];
            }
            double[,] sonuc = new double[n, n];
            for (int x = 0; x < n; x++)
            {
                Complex[] sutun = new Complex[n];
                for (int y = 0; y < n; y++) sutun[y] = veri[x, y];
                Fft1D(sutun, ileri: false);
                for (int y = 0; y < n; y++) sonuc[x, y] = sutun[y].Real;
            }
            return sonuc;
        }

        private static void Fft1D(Complex[] dizi, bool ileri)
        {
            int n = dizi.Length;
            int j = 0;
            for (int i = 1; i < n; i++)
            {
                int bit = n >> 1;
                while ((j & bit) != 0)
                {
                    j ^= bit;
                    bit >>= 1;
                }
                j ^= bit;
                if (i < j) (dizi[i], dizi[j]) = (dizi[j], dizi[i]);
            }

            double isaret = ileri ? -1.0 : 1.0;
            for (int len = 2; len <= n; len <<= 1)
            {
                double aci = isaret * 2.0 * Math.PI / len;
                Complex wLen = new Complex(Math.Cos(aci), Math.Sin(aci));
                for (int i = 0; i < n; i += len)
                {
                    Complex w = Complex.One;
                    for (int k = 0; k < len / 2; k++)
                    {
                        Complex u = dizi[i + k];
                        Complex v = dizi[i + k + len / 2] * w;
                        dizi[i + k] = u + v;
                        dizi[i + k + len / 2] = u - v;
                        w *= wLen;
                    }
                }
            }

            if (!ileri)
            {
                for (int i = 0; i < n; i++) dizi[i] /= n;
            }
        }

        private static Bitmap GenlikSpektrumuCiz(Complex[,] fft, int n)
        {
            double[,] logMag = new double[n, n];
            double maxVal = 1e-6;
            int yarim = n / 2;
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    double mag = Math.Log(1.0 + fft[x, y].Magnitude);
                    int sx = (x + yarim) % n;
                    int sy = (y + yarim) % n;
                    logMag[sx, sy] = mag;
                    if (mag > maxVal) maxVal = mag;
                }
            }

            Bitmap bmp = new Bitmap(n, n);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int v = Math.Clamp((int)Math.Round(logMag[x, y] * 255.0 / maxVal), 0, 255);
                    bmp.SetPixel(x, y, Color.FromArgb(v, v, v));
                }
            return bmp;
        }

        private static Bitmap FazSpektrumuCiz(Complex[,] fft, int n)
        {
            Bitmap bmp = new Bitmap(n, n);
            int yarim = n / 2;
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    int sx = (x + yarim) % n;
                    int sy = (y + yarim) % n;
                    double faz = fft[x, y].Phase; // [-PI, PI]
                    int v = Math.Clamp((int)Math.Round((faz + Math.PI) * 255.0 / (2.0 * Math.PI)), 0, 255);
                    bmp.SetPixel(sx, sy, Color.FromArgb(v, v, v));
                }
            }
            return bmp;
        }

        private static double PsnrHesapla(double[,] a, double[,] b, int n)
        {
            double mse = 0;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    double d = a[x, y] - b[x, y];
                    mse += d * d;
                }
            mse /= (n * n);
            if (mse <= 1e-9) return 99.0;
            return 10.0 * Math.Log10((255.0 * 255.0) / mse);
        }

        private static Bitmap EgriCiz(byte[] lut, string baslik)
        {
            const int w = 320, h = 240;
            Bitmap bmp = new Bitmap(w, h);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int sol = 34, sag = w - 16, ust = 24, alt = h - 28;
            using Pen eksen = new Pen(Color.FromArgb(148, 163, 184), 1.2f);
            using Pen diyagonal = new Pen(Color.FromArgb(203, 213, 225), 1.2f) { DashStyle = DashStyle.Dash };
            using Pen egri = new Pen(FormGezintiYardimcisi.BirincilMavi, 2.4f);

            g.DrawRectangle(eksen, sol, ust, sag - sol, alt - ust);
            g.DrawLine(diyagonal, sol, alt, sag, ust);

            PointF[] noktalar = new PointF[256];
            for (int i = 0; i < 256; i++)
            {
                float px = sol + i * (sag - sol) / 255f;
                float py = alt - lut[i] * (alt - ust) / 255f;
                noktalar[i] = new PointF(px, py);
            }
            g.DrawLines(egri, noktalar);

            using Font f = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using Brush br = new SolidBrush(FormGezintiYardimcisi.KoyuMaviYazi);
            g.DrawString(baslik, f, br, sol, 4);
            return bmp;
        }

        private static Bitmap CiftHistogramCiz(int[] h1, int[] h2, string etiket)
        {
            const int w = 320, h = 240;
            Bitmap bmp = new Bitmap(w, h);
            using Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            int max = 1;
            for (int i = 0; i < 256; i++)
            {
                if (h1[i] > max) max = h1[i];
                if (h2[i] > max) max = h2[i];
            }

            int sol = 16, sag = w - 16, ust = 24, alt = h - 18;
            float dx = (sag - sol) / 256f;
            using Pen p1 = new Pen(Color.FromArgb(140, 148, 163, 184), Math.Max(1f, dx));
            using Pen p2 = new Pen(Color.FromArgb(180, 14, 165, 233), Math.Max(1f, dx));

            for (int i = 0; i < 256; i++)
            {
                float x = sol + i * dx;
                float y1 = alt - (h1[i] / (float)max) * (alt - ust);
                float y2 = alt - (h2[i] / (float)max) * (alt - ust);
                g.DrawLine(p1, x, alt, x, y1);
                g.DrawLine(p2, x, alt, x, y2);
            }

            using Font f = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using Brush br = new SolidBrush(FormGezintiYardimcisi.KoyuMaviYazi);
            g.DrawString(etiket, f, br, sol, 4);
            return bmp;
        }

        private static Bitmap TekHistogramVeCdfCiz(int[] hist, Color cubukRenk)
        {
            const int w = 320, h = 240;
            Bitmap bmp = new Bitmap(w, h);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int max = 1;
            long toplam = 0;
            for (int i = 0; i < 256; i++)
            {
                if (hist[i] > max) max = hist[i];
                toplam += hist[i];
            }

            int sol = 16, sag = w - 16, ust = 20, alt = h - 18;
            float dx = (sag - sol) / 256f;
            using Pen cubuk = new Pen(cubukRenk, Math.Max(1f, dx));
            using Pen cdfKalem = new Pen(Color.FromArgb(220, 38, 38), 2f);

            PointF[] cdfNoktalar = new PointF[256];
            long birikimli = 0;
            for (int i = 0; i < 256; i++)
            {
                float x = sol + i * dx;
                float y = alt - (hist[i] / (float)max) * (alt - ust);
                g.DrawLine(cubuk, x, alt, x, y);

                birikimli += hist[i];
                float cy = alt - (birikimli / (float)Math.Max(1, toplam)) * (alt - ust);
                cdfNoktalar[i] = new PointF(x, cy);
            }
            g.DrawLines(cdfKalem, cdfNoktalar);
            return bmp;
        }

        private static void ResmiAta(PictureBox pic, Bitmap yeni)
        {
            Image onceki = pic.Image;
            pic.Image = yeni;
            onceki?.Dispose();
        }
    }
}
