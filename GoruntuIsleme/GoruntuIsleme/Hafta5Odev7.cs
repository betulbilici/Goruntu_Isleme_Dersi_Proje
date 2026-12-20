using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev7 : Form
    {
        private PictureBox pbOrijinal, pbMod, pbMean, pbMedian;
        private Label lblBoyut, lblModDurum, lblMeanDurum, lblMedianDurum;
        private Label lblOzet;
        private Label lblDurum;
        private ComboBox cmbBoyut;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta5Odev7()
        {
            Text = "Hafta 5 - Ödev 7 | Mod (Tepe Değer) Filtresi";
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
                Text = "Tepe Değer",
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

            Button btnSonraki = StilButon("Ödev 8 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev8());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 6", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev6());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 5 • Ödev 7",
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
                Text = "Mod (Tepe Değer) Filtresi ve Mean / Median Karşılaştırması",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.2f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "MOD FİLTRESİ AYARLARI",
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

            Button btnCalistir = StilButon("Filtreleri Çalıştır", RenkMavi, Color.White, 168, 36);
            btnCalistir.Location = new Point(18, 90);
            btnCalistir.Click += (s, e) => FiltreleriCalistir();
            pnlSag.Controls.Add(btnCalistir);

            Button btnSifirla = StilButon("Sıfırla", Color.White, RenkMavi, 94, 36);
            btnSifirla.Location = new Point(194, 90);
            btnSifirla.Click += BtnSifirla_Click;
            pnlSag.Controls.Add(btnSifirla);

            Label lblBoyutBaslik = new Label
            {
                Text = "Şablon Boyutu (3x3 - 9x9):",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 144),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblBoyutBaslik);

            cmbBoyut = new ComboBox
            {
                Location = new Point(18, 166),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBoyut.Items.AddRange(new object[]
            {
                "3x3 Şablon (9 Komşu)",
                "5x5 Şablon (25 Komşu)",
                "7x7 Şablon (49 Komşu)",
                "9x9 Şablon (81 Komşu)"
            });
            cmbBoyut.SelectedIndex = 0;
            cmbBoyut.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(cmbBoyut);

            // Sağ panel karşılaştırma ve özet kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 212),
                Size = new Size(270, 390),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "KARŞILAŞTIRMA VE ÖZET",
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
                Size = new Size(246, 340)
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

            tblKartlar.Controls.Add(KartOlustur("1. Orijinal (Gürültülü Keskin Bölgeli)", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Mod (Tepe Değer) Filtresi", "3x3", out pbMod, out lblModDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Mean (Ortalama) Karşılaştırma", "3x3", out pbMean, out lblMeanDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Median (Ortanca) Karşılaştırma", "3x3", out pbMedian, out lblMedianDurum), 1, 1);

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
            switch (cmbBoyut.SelectedIndex)
            {
                case 1: return 5;
                case 2: return 7;
                case 3: return 9;
                default: return 3;
            }
        }

        private void VarsayilanGorseliYukleVeCalistir()
        {
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = VarsayilanTestBitmapOlustur(360, 240);
            GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            FiltreleriCalistir();
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(30, 58, 138));

                using (Brush turuncu = new SolidBrush(Color.FromArgb(245, 158, 11)))
                    g.FillRectangle(turuncu, 32, 34, 128, 172);

                using (Brush yesil = new SolidBrush(Color.FromArgb(16, 185, 129)))
                    g.FillEllipse(yesil, 186, 40, 144, 144);

                using (Font f = new Font("Segoe UI", 26f, FontStyle.Bold))
                using (Brush beyaz = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("MOD", f, beyaz, new RectangleF(32, 34, 128, 172), sf);
                }
            }

            // Deterministik tuz-biber ve hafif renk gürültüsü ekle
            byte[] buf = BitmapOku24(bmp, out int stride);
            Random rnd = new Random(42);
            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    double p = rnd.NextDouble();
                    int idx = row + x * 3;
                    if (p < 0.035)
                    {
                        buf[idx] = 0; buf[idx + 1] = 0; buf[idx + 2] = 0;
                    }
                    else if (p < 0.07)
                    {
                        buf[idx] = 255; buf[idx + 1] = 255; buf[idx + 2] = 255;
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
            cmbBoyut.SelectedIndex = 0;
            _arayuzHazir = true;
            VarsayilanGorseliYukleVeCalistir();
        }

        private void FiltreleriCalistir()
        {
            if (_orijinalBitmap == null) return;

            int n = SeciliBoyut();
            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);

            Stopwatch swMod = Stopwatch.StartNew();
            byte[] modBuf = ModFiltresiUygula(origBuf, w, h, stride, n);
            swMod.Stop();

            Stopwatch swMean = Stopwatch.StartNew();
            byte[] meanBuf = MeanFiltresiUygula(origBuf, w, h, stride, n);
            swMean.Stop();

            Stopwatch swMedian = Stopwatch.StartNew();
            byte[] medianBuf = MedianFiltresiUygula(origBuf, w, h, stride, n);
            swMedian.Stop();

            GorselAtaVeTemizle(pbMod, BitmapYaz24(modBuf, w, h, stride));
            GorselAtaVeTemizle(pbMean, BitmapYaz24(meanBuf, w, h, stride));
            GorselAtaVeTemizle(pbMedian, BitmapYaz24(medianBuf, w, h, stride));

            lblModDurum.Text = $"{n}x{n} • {swMod.ElapsedMilliseconds} ms";
            lblMeanDurum.Text = $"{n}x{n} • {swMean.ElapsedMilliseconds} ms";
            lblMedianDurum.Text = $"{n}x{n} • {swMedian.ElapsedMilliseconds} ms";

            lblDurum.Text = $"Tamamlandı: {n}x{n} şablon için Mod ({swMod.ElapsedMilliseconds} ms), Mean ({swMean.ElapsedMilliseconds} ms) ve Median ({swMedian.ElapsedMilliseconds} ms) hesaplandı.";

            lblOzet.Text =
                $"KARŞILAŞTIRMA ({n}x{n} ŞABLON):\n" +
                $"• Mod (Tepe Değer) : {swMod.ElapsedMilliseconds} ms\n" +
                $"• Mean (Ortalama)  : {swMean.ElapsedMilliseconds} ms\n" +
                $"• Median (Ortanca) : {swMedian.ElapsedMilliseconds} ms\n\n" +
                "MOD FİLTRESİ ÖZELLİKLERİ:\n" +
                $"• Pencere içindeki {n * n} komşu pikselin\n" +
                "  frekans histogramını çıkarır ve en\n" +
                "  sık tekrar eden değeri (tepe değeri)\n" +
                "  seçer.\n" +
                "• Keskin renk sınırlarını Mean ve\n" +
                "  Median'a göre daha dik korur;\n" +
                "  şablon 7x7 ve 9x9'a büyüdüğünde\n" +
                "  'yağlı boya / posterize' benzeri\n" +
                "  homojen bölgeler üretir.\n" +
                "• Fotoğraflarda tüm tonlar farklıysa\n" +
                "  komşu frekanslarını yakalamak için\n" +
                "  8'li kuantizasyon adımıyla tepe\n" +
                "  değer bulunur.";
        }

        private static byte[] ModFiltresiUygula(byte[] kaynak, int w, int h, int stride, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            const int binSayisi = 32; // 256 / 8 kuantizasyon

            int[] histB = new int[binSayisi];
            int[] histG = new int[binSayisi];
            int[] histR = new int[binSayisi];

            int[] sumB = new int[binSayisi];
            int[] sumG = new int[binSayisi];
            int[] sumR = new int[binSayisi];

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    Array.Clear(histB, 0, binSayisi);
                    Array.Clear(histG, 0, binSayisi);
                    Array.Clear(histR, 0, binSayisi);
                    Array.Clear(sumB, 0, binSayisi);
                    Array.Clear(sumG, 0, binSayisi);
                    Array.Clear(sumR, 0, binSayisi);

                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;

                            byte vb = kaynak[nIdx];
                            byte vg = kaynak[nIdx + 1];
                            byte vr = kaynak[nIdx + 2];

                            int bb = vb >> 3;
                            int bg = vg >> 3;
                            int br = vr >> 3;

                            histB[bb]++; sumB[bb] += vb;
                            histG[bg]++; sumG[bg] += vg;
                            histR[br]++; sumR[br] += vr;
                        }
                    }

                    int bestBinB = 0, maxCountB = -1;
                    int bestBinG = 0, maxCountG = -1;
                    int bestBinR = 0, maxCountR = -1;

                    for (int k = 0; k < binSayisi; k++)
                    {
                        if (histB[k] > maxCountB) { maxCountB = histB[k]; bestBinB = k; }
                        if (histG[k] > maxCountG) { maxCountG = histG[k]; bestBinG = k; }
                        if (histR[k] > maxCountR) { maxCountR = histR[k]; bestBinR = k; }
                    }

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = Clamp((int)Math.Round(sumB[bestBinB] / (double)maxCountB));
                    cikis[idxOut + 1] = Clamp((int)Math.Round(sumG[bestBinG] / (double)maxCountG));
                    cikis[idxOut + 2] = Clamp((int)Math.Round(sumR[bestBinR] / (double)maxCountR));
                }
            }
            return cikis;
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