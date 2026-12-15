using System;
using System.Drawing;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev3 : Form
    {
        private PictureBox pbOrijinal, pbAra, pbKirpilmis, pbNormalize;
        private Label lblBoyut, lblAraDurum, lblKirpilmisDurum, lblNormalizeDurum;
        private Label lblOzet;
        private ComboBox cmbAlgoritma, cmbMatrisBoyut;
        private TrackBar trkKatsayi;
        private Label lblKatsayiDeger;
        private Bitmap _orijinalBitmap;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta6Odev3()
        {
            Text = "Hafta 6 - Ödev 3 | Normalizasyonlu Netleştirme Sistemi";
            Size = new Size(1280, 780);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            // 1. ÖNCE SAĞ KONTROL PANELİ
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 310,
                BackColor = Color.White,
                Padding = new Padding(18)
            };
            Controls.Add(pnlSag);

            // 2. SONRA ÜST BAŞLIK BARI
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = RenkArkaPlan,
                Padding = new Padding(16, 14, 16, 10)
            };
            Controls.Add(pnlUst);

            // Sağ üst navigasyon butonları
            FlowLayoutPanel pnlNavButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 270,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 4 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev4());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 125, 36);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Form1());
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            // Sol üst rozet ve başlık
            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 3",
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
                Text = "Dinamik Normalizasyonlu Netleştirme",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // SAĞ KONTROL PANELİ İÇERİĞİ
            Label lblPanelBaslik = new Label
            {
                Text = "GÖRÜNTÜ VE İŞLEMLER",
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

            Button btnUygula = StilButon("Netleştir", RenkMavi, Color.White, 168, 36);
            btnUygula.Location = new Point(18, 90);
            btnUygula.Click += BtnUygula_Click;
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 94, 36);
            btnTemizle.Location = new Point(194, 90);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            Label lblAlg = new Label { Text = "Netleştirme Yöntemi:", ForeColor = RenkMetinGri, Location = new Point(18, 142), AutoSize = true };
            pnlSag.Controls.Add(lblAlg);

            cmbAlgoritma = new ComboBox
            {
                Location = new Point(18, 164),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbAlgoritma.Items.AddRange(new object[]
            {
                "Çekirdek Matris (Konvolüsyon)",
                "Mean Filtresi + Kenar Ekleme",
                "Median Filtresi + Kenar Ekleme",
                "Gauss Filtresi + Kenar Ekleme"
            });
            cmbAlgoritma.SelectedIndex = 0;
            pnlSag.Controls.Add(cmbAlgoritma);

            Label lblMatris = new Label { Text = "Bulanıklaştırma Matris Boyutu:", ForeColor = RenkMetinGri, Location = new Point(18, 204), AutoSize = true };
            pnlSag.Controls.Add(lblMatris);

            cmbMatrisBoyut = new ComboBox
            {
                Location = new Point(18, 226),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMatrisBoyut.Items.AddRange(new object[] { "3 x 3", "5 x 5", "7 x 7" });
            cmbMatrisBoyut.SelectedIndex = 0;
            pnlSag.Controls.Add(cmbMatrisBoyut);

            lblKatsayiDeger = new Label { Text = "Ölçekleme Katsayısı (k): 1.0", ForeColor = RenkMetinKoyu, Location = new Point(18, 268), AutoSize = true };
            pnlSag.Controls.Add(lblKatsayiDeger);

            trkKatsayi = new TrackBar
            {
                Location = new Point(18, 290),
                Width = 270,
                Minimum = 2,
                Maximum = 25,
                Value = 10,
                TickFrequency = 2
            };
            trkKatsayi.Scroll += (s, e) => lblKatsayiDeger.Text = $"Ölçekleme Katsayısı (k): {trkKatsayi.Value / 10.0:F1}";
            pnlSag.Controls.Add(trkKatsayi);

            // SAĞ ALT ANALİZ ÖZETİ KARTI
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 355),
                Size = new Size(270, 290),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "NORMALİZASYON ANALİZİ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "• Ham Min Değeri (a) : -\n" +
                       "• Ham Max Değeri (b) : -\n" +
                       "• Hedef Alt Sınır (c) : -\n" +
                       "• Hedef Üst Sınır (d) : -\n\n" +
                       "Fotoğraf seçip 'Netleştir' butonuna basın.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 42),
                Size = new Size(246, 235)
            };
            pnlOzet.Controls.Add(lblOzet);

            // SOL 2x2 GÖRÜNTÜ KARTLARI
            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(16, 4, 16, 16)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("Ara Katman (Bulanık / Kenar)", "Hazır", out pbAra, out lblAraDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("Kırpılmış Sonuç (0–255)", "Clamp", out pbKirpilmis, out lblKirpilmisDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("Normalize Edilmiş Sonuç", "Dinamik", out pbNormalize, out lblNormalizeDurum), 1, 1);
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

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _orijinalBitmap = new Bitmap(ofd.FileName);
                    pbOrijinal.Image = _orijinalBitmap;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            pbOrijinal.Image = null;
            pbAra.Image = null;
            pbKirpilmis.Image = null;
            pbNormalize.Image = null;
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            int matrisBoyut = cmbMatrisBoyut.SelectedIndex == 0 ? 3 : (cmbMatrisBoyut.SelectedIndex == 1 ? 5 : 7);
            double k = trkKatsayi.Value / 10.0;

            int[,,] hamSonuc = new int[w, h, 3];
            Bitmap araBitmap = new Bitmap(w, h);

            int secim = cmbAlgoritma.SelectedIndex;
            if (secim == 0)
            {
                int[] matris = { 0, -2, 0, -2, 11, -2, 0, -2, 0 };
                int matrisToplami = 3;
                lblAraDurum.Text = "3x3 Çekirdek Matris";

                for (int x = 0; x < w; x++)
                {
                    for (int y = 0; y < h; y++)
                    {
                        if (x == 0 || y == 0 || x == w - 1 || y == h - 1)
                        {
                            Color c = _orijinalBitmap.GetPixel(x, y);
                            hamSonuc[x, y, 0] = c.R;
                            hamSonuc[x, y, 1] = c.G;
                            hamSonuc[x, y, 2] = c.B;
                            araBitmap.SetPixel(x, y, c);
                            continue;
                        }

                        int tR = 0, tG = 0, tB = 0, idx = 0;
                        for (int i = -1; i <= 1; i++)
                        {
                            for (int j = -1; j <= 1; j++)
                            {
                                Color c = _orijinalBitmap.GetPixel(x + i, y + j);
                                tR += c.R * matris[idx];
                                tG += c.G * matris[idx];
                                tB += c.B * matris[idx];
                                idx++;
                            }
                        }
                        hamSonuc[x, y, 0] = tR / matrisToplami;
                        hamSonuc[x, y, 1] = tG / matrisToplami;
                        hamSonuc[x, y, 2] = tB / matrisToplami;
                        araBitmap.SetPixel(x, y, Color.FromArgb(Clamp(tR / matrisToplami), Clamp(tG / matrisToplami), Clamp(tB / matrisToplami)));
                    }
                }
            }
            else
            {
                Bitmap bulanik = Bulaniklastir(_orijinalBitmap, secim, matrisBoyut);
                araBitmap = bulanik;
                lblAraDurum.Text = $"{cmbAlgoritma.SelectedItem.ToString().Split('+')[0].Trim()} ({matrisBoyut}x{matrisBoyut})";

                for (int x = 0; x < w; x++)
                {
                    for (int y = 0; y < h; y++)
                    {
                        Color orig = _orijinalBitmap.GetPixel(x, y);
                        Color blur = bulanik.GetPixel(x, y);

                        int kenarR = orig.R - blur.R;
                        int kenarG = orig.G - blur.G;
                        int kenarB = orig.B - blur.B;

                        hamSonuc[x, y, 0] = (int)Math.Round(orig.R + k * kenarR);
                        hamSonuc[x, y, 1] = (int)Math.Round(orig.G + k * kenarG);
                        hamSonuc[x, y, 2] = (int)Math.Round(orig.B + k * kenarB);
                    }
                }
            }

            pbAra.Image = araBitmap;

            Bitmap kirpilmisBmp = new Bitmap(w, h);
            int minDeger = int.MaxValue;
            int maxDeger = int.MinValue;

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    int r = hamSonuc[x, y, 0];
                    int g = hamSonuc[x, y, 1];
                    int b = hamSonuc[x, y, 2];

                    minDeger = Math.Min(minDeger, Math.Min(r, Math.Min(g, b)));
                    maxDeger = Math.Max(maxDeger, Math.Max(r, Math.Max(g, b)));

                    kirpilmisBmp.SetPixel(x, y, Color.FromArgb(Clamp(r), Clamp(g), Clamp(b)));
                }
            }
            pbKirpilmis.Image = kirpilmisBmp;

            int a = minDeger;
            int bMax = maxDeger;
            int cHedef = (a < 0) ? 0 : a;
            int dHedef = (bMax > 255) ? 255 : bMax;

            Bitmap normalizeBmp = new Bitmap(w, h);
            bool normalizasyonGerekli = (a < 0 || bMax > 255) && (bMax > a);

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    int r = hamSonuc[x, y, 0];
                    int g = hamSonuc[x, y, 1];
                    int b = hamSonuc[x, y, 2];

                    if (normalizasyonGerekli)
                    {
                        r = (int)Math.Round((r - a) * (double)(dHedef - cHedef) / (bMax - a) + cHedef);
                        g = (int)Math.Round((g - a) * (double)(dHedef - cHedef) / (bMax - a) + cHedef);
                        b = (int)Math.Round((b - a) * (double)(dHedef - cHedef) / (bMax - a) + cHedef);
                    }

                    normalizeBmp.SetPixel(x, y, Color.FromArgb(Clamp(r), Clamp(g), Clamp(b)));
                }
            }

            pbNormalize.Image = normalizeBmp;
            lblNormalizeDurum.Text = $"[{cHedef} – {dHedef}]";

            string durumNotu = normalizasyonGerekli
                ? $"Sınır aşımı tespit edildi.\n[{a}, {bMax}] aralığı\n[{cHedef}, {dHedef}] aralığına normalize edildi."
                : "Değerler [0–255] içinde kaldığı için normalizasyon uygulanmadı.";

            lblOzet.Text = $"• Ham Min Değeri (a) : {a}\n" +
                           $"• Ham Max Değeri (b) : {bMax}\n" +
                           $"• Hedef Alt Sınır (c) : {cHedef}\n" +
                           $"• Hedef Üst Sınır (d) : {dHedef}\n\n" +
                           durumNotu;
        }

        private Bitmap Bulaniklastir(Bitmap kaynak, int tip, int boyut)
        {
            int w = kaynak.Width, h = kaynak.Height;
            Bitmap cikis = new Bitmap(w, h);
            int yari = boyut / 2;

            double[,] gauss = new double[boyut, boyut];
            double gaussToplam = 0;
            double sigma = boyut / 3.0;
            for (int i = -yari; i <= yari; i++)
            {
                for (int j = -yari; j <= yari; j++)
                {
                    double val = Math.Exp(-(i * i + j * j) / (2 * sigma * sigma));
                    gauss[i + yari, j + yari] = val;
                    gaussToplam += val;
                }
            }

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (tip == 2)
                    {
                        int kapasite = boyut * boyut;
                        int[] rDizi = new int[kapasite];
                        int[] gDizi = new int[kapasite];
                        int[] bDizi = new int[kapasite];
                        int sayac = 0;

                        for (int i = -yari; i <= yari; i++)
                        {
                            for (int j = -yari; j <= yari; j++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int ny = Math.Min(h - 1, Math.Max(0, y + j));
                                Color c = kaynak.GetPixel(nx, ny);
                                rDizi[sayac] = c.R;
                                gDizi[sayac] = c.G;
                                bDizi[sayac] = c.B;
                                sayac++;
                            }
                        }
                        Array.Sort(rDizi);
                        Array.Sort(gDizi);
                        Array.Sort(bDizi);
                        int orta = kapasite / 2;
                        cikis.SetPixel(x, y, Color.FromArgb(rDizi[orta], gDizi[orta], bDizi[orta]));
                    }
                    else
                    {
                        double tR = 0, tG = 0, tB = 0;
                        double bolen = (tip == 3) ? gaussToplam : (boyut * boyut);

                        for (int i = -yari; i <= yari; i++)
                        {
                            for (int j = -yari; j <= yari; j++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int ny = Math.Min(h - 1, Math.Max(0, y + j));
                                Color c = kaynak.GetPixel(nx, ny);
                                double agirlik = (tip == 3) ? gauss[i + yari, j + yari] : 1.0;

                                tR += c.R * agirlik;
                                tG += c.G * agirlik;
                                tB += c.B * agirlik;
                            }
                        }
                        cikis.SetPixel(x, y, Color.FromArgb(Clamp((int)(tR / bolen)), Clamp((int)(tG / bolen)), Clamp((int)(tB / bolen))));
                    }
                }
            }
            return cikis;
        }

        private int Clamp(int deger) => deger < 0 ? 0 : (deger > 255 ? 255 : deger);
    }
}