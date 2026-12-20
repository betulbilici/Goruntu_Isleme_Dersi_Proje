using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev4 : Form
    {
        private PictureBox pbOrijinal, pbKuwahara, pbBilateral, pbMean;
        private Label lblBoyut, lblKuwaharaDurum, lblBilateralDurum, lblMeanDurum;
        private Label lblOzet, lblDurum;
        private ComboBox cmbBoyut;
        private TrackBar trkSigmaRenk;
        private Label lblSigmaRenkDeger;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta5Odev4()
        {
            Text = "Hafta 5 - Ödev 4 | Kenar Koruyan Yumuşatma (Kuwahara / Bilateral / Mean)";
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
                Text = "Kenar Koruyan",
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

            Button btnSonraki = StilButon("Ödev 5 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev5());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 3a", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev3a());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 5 • Ödev 4",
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
                Text = "Kenar Koruyan Yumuşatma Filtreleri",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.2f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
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

            Label lblBoyutBaslik = new Label
            {
                Text = "Şablon (Pencere) Boyutu:",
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
                "5x5 Pencere",
                "7x7 Pencere",
                "9x9 Pencere"
            });
            cmbBoyut.SelectedIndex = 0;
            cmbBoyut.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(cmbBoyut);

            lblSigmaRenkDeger = new Label
            {
                Text = "Bilateral Renk Eşiği (σr): 35",
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 210),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblSigmaRenkDeger);

            trkSigmaRenk = new TrackBar
            {
                Location = new Point(18, 232),
                Width = 270,
                Minimum = 10,
                Maximum = 100,
                Value = 35,
                TickFrequency = 10
            };
            trkSigmaRenk.ValueChanged += (s, e) =>
            {
                lblSigmaRenkDeger.Text = $"Bilateral Renk Eşiği (σr): {trkSigmaRenk.Value}";
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(trkSigmaRenk);

            // Sağ panel özet kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 294),
                Size = new Size(270, 320),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "ALGORİTMA KARŞILAŞTIRMASI",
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
                Size = new Size(246, 270)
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
            tblKartlar.Controls.Add(KartOlustur("2. Kuwahara Filtresi", "5x5", out pbKuwahara, out lblKuwaharaDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Bilateral Filtresi", "5x5", out pbBilateral, out lblBilateralDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Klasik Mean (Kıyas)", "5x5", out pbMean, out lblMeanDurum), 1, 1);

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
            return cmbBoyut.SelectedIndex == 0 ? 5 : (cmbBoyut.SelectedIndex == 1 ? 7 : 9);
        }

        private void VarsayilanGorseliYukleVeCalistir()
        {
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = VarsayilanTestBitmapOlustur(340, 240);
            GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            FiltreleriCalistir();
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(236, 242, 249));

                using (Brush lacivert = new SolidBrush(Color.FromArgb(30, 58, 138)))
                    g.FillRectangle(lacivert, 28, 30, 126, 118);

                using (Brush turuncu = new SolidBrush(Color.FromArgb(234, 88, 12)))
                    g.FillEllipse(turuncu, 178, 30, 130, 124);

                using (Pen koyu = new Pen(Color.FromArgb(15, 23, 42), 3))
                {
                    for (int y = 172; y <= 216; y += 11)
                        g.DrawLine(koyu, 28, y, w - 28, y);
                }
            }

            // Hafif Gauss gürültüsü ekle ki kenar koruma etkisi net görünsün
            byte[] buf = BitmapOku24(bmp, out int stride);
            Random rnd = new Random(77);
            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idx = row + x * 3;
                    double gVal = (rnd.NextDouble() + rnd.NextDouble() - 1.0) * 18.0;
                    buf[idx] = Clamp((int)Math.Round(buf[idx] + gVal));
                    buf[idx + 1] = Clamp((int)Math.Round(buf[idx + 1] + gVal));
                    buf[idx + 2] = Clamp((int)Math.Round(buf[idx + 2] + gVal));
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
            trkSigmaRenk.Value = 35;
            lblSigmaRenkDeger.Text = "Bilateral Renk Eşiği (σr): 35";
            _arayuzHazir = true;
            VarsayilanGorseliYukleVeCalistir();
        }

        private void FiltreleriCalistir()
        {
            if (_orijinalBitmap == null) return;

            int n = SeciliBoyut();
            double sigmaRenk = trkSigmaRenk.Value;
            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);

            Stopwatch swKuw = Stopwatch.StartNew();
            byte[] kuwBuf = KuwaharaUygula(origBuf, w, h, stride, n);
            swKuw.Stop();

            Stopwatch swBil = Stopwatch.StartNew();
            byte[] bilBuf = BilateralUygula(origBuf, w, h, stride, n, n / 2.0, sigmaRenk);
            swBil.Stop();

            Stopwatch swMean = Stopwatch.StartNew();
            byte[] meanBuf = MeanUygula(origBuf, w, h, stride, n);
            swMean.Stop();

            GorselAtaVeTemizle(pbKuwahara, BitmapYaz24(kuwBuf, w, h, stride));
            GorselAtaVeTemizle(pbBilateral, BitmapYaz24(bilBuf, w, h, stride));
            GorselAtaVeTemizle(pbMean, BitmapYaz24(meanBuf, w, h, stride));

            lblKuwaharaDurum.Text = $"{n}x{n} • {swKuw.ElapsedMilliseconds} ms";
            lblBilateralDurum.Text = $"{n}x{n} • {swBil.ElapsedMilliseconds} ms";
            lblMeanDurum.Text = $"{n}x{n} • {swMean.ElapsedMilliseconds} ms";

            lblDurum.Text = $"Tamamlandı: Kuwahara ({swKuw.ElapsedMilliseconds} ms), Bilateral ({swBil.ElapsedMilliseconds} ms) ve Mean ({swMean.ElapsedMilliseconds} ms) uygulandı.";

            lblOzet.Text =
                $"SÜRELER ({n}x{n} | σr={sigmaRenk:F0}):\n" +
                $"• Kuwahara  : {swKuw.ElapsedMilliseconds} ms\n" +
                $"• Bilateral : {swBil.ElapsedMilliseconds} ms\n" +
                $"• Mean      : {swMean.ElapsedMilliseconds} ms\n\n" +
                "NASIL ÇALIŞIR?\n" +
                "• Kuwahara: Pencereyi 4 alt bölgeye\n" +
                "  böler; varyansı en düşük bölgenin\n" +
                "  ortalamasını alır (yağlı boya etkisi).\n" +
                "• Bilateral: Hem uzamsal mesafeye\n" +
                "  hem renk farkına göre ağırlık verir;\n" +
                "  keskin kenarları bozmadan yumuşatır.\n" +
                "• Mean: Kenar ayrımı yapmadan tüm\n" +
                "  görüntüyü eşit olarak bulanıklaştırır.";
        }

        private static byte[] KuwaharaUygula(byte[] kaynak, int w, int h, int stride, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            int[] dx0 = { -yari, 0, -yari, 0 };
            int[] dx1 = { 0, yari, 0, yari };
            int[] dy0 = { -yari, -yari, 0, 0 };
            int[] dy1 = { 0, 0, yari, yari };

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    double minVar = double.MaxValue;
                    double bestB = 0, bestG = 0, bestR = 0;

                    for (int q = 0; q < 4; q++)
                    {
                        double sumB = 0, sumG = 0, sumR = 0;
                        double sumL = 0, sumL2 = 0;
                        int count = 0;

                        for (int j = dy0[q]; j <= dy1[q]; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int nRow = ny * stride;
                            for (int i = dx0[q]; i <= dx1[q]; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = nRow + nx * 3;
                                byte b = kaynak[nIdx];
                                byte g = kaynak[nIdx + 1];
                                byte r = kaynak[nIdx + 2];
                                double l = 0.114 * b + 0.587 * g + 0.299 * r;

                                sumB += b; sumG += g; sumR += r;
                                sumL += l; sumL2 += l * l;
                                count++;
                            }
                        }

                        double meanL = sumL / count;
                        double var = (sumL2 / count) - (meanL * meanL);
                        if (var < minVar)
                        {
                            minVar = var;
                            bestB = sumB / count;
                            bestG = sumG / count;
                            bestR = sumR / count;
                        }
                    }

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = Clamp((int)Math.Round(bestB));
                    cikis[idxOut + 1] = Clamp((int)Math.Round(bestG));
                    cikis[idxOut + 2] = Clamp((int)Math.Round(bestR));
                }
            }
            return cikis;
        }

        private static byte[] BilateralUygula(byte[] kaynak, int w, int h, int stride, int boyut, double sigmaUzam, double sigmaRenk)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            double[,] uzam = new double[boyut, boyut];
            double ikiSU = 2.0 * sigmaUzam * sigmaUzam;
            double ikiSR = 2.0 * sigmaRenk * sigmaRenk;

            for (int j = -yari; j <= yari; j++)
                for (int i = -yari; i <= yari; i++)
                    uzam[j + yari, i + yari] = Math.Exp(-(i * i + j * j) / ikiSU);

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int cIdx = rowOut + x * 3;
                    double cB = kaynak[cIdx];
                    double cG = kaynak[cIdx + 1];
                    double cR = kaynak[cIdx + 2];

                    double sumB = 0, sumG = 0, sumR = 0, sumW = 0;

                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;

                            double nb = kaynak[nIdx];
                            double ng = kaynak[nIdx + 1];
                            double nr = kaynak[nIdx + 2];

                            double db = nb - cB;
                            double dg = ng - cG;
                            double dr = nr - cR;
                            double farkKare = (db * db + dg * dg + dr * dr) / 3.0;

                            double wTop = uzam[j + yari, i + yari] * Math.Exp(-farkKare / ikiSR);
                            sumB += nb * wTop;
                            sumG += ng * wTop;
                            sumR += nr * wTop;
                            sumW += wTop;
                        }
                    }

                    cikis[cIdx] = Clamp((int)Math.Round(sumB / sumW));
                    cikis[cIdx + 1] = Clamp((int)Math.Round(sumG / sumW));
                    cikis[cIdx + 2] = Clamp((int)Math.Round(sumR / sumW));
                }
            }
            return cikis;
        }

        private static byte[] MeanUygula(byte[] kaynak, int w, int h, int stride, int boyut)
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