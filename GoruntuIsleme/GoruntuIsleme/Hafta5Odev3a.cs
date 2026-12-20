using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev3a : Form
    {
        private PictureBox pbOrijinal, pbGeometrik, pbHarmonik, pbAlpha;
        private Label lblBoyut, lblGeometrikDurum, lblHarmonikDurum, lblAlphaDurum;
        private Label lblOzet, lblDurum;
        private ComboBox cmbBoyut, cmbGurultu;
        private TrackBar trkTrimD;
        private Label lblTrimDDeger;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta5Odev3a()
        {
            Text = "Hafta 5 - Ödev 3a | Geometrik, Harmonik ve Alfa-Kırpılmış Ortalama Filtreleri";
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
                Text = "İleri Ortalama",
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

            Button btnSonraki = StilButon("Ödev 4 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev4());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 2", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev2());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 5 • Ödev 3a",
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
                Text = "Geometrik, Harmonik ve Alfa-Kırpılmış Ortalama",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.2f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(198, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "FİLTRE PARAMETRELERİ",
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

            Label lblGurultuBaslik = new Label
            {
                Text = "Test Gürültü Tipi:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 142),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblGurultuBaslik);

            cmbGurultu = new ComboBox
            {
                Location = new Point(18, 164),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGurultu.Items.AddRange(new object[]
            {
                "Tuz (Beyaz) Gürültüsü",
                "Tuz-Biber Gürültüsü",
                "Gauss (Normal) Gürültüsü"
            });
            cmbGurultu.SelectedIndex = 0;
            cmbGurultu.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir)
                    VarsayilanGorseliYukleVeCalistir();
            };
            pnlSag.Controls.Add(cmbGurultu);

            Label lblBoyutBaslik = new Label
            {
                Text = "Şablon Boyutu:",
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
            cmbBoyut.Items.AddRange(new object[] { "3x3 Şablon", "5x5 Şablon" });
            cmbBoyut.SelectedIndex = 0;
            cmbBoyut.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(cmbBoyut);

            lblTrimDDeger = new Label
            {
                Text = "Alfa-Kırpma Miktarı (d): 2",
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 266),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblTrimDDeger);

            trkTrimD = new TrackBar
            {
                Location = new Point(18, 288),
                Width = 270,
                Minimum = 0,
                Maximum = 6,
                Value = 2,
                TickFrequency = 2
            };
            trkTrimD.ValueChanged += (s, e) =>
            {
                int val = trkTrimD.Value % 2 == 0 ? trkTrimD.Value : trkTrimD.Value - 1;
                if (val < 0) val = 0;
                lblTrimDDeger.Text = $"Alfa-Kırpma Miktarı (d): {val}";
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(trkTrimD);

            // Sağ panel özet kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 344),
                Size = new Size(270, 290),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "FİLTRE KARŞILAŞTIRMASI",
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

            tblKartlar.Controls.Add(KartOlustur("1. Orijinal (Gürültülü)", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Geometrik Ortalama", "3x3", out pbGeometrik, out lblGeometrikDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Harmonik Ortalama", "3x3", out pbHarmonik, out lblHarmonikDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Alfa-Kırpılmış Ortalama", "3x3", out pbAlpha, out lblAlphaDurum), 1, 1);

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

        private int SeciliBoyut() => cmbBoyut.SelectedIndex == 0 ? 3 : 5;

        private int SeciliTrimD()
        {
            int d = trkTrimD.Value;
            if (d % 2 != 0) d--;
            return Math.Max(0, d);
        }

        private void VarsayilanGorseliYukleVeCalistir()
        {
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = VarsayilanTestBitmapOlustur(360, 240, cmbGurultu.SelectedIndex);
            GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            FiltreleriCalistir();
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h, int gurultuTipi)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(30, 58, 138));

                using (Brush yesil = new SolidBrush(Color.FromArgb(16, 185, 129)))
                    g.FillRectangle(yesil, 28, 34, 132, 168);

                using (Brush turuncu = new SolidBrush(Color.FromArgb(245, 158, 11)))
                    g.FillEllipse(turuncu, 190, 42, 142, 142);

                using (Font f = new Font("Segoe UI", 22f, FontStyle.Bold))
                using (Brush beyaz = new SolidBrush(Color.White))
                    g.DrawString("3A", f, beyaz, 72, 98);
            }

            byte[] buf = BitmapOku24(bmp, out int stride);
            Random rnd = new Random(53);

            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idx = row + x * 3;
                    if (gurultuTipi == 0)
                    {
                        // Tuz (beyaz) gürültüsü
                        if (rnd.NextDouble() < 0.06)
                        {
                            buf[idx] = 255; buf[idx + 1] = 255; buf[idx + 2] = 255;
                        }
                    }
                    else if (gurultuTipi == 1)
                    {
                        // Tuz-biber gürültüsü
                        double p = rnd.NextDouble();
                        if (p < 0.03) { buf[idx] = 0; buf[idx + 1] = 0; buf[idx + 2] = 0; }
                        else if (p < 0.06) { buf[idx] = 255; buf[idx + 1] = 255; buf[idx + 2] = 255; }
                    }
                    else
                    {
                        // Gauss gürültüsü
                        double gVal = (rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 1.5) * 42.0;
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
            cmbGurultu.SelectedIndex = 0;
            cmbBoyut.SelectedIndex = 0;
            trkTrimD.Value = 2;
            lblTrimDDeger.Text = "Alfa-Kırpma Miktarı (d): 2";
            _arayuzHazir = true;
            VarsayilanGorseliYukleVeCalistir();
        }

        private void FiltreleriCalistir()
        {
            if (_orijinalBitmap == null) return;

            int n = SeciliBoyut();
            int trimD = SeciliTrimD();
            int maxTrim = Math.Max(0, n * n - 1);
            if (trimD > maxTrim) trimD = maxTrim - (maxTrim % 2);

            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);

            Stopwatch swGeo = Stopwatch.StartNew();
            byte[] geoBuf = GeometrikOrtalamaUygula(origBuf, w, h, stride, n);
            swGeo.Stop();

            Stopwatch swHar = Stopwatch.StartNew();
            byte[] harBuf = HarmonikOrtalamaUygula(origBuf, w, h, stride, n);
            swHar.Stop();

            Stopwatch swAlpha = Stopwatch.StartNew();
            byte[] alphaBuf = AlphaKirpilmisOrtalamaUygula(origBuf, w, h, stride, n, trimD);
            swAlpha.Stop();

            GorselAtaVeTemizle(pbGeometrik, BitmapYaz24(geoBuf, w, h, stride));
            GorselAtaVeTemizle(pbHarmonik, BitmapYaz24(harBuf, w, h, stride));
            GorselAtaVeTemizle(pbAlpha, BitmapYaz24(alphaBuf, w, h, stride));

            lblGeometrikDurum.Text = $"{n}x{n} • {swGeo.ElapsedMilliseconds} ms";
            lblHarmonikDurum.Text = $"{n}x{n} • {swHar.ElapsedMilliseconds} ms";
            lblAlphaDurum.Text = $"d={trimD} • {swAlpha.ElapsedMilliseconds} ms";

            lblDurum.Text = $"Tamamlandı: Geometrik ({swGeo.ElapsedMilliseconds} ms), Harmonik ({swHar.ElapsedMilliseconds} ms) ve Alfa-Kırpılmış ({swAlpha.ElapsedMilliseconds} ms) uygulandı.";

            lblOzet.Text =
                $"SÜRELER ({n}x{n} | d={trimD}):\n" +
                $"• Geometrik      : {swGeo.ElapsedMilliseconds} ms\n" +
                $"• Harmonik       : {swHar.ElapsedMilliseconds} ms\n" +
                $"• Alfa-Kırpılmış : {swAlpha.ElapsedMilliseconds} ms\n\n" +
                "ÖZELLİKLER:\n" +
                "• Geometrik: Detayları aritmetik\n" +
                "  ortalamadan daha iyi korur.\n" +
                "• Harmonik: Tuz (beyaz) gürültüsünü\n" +
                "  bastırmada çok etkilidir; ancak\n" +
                "  biber (siyah) gürültüsünde başarısızdır.\n" +
                "• Alfa-Kırpılmış: En küçük ve en\n" +
                "  büyük d/2 değeri atıp ortalama alır;\n" +
                "  karma gürültülerde dengelidir.";
        }

        private static byte[] GeometrikOrtalamaUygula(byte[] kaynak, int w, int h, int stride, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            double tersN = 1.0 / (boyut * boyut);

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    double logB = 0, logG = 0, logR = 0;
                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;
                            logB += Math.Log(kaynak[nIdx] + 1e-3);
                            logG += Math.Log(kaynak[nIdx + 1] + 1e-3);
                            logR += Math.Log(kaynak[nIdx + 2] + 1e-3);
                        }
                    }

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = Clamp((int)Math.Round(Math.Exp(logB * tersN)));
                    cikis[idxOut + 1] = Clamp((int)Math.Round(Math.Exp(logG * tersN)));
                    cikis[idxOut + 2] = Clamp((int)Math.Round(Math.Exp(logR * tersN)));
                }
            }
            return cikis;
        }

        private static byte[] HarmonikOrtalamaUygula(byte[] kaynak, int w, int h, int stride, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            double n = boyut * boyut;

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    double invB = 0, invG = 0, invR = 0;
                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;
                            invB += 1.0 / (kaynak[nIdx] + 1e-3);
                            invG += 1.0 / (kaynak[nIdx + 1] + 1e-3);
                            invR += 1.0 / (kaynak[nIdx + 2] + 1e-3);
                        }
                    }

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = Clamp((int)Math.Round(n / invB));
                    cikis[idxOut + 1] = Clamp((int)Math.Round(n / invG));
                    cikis[idxOut + 2] = Clamp((int)Math.Round(n / invR));
                }
            }
            return cikis;
        }

        private static byte[] AlphaKirpilmisOrtalamaUygula(byte[] kaynak, int w, int h, int stride, int boyut, int d)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            int kapasite = boyut * boyut;
            int kirp = d / 2;
            int kalan = Math.Max(1, kapasite - 2 * kirp);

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

                    int tB = 0, tG = 0, tR = 0;
                    for (int k = kirp; k < kapasite - kirp; k++)
                    {
                        tB += bDizi[k];
                        tG += gDizi[k];
                        tR += rDizi[k];
                    }

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = Clamp((int)Math.Round(tB / (double)kalan));
                    cikis[idxOut + 1] = Clamp((int)Math.Round(tG / (double)kalan));
                    cikis[idxOut + 2] = Clamp((int)Math.Round(tR / (double)kalan));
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