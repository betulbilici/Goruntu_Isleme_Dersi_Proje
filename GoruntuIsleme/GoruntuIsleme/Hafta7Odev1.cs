using System;
using System.Drawing;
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
            Size = new Size(1340, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            // 1. SAĞ KONTROL PANELİ
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 315,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Controls.Add(pnlSag);

            // 2. ÜST BAŞLIK BARI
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
                Width = 395,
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

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 125, 36);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Hafta 6", Color.FromArgb(226, 232, 240), RenkMetinKoyu, 115, 36);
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
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // SAĞ KONTROL PANELİ İÇERİĞİ
            Label lblPanelBaslik = new Label
            {
                Text = "KONTROL VE KARŞILAŞTIRMA",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 280, 36);
            btnFotoSec.Location = new Point(16, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            btnUygula = StilButon("Uygula", RenkMavi, Color.White, 175, 36);
            btnUygula.Location = new Point(16, 86);
            btnUygula.Click += async (s, e) => await AlgoritmalariCalistirAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 97, 36);
            btnTemizle.Location = new Point(199, 86);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            // Eşik Değeri
            lblEsikDeger = new Label
            {
                Text = "Eşik Değeri (Threshold): 45",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 136),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblEsikDeger);

            trkEsik = new TrackBar
            {
                Location = new Point(16, 158),
                Width = 280,
                Height = 36,
                AutoSize = false,
                Minimum = 10,
                Maximum = 160,
                Value = 45,
                TickFrequency = 15
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Eşik Değeri (Threshold): {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            // Görüntü Tarzı Seçimi
            Label lblKat = new Label
            {
                Text = "Test Edilen Görüntü Tarzı:",
                ForeColor = RenkMetinGri,
                Location = new Point(16, 202),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKat);

            cmbKategori = new ComboBox
            {
                Location = new Point(16, 224),
                Width = 280,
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
            cmbKategori.SelectedIndexChanged += (s, e) => YorumuGuncelle();
            pnlSag.Controls.Add(cmbKategori);

            // Analiz ve Yorum Kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(16, 266),
                Size = new Size(280, 395),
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
                Size = new Size(256, 345)
            };
            pnlOzet.Controls.Add(lblYorum);
            YorumuGuncelle();

            // SOL 3x2 KARŞILAŞTIRMA IZGARASI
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
                                     "• Neden? Aşındırma (Orijinal - Erosion) göz, kaş ve dudak konturlarını yumuşak ten dokusunu bozmadan belirginleştirir. Canny ise tek piksel inceliğinde temiz yüz hatları çizer.\n\n" +
                                     "• Diğerleri: Sobel ve Prewitt cilt gözeneklerinde çift çizgi (kalın kenar) oluşturabilir.";
                    break;
                case 2:
                    lblYorum.Text = "Seçili Tarz: MİMARİ / GEOMETRİK YAPI\n\n" +
                                     "• En İyi Algoritma: PREWITT & CANNY\n\n" +
                                     "• Neden? Bina cepheleri, pencere çerçeveleri ve dikey-yatay keskin doğrular eşit ağırlıklı gradyan kullanan Prewitt ile çok net ayrışır. Canny ise köşe birleşimlerini koparmadan takip eder.";
                    break;
                case 3:
                    lblYorum.Text = "Seçili Tarz: GÜRÜLTÜLÜ / DOKULU YÜZEY\n\n" +
                                     "• En İyi Algoritma: CANNY\n\n" +
                                     "• Neden? İlk aşamada uyguladığı Gauss yumuşatma filtresi yüksek frekanslı gürültüyü bastırır ve çift eşikleme (Hysteresis) ile sadece gerçek nesne sınırlarını korur.\n\n" +
                                     "• Diğerleri: Bulanık farkı ve Prewitt gürültü noktalarını kenar sanabilir.";
                    break;
                default:
                    lblYorum.Text = "Seçili Tarz: METİN / BELGE VEYA NESNE\n\n" +
                                     "• En İyi Algoritma: BULANIK FARKI & AŞINDIRMA\n\n" +
                                     "• Neden? Yüksek kontrastlı harf ve nesne sınırlarında 'Orijinal - Blur' ile morfolojik aşındırma farkı iç boşlukları temiz tutarak harf dış hatlarını keskin biçimde ortaya çıkarır.";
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

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap yuklenen = new Bitmap(ofd.FileName))
                    {
                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = new Bitmap(yuklenen.Width, yuklenen.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(_orijinalBitmap))
                            g.DrawImage(yuklenen, 0, 0, yuklenen.Width, yuklenen.Height);
                    }
                    pbOrijinal.Image = _orijinalBitmap;
                    pbSobel.Image = null;
                    pbPrewitt.Image = null;
                    pbCanny.Image = null;
                    pbBulanikFark.Image = null;
                    pbAsindirmaFark.Image = null;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            pbOrijinal.Image = null;
            pbSobel.Image = null;
            pbPrewitt.Image = null;
            pbCanny.Image = null;
            pbBulanikFark.Image = null;
            pbAsindirmaFark.Image = null;
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblSobelDurum.Text = "Hazır";
            lblPrewittDurum.Text = "Hazır";
            lblCannyDurum.Text = "Hazır";
            lblBulanikDurum.Text = "Hazır";
            lblAsindirmaDurum.Text = "Hazır";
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
            lblSobelDurum.Text = "...";
            lblPrewittDurum.Text = "...";
            lblCannyDurum.Text = "...";
            lblBulanikDurum.Text = "...";
            lblAsindirmaDurum.Text = "...";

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

                Bitmap sobel = SobelUygula(gri, w, h, stride, esik, out int cSobel);
                Bitmap prewitt = PrewittUygula(gri, w, h, stride, esik, out int cPrewitt);
                Bitmap canny = CannyUygula(gri, w, h, stride, esik, out int cCanny);
                Bitmap bulanik = BulanikFarkiUygula(gri, w, h, stride, esik, out int cBulanik);
                Bitmap asindirma = AsindirmaFarkiUygula(gri, w, h, stride, esik, out int cAsindirma);

                return (sobel, prewitt, canny, bulanik, asindirma, cSobel, cPrewitt, cCanny, cBulanik, cAsindirma);
            });

            kopya.Dispose();
            pbSobel.Image = res.sobel;
            pbPrewitt.Image = res.prewitt;
            pbCanny.Image = res.canny;
            pbBulanikFark.Image = res.bulanik;
            pbAsindirmaFark.Image = res.asindirma;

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
                    int gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1]
                             - 2 * gri[x - 1, y] + 2 * gri[x + 1, y]
                             - gri[x - 1, y + 1] + gri[x + 1, y + 1];
                    int gy = -gri[x - 1, y - 1] - 2 * gri[x, y - 1] - gri[x + 1, y - 1]
                             + gri[x - 1, y + 1] + 2 * gri[x, y + 1] + gri[x + 1, y + 1];
                    int mag = Math.Min(255, (int)Math.Sqrt(gx * gx + gy * gy));
                    byte val = (byte)(mag >= esik ? mag : 0);
                    if (val > 0) sayac++;
                    int idx = y * stride + x * 3;
                    dst[idx] = val; dst[idx + 1] = val; dst[idx + 2] = val;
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
                    int gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1]
                             - gri[x - 1, y] + gri[x + 1, y]
                             - gri[x - 1, y + 1] + gri[x + 1, y + 1];
                    int gy = -gri[x - 1, y - 1] - gri[x, y - 1] - gri[x + 1, y - 1]
                             + gri[x - 1, y + 1] + gri[x, y + 1] + gri[x + 1, y + 1];
                    int mag = Math.Min(255, (int)Math.Sqrt(gx * gx + gy * gy));
                    byte val = (byte)(mag >= esik ? mag : 0);
                    if (val > 0) sayac++;
                    int idx = y * stride + x * 3;
                    dst[idx] = val; dst[idx + 1] = val; dst[idx + 2] = val;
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
                    int gx = -smooth[x - 1, y - 1] + smooth[x + 1, y - 1]
                             - 2 * smooth[x - 1, y] + 2 * smooth[x + 1, y]
                             - smooth[x - 1, y + 1] + smooth[x + 1, y + 1];
                    int gy = -smooth[x - 1, y - 1] - 2 * smooth[x, y - 1] - smooth[x + 1, y - 1]
                             + smooth[x - 1, y + 1] + 2 * smooth[x, y + 1] + smooth[x + 1, y + 1];

                    mag[x, y] = Math.Sqrt(gx * gx + gy * gy);
                    double angle = Math.Atan2(gy, gx) * 180.0 / Math.PI;
                    if (angle < 0) angle += 180.0;

                    if (angle < 22.5 || angle >= 157.5) dir[x, y] = 0;
                    else if (angle < 67.5) dir[x, y] = 1;
                    else if (angle < 112.5) dir[x, y] = 2;
                    else dir[x, y] = 3;
                }
            }

            double[,] nms = new double[w, h];
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    double m = mag[x, y];
                    double n1 = 0, n2 = 0;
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

            double highT = ustEsik * 1.4;
            double lowT = highT * 0.4;
            byte[,] edgeState = new byte[w, h];

            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    if (nms[x, y] >= highT) edgeState[x, y] = 2;
                    else if (nms[x, y] >= lowT) edgeState[x, y] = 1;
                }
            }

            byte[] dst = new byte[stride * h];
            sayac = 0;
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    bool kenar = edgeState[x, y] == 2;
                    if (!kenar && edgeState[x, y] == 1)
                    {
                        for (int j = -1; j <= 1 && !kenar; j++)
                            for (int i = -1; i <= 1; i++)
                                if (edgeState[x + i, y + j] == 2) { kenar = true; break; }
                    }
                    if (kenar)
                    {
                        sayac++;
                        int idx = y * stride + x * 3;
                        dst[idx] = 255; dst[idx + 1] = 255; dst[idx + 2] = 255;
                    }
                }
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
                    int fark = Math.Abs(gri[x, y] - blur) * 4;
                    if (fark > 255) fark = 255;

                    byte val = (byte)(Math.Abs(gri[x, y] - blur) >= minFark ? fark : 0);
                    if (val > 0) sayac++;
                    int idx = y * stride + x * 3;
                    dst[idx] = val; dst[idx + 1] = val; dst[idx + 2] = val;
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
                    dst[idx] = val; dst[idx + 1] = val; dst[idx + 2] = val;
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
    }
}