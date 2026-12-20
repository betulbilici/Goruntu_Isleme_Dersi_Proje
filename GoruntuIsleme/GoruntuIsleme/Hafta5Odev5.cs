using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev5 : Form
    {
        private PictureBox pbOrijinal, pbMean, pbMedian, pbGauss;
        private Label lblBoyut, lblMeanDurum, lblMedianDurum, lblGaussDurum;
        private Label lblOzet, lblDurum;
        private ComboBox cmbBoyut, cmbGurultuTipi;
        private TrackBar trkSigma;
        private Label lblSigmaDeger;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta5Odev5()
        {
            Text = "Hafta 5 - Ödev 5 | Gürültü Türleri ve Yumuşatma Filtreleri Karşılaştırması";
            Size = new Size(1280, 780);
            MinimumSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            VarsayilanGorseliYukleVeCalistir();
        }

        private void ArayuzuOlustur()
        {
            // Sağ kontrol paneli
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 310,
                BackColor = Color.White,
                Padding = new Padding(18)
            };
            Controls.Add(pnlSag);

            // Alt durum çubuğu
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.White,
                Padding = new Padding(16, 8, 16, 8)
            };
            Controls.Add(pnlAlt);

            Label lblAltRozet = new Label
            {
                Text = "PSNR & Süre Analizi",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(10, 5, 10, 5),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlAlt.Controls.Add(lblAltRozet);

            lblDurum = new Label
            {
                Text = "Hazır.",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Dock = DockStyle.Left,
                AutoSize = true,
                Padding = new Padding(4, 6, 0, 0)
            };
            pnlAlt.Controls.Add(lblDurum);

            // Üst bar
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = RenkArkaPlan,
                Padding = new Padding(16, 14, 16, 10)
            };
            Controls.Add(pnlUst);

            FlowLayoutPanel pnlNavButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 420,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 6 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev6());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 4", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev4());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 5 • Ödev 5",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                Location = new Point(20, 20),
                Padding = new Padding(8, 4, 8, 4)
            };
            pnlUst.Controls.Add(lblRozet);

            Label lblBaslik = new Label
            {
                Text = "Gürültü Giderme: Mean, Median ve Gauss Karşılaştırması",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.2f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "FİLTRE VE GÜRÜLTÜ AYARLARI",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(18, 16),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 270, 38);
            btnFotoSec.Location = new Point(18, 44);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnCalistir = StilButon("Filtreleri Uygula", RenkMavi, Color.White, 168, 36);
            btnCalistir.Location = new Point(18, 90);
            btnCalistir.Click += (s, e) => FiltreleriCalistir();
            pnlSag.Controls.Add(btnCalistir);

            Button btnSifirla = StilButon("Sıfırla", Color.White, RenkMavi, 94, 36);
            btnSifirla.Location = new Point(194, 90);
            btnSifirla.Click += BtnSifirla_Click;
            pnlSag.Controls.Add(btnSifirla);

            Label lblGurultu = new Label
            {
                Text = "Test Görüntüsü / Gürültü Tipi:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 142),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblGurultu);

            cmbGurultuTipi = new ComboBox
            {
                Location = new Point(18, 164),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGurultuTipi.Items.AddRange(new object[]
            {
                "Tuz-Biber Gürültüsü (%8)",
                "Gauss (Normal) Gürültüsü",
                "Temiz Görüntü (Gürültüsüz)"
            });
            cmbGurultuTipi.SelectedIndex = 0;
            cmbGurultuTipi.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir)
                    VarsayilanGorseliYukleVeCalistir();
            };
            pnlSag.Controls.Add(cmbGurultuTipi);

            Label lblBoyutBaslik = new Label
            {
                Text = "Şablon (Çekirdek) Boyutu:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 204),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblBoyutBaslik);

            cmbBoyut = new ComboBox
            {
                Location = new Point(18, 226),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBoyut.Items.AddRange(new object[]
            {
                "3x3 Şablon",
                "5x5 Şablon",
                "7x7 Şablon"
            });
            cmbBoyut.SelectedIndex = 0;
            cmbBoyut.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(cmbBoyut);

            lblSigmaDeger = new Label
            {
                Text = "Gauss Sigma (σ): 1.2",
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 266),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblSigmaDeger);

            trkSigma = new TrackBar
            {
                Location = new Point(18, 288),
                Width = 270,
                Minimum = 5,
                Maximum = 30,
                Value = 12,
                TickFrequency = 5
            };
            trkSigma.ValueChanged += (s, e) =>
            {
                lblSigmaDeger.Text = $"Gauss Sigma (σ): {trkSigma.Value / 10.0:F1}";
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(trkSigma);

            // Sağ panel özet kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 346),
                Size = new Size(270, 290),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "PERFORMANS VE ÖZET",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "Hazır.",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(246, 240)
            };
            pnlOzet.Controls.Add(lblOzet);

            // Ortadaki 2x2 esnek kart ızgarası
            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(16, 4, 16, 12)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("1. Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Mean (Ortalama) Filtresi", "3x3", out pbMean, out lblMeanDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Median (Ortanca) Filtresi", "3x3", out pbMedian, out lblMedianDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Gauss (Gaussian) Filtresi", "3x3", out pbGauss, out lblGaussDurum), 1, 1);

            _arayuzHazir = true;
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            Panel kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = RenkKart,
                Margin = new Padding(8),
                Padding = new Padding(12)
            };

            Panel pnlKartUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.Transparent
            };
            kart.Controls.Add(pnlKartUst);

            lblRozet = new Label
            {
                Text = rozetMetin,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(6, 3, 6, 3)
            };
            pnlKartUst.Controls.Add(lblRozet);

            Label lbl = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Dock = DockStyle.Left,
                AutoSize = true
            };
            pnlKartUst.Controls.Add(lbl);

            pb = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            kart.Controls.Add(pb);
            pb.BringToFront();

            return kart;
        }

        private Button StilButon(string metin, Color arkaPlan, Color yaziRengi, int genislik, int yukseklik)
        {
            bool doluMavi = (arkaPlan == RenkMavi);
            if (arkaPlan == RenkMavi || arkaPlan == Color.White)
            {
                return FormGezintiYardimcisi.OvalNavButonOlustur(metin, doluMavi, genislik, yukseklik);
            }

            Button btn = new Button
            {
                Text = metin,
                Size = new Size(genislik, yukseklik),
                BackColor = arkaPlan,
                ForeColor = yaziRengi,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private int SeciliBoyut()
        {
            return cmbBoyut.SelectedIndex == 0 ? 3 : (cmbBoyut.SelectedIndex == 1 ? 5 : 7);
        }

        private void VarsayilanGorseliYukleVeCalistir()
        {
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = VarsayilanTestBitmapOlustur(380, 260, cmbGurultuTipi.SelectedIndex);
            GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            FiltreleriCalistir();
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h, int gurultuTipi)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(40, 74, 118));

                using (Brush sari = new SolidBrush(Color.FromArgb(250, 204, 21)))
                    g.FillEllipse(sari, 34, 48, 128, 128);

                using (Brush mercan = new SolidBrush(Color.FromArgb(251, 113, 133)))
                    g.FillRectangle(mercan, 192, 54, 152, 120);

                using (Font f = new Font("Segoe UI", 22f, FontStyle.Bold))
                using (Brush beyaz = new SolidBrush(Color.White))
                    g.DrawString("ÖDEV 5", f, beyaz, 212, 95);
            }

            if (gurultuTipi == 2) return bmp;

            byte[] buf = BitmapOku24(bmp, out int stride);
            Random rnd = new Random(123);

            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idx = row + x * 3;
                    if (gurultuTipi == 0)
                    {
                        double p = rnd.NextDouble();
                        if (p < 0.04) { buf[idx] = 0; buf[idx + 1] = 0; buf[idx + 2] = 0; }
                        else if (p < 0.08) { buf[idx] = 255; buf[idx + 1] = 255; buf[idx + 2] = 255; }
                    }
                    else
                    {
                        double gVal = (rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 1.5) * 48.0;
                        buf[idx] = Clamp((int)Math.Round(buf[idx] + gVal));
                        buf[idx + 1] = Clamp((int)Math.Round(buf[idx + 1] + gVal));
                        buf[idx + 2] = Clamp((int)Math.Round(buf[idx + 2] + gVal));
                    }
                }
            }

            bmp.Dispose();
            return BitmapYaz24(buf, w, h, stride);
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap gecici = new Bitmap(ofd.FileName))
                    {
                        Bitmap yeniOrig = new Bitmap(gecici.Width, gecici.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(yeniOrig))
                            g.DrawImage(gecici, 0, 0, gecici.Width, gecici.Height);

                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = yeniOrig;
                    }

                    GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    FiltreleriCalistir();
                }
            }
        }

        private void BtnSifirla_Click(object sender, EventArgs e)
        {
            _arayuzHazir = false;
            cmbGurultuTipi.SelectedIndex = 0;
            cmbBoyut.SelectedIndex = 0;
            trkSigma.Value = 12;
            lblSigmaDeger.Text = "Gauss Sigma (σ): 1.2";
            _arayuzHazir = true;
            VarsayilanGorseliYukleVeCalistir();
        }

        private void FiltreleriCalistir()
        {
            if (_orijinalBitmap == null) return;

            int n = SeciliBoyut();
            double sigma = trkSigma.Value / 10.0;
            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);

            Stopwatch swMean = Stopwatch.StartNew();
            byte[] meanBuf = MeanFiltresiUygula(origBuf, w, h, stride, n);
            swMean.Stop();

            Stopwatch swMedian = Stopwatch.StartNew();
            byte[] medianBuf = MedianFiltresiUygula(origBuf, w, h, stride, n);
            swMedian.Stop();

            Stopwatch swGauss = Stopwatch.StartNew();
            byte[] gaussBuf = GaussFiltresiUygula(origBuf, w, h, stride, n, sigma);
            swGauss.Stop();

            GorselAtaVeTemizle(pbMean, BitmapYaz24(meanBuf, w, h, stride));
            GorselAtaVeTemizle(pbMedian, BitmapYaz24(medianBuf, w, h, stride));
            GorselAtaVeTemizle(pbGauss, BitmapYaz24(gaussBuf, w, h, stride));

            lblMeanDurum.Text = $"{n}x{n} • {swMean.ElapsedMilliseconds} ms";
            lblMedianDurum.Text = $"{n}x{n} • {swMedian.ElapsedMilliseconds} ms";
            lblGaussDurum.Text = $"{n}x{n} • {swGauss.ElapsedMilliseconds} ms";

            double psnrMean = PsNrHesapla(origBuf, meanBuf);
            double psnrMedian = PsNrHesapla(origBuf, medianBuf);
            double psnrGauss = PsNrHesapla(origBuf, gaussBuf);

            lblDurum.Text = $"Tamamlandı: {n}x{n} şablon ile Mean ({swMean.ElapsedMilliseconds} ms), Median ({swMedian.ElapsedMilliseconds} ms) ve Gauss ({swGauss.ElapsedMilliseconds} ms) uygulandı.";

            lblOzet.Text =
                $"KARŞILAŞTIRMA ({n}x{n} | σ={sigma:F1}):\n" +
                $"• Mean   : {swMean.ElapsedMilliseconds} ms | {psnrMean:F2} dB\n" +
                $"• Median : {swMedian.ElapsedMilliseconds} ms | {psnrMedian:F2} dB\n" +
                $"• Gauss  : {swGauss.ElapsedMilliseconds} ms | {psnrGauss:F2} dB\n\n" +
                "TEKNİK DEĞERLENDİRME:\n" +
                "• Tuz-biber gürültüsünü en iyi\n" +
                "  Median temizler; Mean ve Gauss\n" +
                "  noktasal gürültüyü dağıtır.\n" +
                "• Gauss yumuşatmada kenar geçişi\n" +
                "  Mean'e göre daha doğal kalır.\n" +
                "• Şablon büyüdükçe bulanıklık ve\n" +
                "  hesaplama süresi artar.";
        }

        private static byte[] MeanFiltresiUygula(byte[] kaynak, int w, int h, int stride, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            double bolen = boyut * boyut;

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int tB = 0, tG = 0, tR = 0;
                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;
                            tB += kaynak[nIdx];
                            tG += kaynak[nIdx + 1];
                            tR += kaynak[nIdx + 2];
                        }
                    }

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = Clamp((int)Math.Round(tB / bolen));
                    cikis[idxOut + 1] = Clamp((int)Math.Round(tG / bolen));
                    cikis[idxOut + 2] = Clamp((int)Math.Round(tR / bolen));
                }
            }
            return cikis;
        }

        private static byte[] MedianFiltresiUygula(byte[] kaynak, int w, int h, int stride, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            int kapasite = boyut * boyut;
            int orta = kapasite / 2;

            byte[] bDizi = new byte[kapasite];
            byte[] gDizi = new byte[kapasite];
            byte[] rDizi = new byte[kapasite];

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int sayac = 0;
                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;
                            bDizi[sayac] = kaynak[nIdx];
                            gDizi[sayac] = kaynak[nIdx + 1];
                            rDizi[sayac] = kaynak[nIdx + 2];
                            sayac++;
                        }
                    }

                    Array.Sort(bDizi);
                    Array.Sort(gDizi);
                    Array.Sort(rDizi);

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = bDizi[orta];
                    cikis[idxOut + 1] = gDizi[orta];
                    cikis[idxOut + 2] = rDizi[orta];
                }
            }
            return cikis;
        }

        private static byte[] GaussFiltresiUygula(byte[] kaynak, int w, int h, int stride, int boyut, double sigma)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            double[,] kernel = new double[boyut, boyut];
            double toplam = 0;
            double ikiSigmaKare = 2.0 * sigma * sigma;

            for (int j = -yari; j <= yari; j++)
            {
                for (int i = -yari; i <= yari; i++)
                {
                    double val = Math.Exp(-(i * i + j * j) / ikiSigmaKare);
                    kernel[j + yari, i + yari] = val;
                    toplam += val;
                }
            }

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    double tB = 0, tG = 0, tR = 0;
                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;
                            double a = kernel[j + yari, i + yari];
                            tB += kaynak[nIdx] * a;
                            tG += kaynak[nIdx + 1] * a;
                            tR += kaynak[nIdx + 2] * a;
                        }
                    }

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = Clamp((int)Math.Round(tB / toplam));
                    cikis[idxOut + 1] = Clamp((int)Math.Round(tG / toplam));
                    cikis[idxOut + 2] = Clamp((int)Math.Round(tR / toplam));
                }
            }
            return cikis;
        }

        private static double PsNrHesapla(byte[] orig, byte[] isl)
        {
            if (orig.Length != isl.Length || orig.Length == 0) return 0;
            double mseToplam = 0;
            for (int i = 0; i < orig.Length; i++)
            {
                double fark = orig[i] - isl[i];
                mseToplam += fark * fark;
            }
            double mse = mseToplam / orig.Length;
            if (mse <= 1e-6) return 99.99;
            return 10.0 * Math.Log10((255.0 * 255.0) / mse);
        }

        private static void GorselAtaVeTemizle(PictureBox pb, Bitmap yeniBmp)
        {
            Image eski = pb.Image;
            pb.Image = yeniBmp;
            if (!ReferenceEquals(eski, yeniBmp))
                eski?.Dispose();
            pb.Refresh();
        }

        private static byte[] BitmapOku24(Bitmap bmp, out int stride)
        {
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData data = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                stride = data.Stride;
                byte[] buf = new byte[stride * bmp.Height];
                Marshal.Copy(data.Scan0, buf, 0, buf.Length);
                return buf;
            }
            finally
            {
                bmp.UnlockBits(data);
            }
        }

        private static Bitmap BitmapYaz24(byte[] buf, int w, int h, int stride)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData data = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                Marshal.Copy(buf, 0, data.Scan0, buf.Length);
            }
            finally
            {
                bmp.UnlockBits(data);
            }
            return bmp;
        }

        private static byte Clamp(int deger) => (byte)(deger < 0 ? 0 : (deger > 255 ? 255 : deger));
    }
}