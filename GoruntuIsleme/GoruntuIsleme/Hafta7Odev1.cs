using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta7Odev1 : Form
    {
        private PictureBox pbOrijinal, pbSobel, pbPrewitt, pbCanny, pbBulanikFark, pbAsindirmaFark;
        private Label lblBoyut, lblSobelDurum, lblPrewittDurum, lblCannyDurum, lblBulanikDurum, lblAsindirmaDurum;
        private Label lblEsikDeger, lblYorum;
        private TrackBar trkEsik;
        private ComboBox cmbKategori;
        private Button btnUygula;

        private Bitmap _orijinalBitmap;
        private bool _islemSuruyor = false;
        private bool _ozelFotoYuklendi = false;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta7Odev1()
        {
            Text = "Hafta 7 - Ödev 1 | 5 Kenar Bulma Algoritması Karşılaştırması";
            Size = new Size(1380, 820);
            MinimumSize = new Size(1180, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            TarzGorseliniYukle();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 340,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Controls.Add(pnlSag);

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
                Width = 415,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 2 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev2());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 120, 36);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Hafta 6", Color.White, RenkMavi, 115, 36);
            btnOnceki.FlatAppearance.BorderSize = 1;
            btnOnceki.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnOnceki.Margin = new Padding(8, 0, 0, 0);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev6());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 7 • Ödev 1",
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
                Text = "5 Kenar Bulma Algoritması Karşılaştırma Sistemi",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            int icGen = 304;

            Label lblPanelBaslik = new Label
            {
                Text = "KONTROL VE KARŞILAŞTIRMA",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(18, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, icGen, 36);
            btnFotoSec.Location = new Point(18, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            btnUygula = StilButon("Uygula", RenkMavi, Color.White, 196, 36);
            btnUygula.Location = new Point(18, 86);
            btnUygula.Click += async (s, e) => await AlgoritmalariCalistirAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 100, 36);
            btnTemizle.Location = new Point(222, 86);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            lblEsikDeger = new Label
            {
                Text = "Eşik Değeri (Threshold): 45",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(18, 136),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblEsikDeger);

            trkEsik = new TrackBar
            {
                Location = new Point(18, 158),
                Width = icGen,
                Height = 36,
                AutoSize = false,
                Minimum = 10,
                Maximum = 160,
                Value = 45,
                TickFrequency = 15
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Eşik Değeri (Threshold): {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            Label lblKat = new Label
            {
                Text = "Test Edilen Görüntü Tarzı:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 202),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKat);

            cmbKategori = new ComboBox
            {
                Location = new Point(18, 224),
                Width = icGen,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbKategori.Items.AddRange(new object[]
            {
                "1. Manzara / Doğa Fotoğrafı",
                "2. İnsan Yüzü / Portre",
                "3. Mimari / Geometrik Yapı",
                "4. Gürültülü / Dokulu Yüzey",
                "5. Metin / Belge veya Nesne"
            });
            cmbKategori.SelectedIndex = 0;
            cmbKategori.SelectedIndexChanged += async (s, e) =>
            {
                YorumuGuncelle();
                if (!_ozelFotoYuklendi)
                {
                    TarzGorseliniYukle();
                    await AlgoritmalariCalistirAsync();
                }
            };
            pnlSag.Controls.Add(cmbKategori);

            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 266),
                Size = new Size(icGen, 430),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "ALGORİTMA ANALİZİ",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblYorum = new Label
            {
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(icGen - 24, 380)
            };
            pnlOzet.Controls.Add(lblYorum);
            YorumuGuncelle();

            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(14, 4, 14, 14)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("1. Sobel (3×3)", "Hazır", out pbSobel, out lblSobelDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Prewitt (3×3)", "Hazır", out pbPrewitt, out lblPrewittDurum), 2, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Canny", "Hazır", out pbCanny, out lblCannyDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Bulanık Farkı", "Hazır", out pbBulanikFark, out lblBulanikDurum), 1, 1);
            tblKartlar.Controls.Add(KartOlustur("5. Aşındırma Farkı", "Hazır", out pbAsindirmaFark, out lblAsindirmaDurum), 2, 1);
        }

        private void TarzGorseliniYukle()
        {
            Bitmap yeni = TarzGorseliOlustur(cmbKategori.SelectedIndex, 480, 320);
            GorseliAta(pbOrijinal, yeni, disposeOld: false);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = yeni;
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            SonuclariTemizle();
        }

        private static Bitmap TarzGorseliOlustur(int tarz, int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                switch (tarz)
                {
                    case 0: // Manzara
                        using (LinearGradientBrush sky = new LinearGradientBrush(new Rectangle(0, 0, w, h / 2 + 1), Color.FromArgb(56, 189, 248), Color.FromArgb(254, 215, 170), LinearGradientMode.Vertical))
                            g.FillRectangle(sky, 0, 0, w, h / 2 + 1);
                        g.FillEllipse(Brushes.Khaki, w - 110, 32, 54, 54);
                        g.FillPolygon(new SolidBrush(Color.FromArgb(71, 85, 105)), new[] { new Point(0, 195), new Point(120, 95), new Point(250, 185), new Point(360, 88), new Point(w, 195) });
                        g.FillRectangle(new SolidBrush(Color.FromArgb(21, 128, 61)), 0, 185, w, h - 185);
                        break;

                    case 1: // Portre
                        g.Clear(Color.FromArgb(241, 245, 249));
                        g.FillEllipse(new SolidBrush(Color.FromArgb(253, 214, 186)), w / 2 - 70, 58, 140, 175);
                        g.FillEllipse(new SolidBrush(Color.FromArgb(30, 41, 59)), w / 2 - 36, 118, 18, 12);
                        g.FillEllipse(new SolidBrush(Color.FromArgb(30, 41, 59)), w / 2 + 18, 118, 18, 12);
                        using (Pen p = new Pen(Color.FromArgb(153, 27, 27), 4f))
                            g.DrawArc(p, w / 2 - 26, 165, 52, 28, 15, 150);
                        g.FillPie(new SolidBrush(Color.FromArgb(30, 58, 138)), w / 2 - 115, 232, 230, 130, 180, 180);
                        break;

                    case 2: // Mimari
                        g.Clear(Color.FromArgb(226, 232, 240));
                        g.FillRectangle(new SolidBrush(Color.FromArgb(51, 65, 85)), 95, 45, 290, 240);
                        using (Pen p = new Pen(Color.FromArgb(224, 242, 254), 3f))
                        {
                            for (int y = 70; y < 250; y += 44)
                                for (int x = 120; x < 350; x += 58)
                                    g.DrawRectangle(p, x, y, 36, 26);
                        }
                        break;

                    case 3: // Gürültülü / Dokulu
                        g.Clear(Color.FromArgb(148, 163, 184));
                        Random rnd = new Random(42);
                        for (int i = 0; i < 4500; i++)
                        {
                            int v = rnd.Next(0, 256);
                            using (SolidBrush b = new SolidBrush(Color.FromArgb(v, v, v)))
                                g.FillRectangle(b, rnd.Next(0, w), rnd.Next(0, h), 3, 3);
                        }
                        using (Pen ring = new Pen(Color.FromArgb(15, 23, 42), 6f))
                            g.DrawEllipse(ring, 140, 70, 200, 180);
                        break;

                    default: // Metin / Belge
                        g.Clear(Color.White);
                        using (Pen border = new Pen(Color.FromArgb(30, 41, 59), 3f))
                            g.DrawRectangle(border, 24, 24, w - 48, h - 48);
                        using (Font f1 = new Font("Segoe UI", 28f, FontStyle.Bold))
                        using (Font f2 = new Font("Consolas", 16f))
                        {
                            g.DrawString("EDGE TEST 2026", f1, Brushes.Black, 64, 78);
                            g.DrawString("Sobel • Prewitt • Canny", f2, Brushes.DimGray, 68, 152);
                            g.DrawString("BlurDiff • ErosionDiff", f2, Brushes.DimGray, 68, 192);
                        }
                        break;
                }
            }
            return bmp;
        }

        private void YorumuGuncelle()
        {
            switch (cmbKategori.SelectedIndex)
            {
                case 0:
                    lblYorum.Text = "Seçili Tarz: MANZARA / DOĞA\n\n" +
                                    "• En İyi Algoritma: SOBEL\n\n" +
                                    "• Neden? Merkez ağırlıklı (2x) konvolüsyon matrisi sayesinde bulut, ufuk çizgisi ve ağaç silüetlerindeki yumuşak geçişleri gürültüye kapılmadan kesintisiz çıkarır.\n\n" +
                                    "• Diğerleri: Canny yaprak dokularında fazla detay üretebilir; Aşındırma ise ince dal hatlarını kalınlaştırır.";
                    break;
                case 1:
                    lblYorum.Text = "Seçili Tarz: İNSAN YÜZÜ / PORTRE\n\n" +
                                    "• En İyi Algoritma: AŞINDIRMA FARKI & CANNY\n\n" +
                                    "• Neden? Aşındırma (Orijinal - Erosion) göz, kaş ve dudak konturlarını yumuşak ten dokusunu bozmadan belirginleştirir. Canny ise tek piksel inceliğinde temiz yüz hatları çizer.";
                    break;
                case 2:
                    lblYorum.Text = "Seçili Tarz: MİMARİ / GEOMETRİK YAPI\n\n" +
                                    "• En İyi Algoritma: PREWITT & CANNY\n\n" +
                                    "• Neden? Bina cepheleri, pencere çerçeveleri ve dikey-yatay keskin doğrular eşit ağırlıklı gradyan kullanan Prewitt ile çok net ayrışır.";
                    break;
                case 3:
                    lblYorum.Text = "Seçili Tarz: GÜRÜLTÜLÜ / DOKULU YÜZEY\n\n" +
                                    "• En İyi Algoritma: CANNY\n\n" +
                                    "• Neden? Gauss yumuşatma filtresi yüksek frekanslı gürültüyü bastırır ve çift eşikleme (Hysteresis) ile gerçek sınırları korur.";
                    break;
                default:
                    lblYorum.Text = "Seçili Tarz: METİN / BELGE VEYA NESNE\n\n" +
                                    "• En İyi Algoritma: BULANIK FARKI & AŞINDIRMA\n\n" +
                                    "• Neden? Yüksek kontrastlı harf sınırlarında morfolojik aşındırma farkı ve bulanık farkı iç boşlukları temiz tutarak dış hatları keskinleştirir.";
                    break;
            }
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            Panel kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = RenkKart,
                Margin = new Padding(6),
                Padding = new Padding(10)
            };

            Panel pnlKartUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 26,
                BackColor = Color.Transparent
            };
            kart.Controls.Add(pnlKartUst);

            lblRozet = new Label
            {
                Text = rozetMetin,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(5, 2, 5, 2)
            };
            pnlKartUst.Controls.Add(lblRozet);

            Label lbl = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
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
                return FormGezintiYardimcisi.OvalNavButonOlustur(metin, doluMavi, genislik, yukseklik);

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

        private static void GorseliAta(PictureBox pb, Bitmap yeni, bool disposeOld = true)
        {
            Image eski = pb.Image;
            pb.Image = yeni;
            if (disposeOld && !ReferenceEquals(eski, yeni))
                eski?.Dispose();
        }

        private void SonuclariTemizle()
        {
            GorseliAta(pbSobel, null);
            GorseliAta(pbPrewitt, null);
            GorseliAta(pbCanny, null);
            GorseliAta(pbBulanikFark, null);
            GorseliAta(pbAsindirmaFark, null);
            lblSobelDurum.Text = "Hazır";
            lblPrewittDurum.Text = "Hazır";
            lblCannyDurum.Text = "Hazır";
            lblBulanikDurum.Text = "Hazır";
            lblAsindirmaDurum.Text = "Hazır";
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap yeni;
                    using (Bitmap yuklenen = new Bitmap(ofd.FileName))
                    {
                        yeni = new Bitmap(yuklenen.Width, yuklenen.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(yeni))
                            g.DrawImage(yuklenen, 0, 0, yuklenen.Width, yuklenen.Height);
                    }
                    _ozelFotoYuklendi = true;
                    GorseliAta(pbOrijinal, yeni, disposeOld: false);
                    _orijinalBitmap?.Dispose();
                    _orijinalBitmap = yeni;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    SonuclariTemizle();
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            _ozelFotoYuklendi = false;
            TarzGorseliniYukle();
        }

        private async Task AlgoritmalariCalistirAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblSobelDurum.Text = lblPrewittDurum.Text = lblCannyDurum.Text = lblBulanikDurum.Text = lblAsindirmaDurum.Text = "...";

            int esik = trkEsik.Value;
            Bitmap kopya = (Bitmap)_orijinalBitmap.Clone();

            var res = await Task.Run(() =>
            {
                int w = kopya.Width, h = kopya.Height;
                BitmapData data = kopya.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                int stride = data.Stride;
                byte[] src = new byte[stride * h];
                Marshal.Copy(data.Scan0, src, 0, src.Length);
                kopya.UnlockBits(data);

                byte[,] gri = new byte[w, h];
                for (int y = 0; y < h; y++)
                {
                    int rowOff = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = rowOff + x * 3;
                        gri[x, y] = (byte)(0.114 * src[idx] + 0.587 * src[idx + 1] + 0.299 * src[idx + 2]);
                    }
                }

                return (
                    sobel: SobelUygula(gri, w, h, stride, esik, out int cSobel),
                    prewitt: PrewittUygula(gri, w, h, stride, esik, out int cPrewitt),
                    canny: CannyUygula(gri, w, h, stride, esik, out int cCanny),
                    bulanik: BulanikFarkiUygula(gri, w, h, stride, esik, out int cBulanik),
                    asindirma: AsindirmaFarkiUygula(gri, w, h, stride, esik, out int cAsindirma),
                    cSobel, cPrewitt, cCanny, cBulanik, cAsindirma
                );
            });

            kopya.Dispose();
            GorseliAta(pbSobel, res.sobel);
            GorseliAta(pbPrewitt, res.prewitt);
            GorseliAta(pbCanny, res.canny);
            GorseliAta(pbBulanikFark, res.bulanik);
            GorseliAta(pbAsindirmaFark, res.asindirma);

            lblSobelDurum.Text = $"{res.cSobel:N0} px";
            lblPrewittDurum.Text = $"{res.cPrewitt:N0} px";
            lblCannyDurum.Text = $"{res.cCanny:N0} px";
            lblBulanikDurum.Text = $"{res.cBulanik:N0} px";
            lblAsindirmaDurum.Text = $"{res.cAsindirma:N0} px";

            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }

        private Bitmap SobelUygula(byte[,] gri, int w, int h, int stride, int esik, out int sayac)
        {
            byte[] dst = new byte[stride * h];
            sayac = 0;
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1] - 2 * gri[x - 1, y] + 2 * gri[x + 1, y] - gri[x - 1, y + 1] + gri[x + 1, y + 1];
                    int gy = -gri[x - 1, y - 1] - 2 * gri[x, y - 1] - gri[x + 1, y - 1] + gri[x - 1, y + 1] + 2 * gri[x, y + 1] + gri[x + 1, y + 1];
                    int mag = Math.Min(255, (int)Math.Sqrt(gx * gx + gy * gy));
                    byte val = (byte)(mag >= esik ? mag : 0);
                    if (val > 0) sayac++;
                    int idx = y * stride + x * 3;
                    dst[idx] = dst[idx + 1] = dst[idx + 2] = val;
                }
            }
            return BytesToBitmap(dst, w, h, stride);
        }

        private Bitmap PrewittUygula(byte[,] gri, int w, int h, int stride, int esik, out int sayac)
        {
            byte[] dst = new byte[stride * h];
            sayac = 0;
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1] - gri[x - 1, y] + gri[x + 1, y] - gri[x - 1, y + 1] + gri[x + 1, y + 1];
                    int gy = -gri[x - 1, y - 1] - gri[x, y - 1] - gri[x + 1, y - 1] + gri[x - 1, y + 1] + gri[x, y + 1] + gri[x + 1, y + 1];
                    int mag = Math.Min(255, (int)Math.Sqrt(gx * gx + gy * gy));
                    byte val = (byte)(mag >= esik ? mag : 0);
                    if (val > 0) sayac++;
                    int idx = y * stride + x * 3;
                    dst[idx] = dst[idx + 1] = dst[idx + 2] = val;
                }
            }
            return BytesToBitmap(dst, w, h, stride);
        }

        private Bitmap CannyUygula(byte[,] gri, int w, int h, int stride, int ustEsik, out int sayac)
        {
            int[,] gauss = {
                { 1,  4,  7,  4, 1 },
                { 4, 16, 26, 16, 4 },
                { 7, 26, 41, 26, 7 },
                { 4, 16, 26, 16, 4 },
                { 1,  4,  7,  4, 1 }
            };
            byte[,] smooth = new byte[w, h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int sum = 0;
                    for (int j = -2; j <= 2; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        for (int i = -2; i <= 2; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            sum += gri[nx, ny] * gauss[j + 2, i + 2];
                        }
                    }
                    smooth[x, y] = (byte)(sum / 273);
                }
            }

            double[,] mag = new double[w, h];
            byte[,] dir = new byte[w, h];
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int gx = -smooth[x - 1, y - 1] + smooth[x + 1, y - 1] - 2 * smooth[x - 1, y] + 2 * smooth[x + 1, y] - smooth[x - 1, y + 1] + smooth[x + 1, y + 1];
                    int gy = -smooth[x - 1, y - 1] - 2 * smooth[x, y - 1] - smooth[x + 1, y - 1] + smooth[x - 1, y + 1] + 2 * smooth[x, y + 1] + smooth[x + 1, y + 1];
                    mag[x, y] = Math.Sqrt(gx * gx + gy * gy);
                    double angle = Math.Atan2(gy, gx) * 180.0 / Math.PI;
                    if (angle < 0) angle += 180.0;
                    dir[x, y] = (byte)(angle < 22.5 || angle >= 157.5 ? 0 : (angle < 67.5 ? 1 : (angle < 112.5 ? 2 : 3)));
                }
            }

            double[,] nms = new double[w, h];
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    double m = mag[x, y], n1 = 0, n2 = 0;
                    switch (dir[x, y])
                    {
                        case 0: n1 = mag[x - 1, y]; n2 = mag[x + 1, y]; break;
                        case 1: n1 = mag[x + 1, y - 1]; n2 = mag[x - 1, y + 1]; break;
                        case 2: n1 = mag[x, y - 1]; n2 = mag[x, y + 1]; break;
                        case 3: n1 = mag[x - 1, y - 1]; n2 = mag[x + 1, y + 1]; break;
                    }
                    if (m >= n1 && m >= n2) nms[x, y] = m;
                }
            }

            double highT = ustEsik * 1.4, lowT = highT * 0.4;
            byte[,] state = new byte[w, h];
            Queue<Point> kuyruk = new Queue<Point>();

            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    if (nms[x, y] >= highT) { state[x, y] = 2; kuyruk.Enqueue(new Point(x, y)); }
                    else if (nms[x, y] >= lowT) state[x, y] = 1;
                }
            }

            while (kuyruk.Count > 0)
            {
                Point p = kuyruk.Dequeue();
                for (int j = -1; j <= 1; j++)
                    for (int i = -1; i <= 1; i++)
                    {
                        int nx = p.X + i, ny = p.Y + j;
                        if (nx > 0 && ny > 0 && nx < w - 1 && ny < h - 1 && state[nx, ny] == 1)
                        {
                            state[nx, ny] = 2;
                            kuyruk.Enqueue(new Point(nx, ny));
                        }
                    }
            }

            byte[] dst = new byte[stride * h];
            sayac = 0;
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                    if (state[x, y] == 2)
                    {
                        sayac++;
                        int idx = y * stride + x * 3;
                        dst[idx] = dst[idx + 1] = dst[idx + 2] = 255;
                    }

            return BytesToBitmap(dst, w, h, stride);
        }

        private Bitmap BulanikFarkiUygula(byte[,] gri, int w, int h, int stride, int esik, out int sayac)
        {
            byte[] dst = new byte[stride * h];
            sayac = 0;
            int minFark = Math.Max(6, esik / 4);
            for (int y = 2; y < h - 2; y++)
            {
                for (int x = 2; x < w - 2; x++)
                {
                    int sum = 0;
                    for (int j = -2; j <= 2; j++)
                        for (int i = -2; i <= 2; i++)
                            sum += gri[x + i, y + j];
                    int blur = sum / 25;
                    int diff = Math.Abs(gri[x, y] - blur);
                    byte val = (byte)(diff >= minFark ? Math.Min(255, diff * 4) : 0);
                    if (val > 0) sayac++;
                    int idx = y * stride + x * 3;
                    dst[idx] = dst[idx + 1] = dst[idx + 2] = val;
                }
            }
            return BytesToBitmap(dst, w, h, stride);
        }

        private Bitmap AsindirmaFarkiUygula(byte[,] gri, int w, int h, int stride, int esik, out int sayac)
        {
            byte[] dst = new byte[stride * h];
            sayac = 0;
            int minFark = Math.Max(10, esik / 2);
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int minVal = 255;
                    for (int j = -1; j <= 1; j++)
                        for (int i = -1; i <= 1; i++)
                            if (gri[x + i, y + j] < minVal) minVal = gri[x + i, y + j];
                    int fark = gri[x, y] - minVal;
                    byte val = (byte)(fark >= minFark ? Math.Min(255, fark * 2) : 0);
                    if (val > 0) sayac++;
                    int idx = y * stride + x * 3;
                    dst[idx] = dst[idx + 1] = dst[idx + 2] = val;
                }
            }
            return BytesToBitmap(dst, w, h, stride);
        }

        private Bitmap BytesToBitmap(byte[] bytes, int w, int h, int stride)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            Marshal.Copy(bytes, 0, data.Scan0, bytes.Length);
            bmp.UnlockBits(data);
            return bmp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbOrijinal?.Image?.Dispose();
                pbSobel?.Image?.Dispose();
                pbPrewitt?.Image?.Dispose();
                pbCanny?.Image?.Dispose();
                pbBulanikFark?.Image?.Dispose();
                pbAsindirmaFark?.Image?.Dispose();
                _orijinalBitmap?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}