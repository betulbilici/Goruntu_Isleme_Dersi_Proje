using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta7Odev6 : Form
    {
        private PictureBox pbOrijinal, pbGabor0, pbGabor45, pbGabor90, pbGabor135, pbBirlesikYon;
        private Label lblBoyut, lblDurum0, lblDurum45, lblDurum90, lblDurum135, lblDurumBirlesik;
        private Label lblSigmaDeger, lblLambdaDeger;
        private TrackBar trkSigma, trkLambda;
        private Button btnUygula;

        private Bitmap _orijinalBitmap;
        private bool _islemSuruyor = false;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);

        public Hafta7Odev6()
        {
            Text = "Hafta 7 - Ödev 6 | Gabor Filtresi ile Yönlü Doku ve Kenar Analizi";
            Size = new Size(1340, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 315,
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
                Width = 395,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnHafta8 = FormGezintiYardimcisi.OvalNavButonOlustur("Hafta 8 →", true, 120, 36);
            btnHafta8.Margin = new Padding(8, 0, 0, 0);
            btnHafta8.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta8Odev1());
            pnlNavButonlar.Controls.Add(btnHafta8);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 120, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Form1());
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 5", Color.White, RenkMavi, 110, 36);
            btnOnceki.FlatAppearance.BorderSize = 1;
            btnOnceki.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev5());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 7 • Ödev 6",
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
                Text = "Gabor Filtre Bankası (0°, 45°, 90°, 135°)",
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            Label lblPanelBaslik = new Label
            {
                Text = "GABOR PARAMETRELERİ",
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
            btnUygula.Click += async (s, e) => await GaborUygulaAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 97, 36);
            btnTemizle.Location = new Point(199, 86);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            lblSigmaDeger = new Label
            {
                Text = "Sigma (Zarf Genişliği): 2.0",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 136),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblSigmaDeger);

            trkSigma = new TrackBar
            {
                Location = new Point(16, 158),
                Width = 280,
                Height = 36,
                AutoSize = false,
                Minimum = 10,
                Maximum = 45,
                Value = 20,
                TickFrequency = 5
            };
            trkSigma.Scroll += (s, e) => lblSigmaDeger.Text = $"Sigma (Zarf Genişliği): {trkSigma.Value / 10.0:F1}";
            pnlSag.Controls.Add(trkSigma);

            lblLambdaDeger = new Label
            {
                Text = "Lambda (Dalga Boyu): 6.0",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 200),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblLambdaDeger);

            trkLambda = new TrackBar
            {
                Location = new Point(16, 222),
                Width = 280,
                Height = 36,
                AutoSize = false,
                Minimum = 30,
                Maximum = 120,
                Value = 60,
                TickFrequency = 15
            };
            trkLambda.Scroll += (s, e) => lblLambdaDeger.Text = $"Lambda (Dalga Boyu): {trkLambda.Value / 10.0:F1}";
            pnlSag.Controls.Add(trkLambda);

            Panel pnlBilgi = new Panel
            {
                Location = new Point(16, 268),
                Size = new Size(280, 405),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlBilgi);

            Label lblBilgiBaslik = new Label
            {
                Text = "GABOR FİLTRESİ ANALİZİ",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlBilgi.Controls.Add(lblBilgiBaslik);

            Label lblAciklama = new Label
            {
                Text = string.Join(Environment.NewLine, new[]
                {
                    "• Gabor Çekirdeği:",
                    "  Gauss zarfı ile sinüzoidal düzlem dalganın çarpımından oluşur; hem frekansı hem yönü yakalar.",
                    "",
                    "• 4 Yön Kanalı:",
                    "  0° (Dikey), 45° (Sağ Eğik), 90° (Yatay) ve 135° (Sol Eğik) hatları ayrı ayrı süzer.",
                    "",
                    "• Birleşik Yön Haritası:",
                    "  Kırmızı (0°), Yeşil (45°), Mavi (90°) ve Sarı (135°) renkleriyle baskın doku yönünü gösterir."
                }),
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(256, 355)
            };
            pnlBilgi.Controls.Add(lblAciklama);

            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(14, 4, 14, 14)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("1. Gabor 0° (Dikey Hatlar)", "Hazır", out pbGabor0, out lblDurum0), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Gabor 45° (Sağ Eğik)", "Hazır", out pbGabor45, out lblDurum45), 2, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Gabor 90° (Yatay Hatlar)", "Hazır", out pbGabor90, out lblDurum90), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Gabor 135° (Sol Eğik)", "Hazır", out pbGabor135, out lblDurum135), 1, 1);
            tblKartlar.Controls.Add(KartOlustur("5. Birleşik Yön Haritası", "Hazır", out pbBirlesikYon, out lblDurumBirlesik), 2, 1);
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            Panel kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = RenkKart,
                Margin = new Padding(5),
                Padding = new Padding(8)
            };

            Panel pnlKartUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 24,
                BackColor = Color.Transparent
            };
            kart.Controls.Add(pnlKartUst);

            lblRozet = new Label
            {
                Text = rozetMetin,
                Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(4, 2, 4, 2)
            };
            pnlKartUst.Controls.Add(lblRozet);

            Label lbl = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Dock = DockStyle.Left,
                AutoSize = true
            };
            pnlKartUst.Controls.Add(lbl);

            pb = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(15, 23, 42)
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
                        // Yüksek çözünürlüklü fotoğrafları hızlı işlem için en fazla 900px'e ölçekle
                        int maxKenar = 900;
                        int yeniW = yuklenen.Width;
                        int yeniH = yuklenen.Height;
                        if (yeniW > maxKenar || yeniH > maxKenar)
                        {
                            double oran = Math.Min((double)maxKenar / yeniW, (double)maxKenar / yeniH);
                            yeniW = (int)(yeniW * oran);
                            yeniH = (int)(yeniH * oran);
                        }

                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = new Bitmap(yeniW, yeniH, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(_orijinalBitmap))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.DrawImage(yuklenen, 0, 0, yeniW, yeniH);
                        }
                    }
                    pbOrijinal.Image = _orijinalBitmap;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    _ = GaborUygulaAsync();
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            pbOrijinal.Image = null;
            pbGabor0.Image = null;
            pbGabor45.Image = null;
            pbGabor90.Image = null;
            pbGabor135.Image = null;
            pbBirlesikYon.Image = null;
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblDurum0.Text = "Hazır";
            lblDurum45.Text = "Hazır";
            lblDurum90.Text = "Hazır";
            lblDurum135.Text = "Hazır";
            lblDurumBirlesik.Text = "Hazır";
        }

        private double[,] GaborKernelOlustur(int boyut, double sigma, double thetaRad, double lambda, double gamma)
        {
            double[,] kernel = new double[boyut, boyut];
            int yari = boyut / 2;
            double toplam = 0;

            for (int y = -yari; y <= yari; y++)
            {
                for (int x = -yari; x <= yari; x++)
                {
                    double xTheta = x * Math.Cos(thetaRad) + y * Math.Sin(thetaRad);
                    double yTheta = -x * Math.Sin(thetaRad) + y * Math.Cos(thetaRad);
                    double gauss = Math.Exp(-(xTheta * xTheta + gamma * gamma * yTheta * yTheta) / (2.0 * sigma * sigma));
                    double sinuzoid = Math.Cos(2.0 * Math.PI * xTheta / lambda);
                    double val = gauss * sinuzoid;
                    kernel[x + yari, y + yari] = val;
                    toplam += val;
                }
            }

            double ort = toplam / (boyut * boyut);
            for (int y = 0; y < boyut; y++)
                for (int x = 0; x < boyut; x++)
                    kernel[x, y] -= ort;

            return kernel;
        }

        private async Task GaborUygulaAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblDurum0.Text = "...";
            lblDurum45.Text = "...";
            lblDurum90.Text = "...";
            lblDurum135.Text = "...";
            lblDurumBirlesik.Text = "...";

            double sigma = trkSigma.Value / 10.0;
            double lambda = trkLambda.Value / 10.0;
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
                    int row = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int i = row + x * 3;
                        gri[x, y] = (byte)(0.114 * src[i] + 0.587 * src[i + 1] + 0.299 * src[i + 2]);
                    }
                }

                int kBoyut = 7;
                int yari = kBoyut / 2;
                double[][,] kerneller = new double[4][,]
                {
                    GaborKernelOlustur(kBoyut, sigma, 0.0, lambda, 0.5),
                    GaborKernelOlustur(kBoyut, sigma, Math.PI / 4.0, lambda, 0.5),
                    GaborKernelOlustur(kBoyut, sigma, Math.PI / 2.0, lambda, 0.5),
                    GaborKernelOlustur(kBoyut, sigma, 3.0 * Math.PI / 4.0, lambda, 0.5)
                };

                byte[][] kanallar = new byte[4][];
                for (int k = 0; k < 4; k++) kanallar[k] = new byte[stride * h];
                byte[] birlesik = new byte[stride * h];

                Color[] yonRenk = new Color[]
                {
                    Color.FromArgb(255, 75, 75),   // 0° - Kırmızı
                    Color.FromArgb(52, 211, 153),  // 45° - Yeşil
                    Color.FromArgb(56, 189, 248),  // 90° - Mavi
                    Color.FromArgb(250, 204, 21)   // 135° - Sarı
                };

                Parallel.For(yari, h - yari, y =>
                {
                    for (int x = yari; x < w - yari; x++)
                    {
                        double maxTepki = 0;
                        int baskinYon = 0;
                        int dIdx = y * stride + x * 3;

                        for (int k = 0; k < 4; k++)
                        {
                            double sum = 0;
                            double[,] ker = kerneller[k];
                            for (int ky = -yari; ky <= yari; ky++)
                                for (int kx = -yari; kx <= yari; kx++)
                                    sum += gri[x + kx, y + ky] * ker[kx + yari, ky + yari];

                            double tepki = Math.Abs(sum);
                            byte val = (byte)Math.Min(255, tepki);
                            kanallar[k][dIdx] = val;
                            kanallar[k][dIdx + 1] = val;
                            kanallar[k][dIdx + 2] = val;

                            if (tepki > maxTepki)
                            {
                                maxTepki = tepki;
                                baskinYon = k;
                            }
                        }

                        if (maxTepki > 25)
                        {
                            double parlaklik = Math.Min(1.0, maxTepki / 160.0);
                            Color c = yonRenk[baskinYon];
                            birlesik[dIdx] = (byte)(c.B * parlaklik);
                            birlesik[dIdx + 1] = (byte)(c.G * parlaklik);
                            birlesik[dIdx + 2] = (byte)(c.R * parlaklik);
                        }
                    }
                });

                Bitmap DiziToBmp(byte[] buf)
                {
                    Bitmap b = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                    BitmapData bd = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                    Marshal.Copy(buf, 0, bd.Scan0, buf.Length);
                    b.UnlockBits(bd);
                    return b;
                }

                return (DiziToBmp(kanallar[0]), DiziToBmp(kanallar[1]), DiziToBmp(kanallar[2]), DiziToBmp(kanallar[3]), DiziToBmp(birlesik));
            });

            kopya.Dispose();
            pbGabor0.Image = res.Item1;
            pbGabor45.Image = res.Item2;
            pbGabor90.Image = res.Item3;
            pbGabor135.Image = res.Item4;
            pbBirlesikYon.Image = res.Item5;

            lblDurum0.Text = "0°";
            lblDurum45.Text = "45°";
            lblDurum90.Text = "90°";
            lblDurum135.Text = "135°";
            lblDurumBirlesik.Text = "Tamam";

            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }
    }
}