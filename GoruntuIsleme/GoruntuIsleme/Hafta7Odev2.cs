using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta7Odev2 : Form
    {
        private PictureBox pbOrijinal, pbSobelAci, pbCompassAci, pbSkala;
        private Label lblBoyut, lblSobelDurum, lblCompassDurum, lblEsikDeger;
        private TrackBar trkEsik;
        private Button btnUygula;

        private Bitmap _orijinalBitmap;
        private bool _islemSuruyor = false;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);

        public Hafta7Odev2()
        {
            Text = "Hafta 7 - Ödev 2 | Çizgi Açısı Tespiti ve 360° Renk Skalası";
            Size = new Size(1360, 800);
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
                Width = 385,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 3 →", RenkMavi, Color.White, 110, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev3());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Form1());
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 1", Color.White, RenkMavi, 110, 36);
            btnOnceki.FlatAppearance.BorderSize = 1;
            btnOnceki.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev1());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 7 • Ödev 2",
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
                Text = "360° Çizgi Yön Açısı Renklendirme (Sobel & Compass)",
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // SAĞ KONTROL PANELİ İÇERİĞİ
            Label lblPanelBaslik = new Label
            {
                Text = "AÇI ANALİZ KONTROLLERİ",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 136, 36);
            btnFotoSec.Location = new Point(16, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnOrnekCiz = StilButon("Örnek Çiz", Color.FromArgb(51, 65, 85), Color.White, 136, 36);
            btnOrnekCiz.Location = new Point(160, 42);
            btnOrnekCiz.Click += BtnOrnekCiz_Click;
            pnlSag.Controls.Add(btnOrnekCiz);

            btnUygula = StilButon("Renklendir", RenkMavi, Color.White, 175, 36);
            btnUygula.Location = new Point(16, 86);
            btnUygula.Click += async (s, e) => await AcilariHesaplaAsync();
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
                Text = "Kenar Eşik Değeri: 45",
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
                Minimum = 15,
                Maximum = 160,
                Value = 45,
                TickFrequency = 15
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Kenar Eşik Değeri: {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            // Bilgi Kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(16, 204),
                Size = new Size(280, 455),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "360° YÖN AÇISI MANTIĞI",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            Label lblAciklama = new Label
            {
                Text = "• 10° Adımlı 36 Renk Dilimi:\n" +
                       "  0° – 360° arasındaki her 10°'lik yön dilimi HSV renk çemberinden ayrı bir renge eşlenir.\n\n" +
                       "• Sobel Yön Açısı:\n" +
                       "  θ = atan2(Gy, Gx) formülü ile her kenar pikselinin tam gradyan açısı hesaplanır.\n\n" +
                       "• Compass (8 Yön) Açısı:\n" +
                       "  0°, 45°, 90°, 135°, 180°, 225°, 270°, 315° yönlü 8 matristen en yüksek tepkiyi veren matrisin yönü seçilir.\n\n" +
                       "• Sol alttaki grafikten hangi rengin kaç dereceye denk geldiğini okuyabilirsiniz.",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(256, 405)
            };
            pnlOzet.Controls.Add(lblAciklama);

            // SOL 2x2 ALAN (3 Görüntü + 1 Açı Renk Skalası Grafiği)
            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(14, 4, 14, 14)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("Orijinal Yapı Görüntüsü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("Sobel Yön Açısı (0°–360°)", "Hazır", out pbSobelAci, out lblSobelDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("Compass 8-Yön Açısı", "Hazır", out pbCompassAci, out lblCompassDurum), 0, 1);

            Panel kartSkala = KartOlustur("360° Açı – Renk Referans Grafiği (10° Adımlı)", "36 Dilim", out pbSkala, out _);
            pbSkala.Paint += PbSkala_Paint;
            tblKartlar.Controls.Add(kartSkala, 1, 1);
        }

        // 360 derece 10'ar derece adımlı renk grafiği ve dairesel pusula çizimi
        private void PbSkala_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(15, 23, 42));

            int w = pbSkala.ClientSize.Width;
            int h = pbSkala.ClientSize.Height;
            if (w < 60 || h < 60) return;

            // Sol tarafta dairesel 360° açı çemberi
            int cap = Math.Min(w / 2 - 20, h - 36);
            int cx = cap / 2 + 16;
            int cy = h / 2;
            Rectangle rect = new Rectangle(cx - cap / 2, cy - cap / 2, cap, cap);

            for (int deg = 0; deg < 360; deg += 10)
            {
                using (SolidBrush br = new SolidBrush(AciToRenk(deg + 5)))
                {
                    // Ekran koordinatında saat yönü tersine 0° sağ, 90° yukarı olacak şekilde çizim
                    g.FillPie(br, rect, -deg - 10, 10);
                }
            }
            using (SolidBrush icBos = new SolidBrush(Color.FromArgb(15, 23, 42)))
                g.FillEllipse(icBos, cx - cap / 4, cy - cap / 4, cap / 2, cap / 2);

            using (Font f = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (Brush beyaz = new SolidBrush(Color.White))
            {
                g.DrawString("0°", f, beyaz, cx + cap / 2 + 4, cy - 8);
                g.DrawString("90°", f, beyaz, cx - 12, cy - cap / 2 - 16);
                g.DrawString("180°", f, beyaz, cx - cap / 2 - 22, cy - 8);
                g.DrawString("270°", f, beyaz, cx - 16, cy + cap / 2 + 2);
            }

            // Sağ tarafta 36 adet 10° adımlı tablo/bar grafiği
            int listX = cx + cap / 2 + 36;
            int listW = w - listX - 12;
            if (listW < 90) return;

            int sutunSayisi = 2;
            int satirSayisi = 18;
            int colW = listW / sutunSayisi;
            int rowH = Math.Max(11, (h - 20) / satirSayisi);

            using (Font fKucuk = new Font("Segoe UI", 7.3f, FontStyle.Bold))
            using (Brush yazi = new SolidBrush(Color.FromArgb(226, 232, 240)))
            {
                for (int i = 0; i < 36; i++)
                {
                    int col = i / satirSayisi;
                    int row = i % satirSayisi;
                    int deg = i * 10;
                    int bx = listX + col * colW;
                    int by = 10 + row * rowH;

                    using (SolidBrush renkKutusu = new SolidBrush(AciToRenk(deg + 5)))
                        g.FillRectangle(renkKutusu, bx, by + 2, 16, rowH - 3);

                    g.DrawString($"{deg}°-{deg + 10}°", fKucuk, yazi, bx + 20, by);
                }
            }
        }

        private static Color AciToRenk(double derece)
        {
            derece = ((derece % 360) + 360) % 360;
            int dilim = (int)(derece / 10.0) * 10; // 10 derecelik adımlara yuvarla
            double h = dilim;
            double s = 1.0, v = 1.0;

            int hi = (int)Math.Floor(h / 60.0) % 6;
            double f = (h / 60.0) - Math.Floor(h / 60.0);
            int p = (int)(255 * v * (1 - s));
            int q = (int)(255 * v * (1 - f * s));
            int t = (int)(255 * v * (1 - (1 - f) * s));
            int val = (int)(255 * v);

            switch (hi)
            {
                case 0: return Color.FromArgb(val, t, p);
                case 1: return Color.FromArgb(q, val, p);
                case 2: return Color.FromArgb(p, val, t);
                case 3: return Color.FromArgb(p, q, val);
                case 4: return Color.FromArgb(t, p, val);
                default: return Color.FromArgb(val, p, q);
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
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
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
                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = new Bitmap(yuklenen.Width, yuklenen.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(_orijinalBitmap))
                            g.DrawImage(yuklenen, 0, 0, yuklenen.Width, yuklenen.Height);
                    }
                    pbOrijinal.Image = _orijinalBitmap;
                    pbSobelAci.Image = null;
                    pbCompassAci.Image = null;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                }
            }
        }

        // Çelik konstrüksiyon benzeri çok açılı örnek kafes yapısı üretir
        private void BtnOrnekCiz_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = new Bitmap(600, 420, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(_orijinalBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(20, 24, 32));
                using (Pen kiris = new Pen(Color.White, 6f))
                using (Pen capraz = new Pen(Color.FromArgb(220, 220, 220), 4f))
                {
                    // Yatay ve dikey ana kirişler
                    g.DrawRectangle(kiris, 60, 70, 480, 280);
                    g.DrawLine(kiris, 60, 210, 540, 210);
                    for (int x = 180; x <= 420; x += 120)
                        g.DrawLine(kiris, x, 70, x, 350);

                    // Farklı açılarda çelik çapraz bağlantılar
                    g.DrawLine(capraz, 60, 70, 180, 210);
                    g.DrawLine(capraz, 180, 70, 300, 210);
                    g.DrawLine(capraz, 420, 70, 300, 210);
                    g.DrawLine(capraz, 540, 70, 420, 210);
                    g.DrawLine(capraz, 60, 350, 180, 210);
                    g.DrawLine(capraz, 300, 350, 180, 210);
                    g.DrawLine(capraz, 300, 350, 420, 210);
                    g.DrawLine(capraz, 540, 350, 420, 210);
                    g.DrawEllipse(kiris, 245, 155, 110, 110);
                }
            }
            pbOrijinal.Image = _orijinalBitmap;
            pbSobelAci.Image = null;
            pbCompassAci.Image = null;
            lblBoyut.Text = "600×420";
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            pbOrijinal.Image = null;
            pbSobelAci.Image = null;
            pbCompassAci.Image = null;
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblSobelDurum.Text = "Hazır";
            lblCompassDurum.Text = "Hazır";
        }

        private async Task AcilariHesaplaAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin veya 'Örnek Kafes Çiz' butonuna basın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblSobelDurum.Text = "Hesaplanıyor...";
            lblCompassDurum.Text = "Hesaplanıyor...";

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

                // 1. SOBEL 0-360 DERECE AÇI RENKLENDİRME
                byte[] sobelDst = new byte[stride * h];
                int sobelSayac = 0;
                for (int y = 1; y < h - 1; y++)
                {
                    for (int x = 1; x < w - 1; x++)
                    {
                        int gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1]
                                 - 2 * gri[x - 1, y] + 2 * gri[x + 1, y]
                                 - gri[x - 1, y + 1] + gri[x + 1, y + 1];
                        int gy = gri[x - 1, y - 1] + 2 * gri[x, y - 1] + gri[x + 1, y - 1]
                                 - gri[x - 1, y + 1] - 2 * gri[x, y + 1] - gri[x + 1, y + 1];

                        double mag = Math.Sqrt(gx * gx + gy * gy);
                        if (mag >= esik)
                        {
                            sobelSayac++;
                            double derece = Math.Atan2(gy, gx) * 180.0 / Math.PI;
                            if (derece < 0) derece += 360.0;
                            Color c = AciToRenk(derece);
                            int idx = y * stride + x * 3;
                            sobelDst[idx] = c.B; sobelDst[idx + 1] = c.G; sobelDst[idx + 2] = c.R;
                        }
                    }
                }

                // 2. COMPASS (8 YÖNLÜ) AÇI RENKLENDİRME
                int[,] compassMatrisler = {
                    { -1, -1,  1, -1, -2,  1, -1, -1,  1 }, // 0°
                    { -1,  1,  1, -1, -2,  1, -1, -1,  1 }, // 45°
                    {  1,  1,  1, -1, -2,  1, -1, -1, -1 }, // 90°
                    {  1,  1,  1,  1, -2, -1,  1, -1, -1 }, // 135°
                    {  1, -1, -1,  1, -2, -1,  1, -1, -1 }, // 180°
                    {  1, -1, -1,  1, -2, -1,  1,  1, -1 }, // 225°
                    { -1, -1, -1, -1, -2, -1,  1,  1,  1 }, // 270°
                    { -1, -1,  1, -1, -2,  1,  1,  1,  1 }  // 315°
                };
                int[] yonAcilari = { 0, 45, 90, 135, 180, 225, 270, 315 };

                byte[] compassDst = new byte[stride * h];
                int compassSayac = 0;
                for (int y = 1; y < h - 1; y++)
                {
                    for (int x = 1; x < w - 1; x++)
                    {
                        int maxG = 0;
                        int enIyiYon = 0;
                        for (int m = 0; m < 8; m++)
                        {
                            int gVal = Math.Abs(
                                gri[x - 1, y - 1] * compassMatrisler[m, 0] +
                                gri[x, y - 1] * compassMatrisler[m, 1] +
                                gri[x + 1, y - 1] * compassMatrisler[m, 2] +
                                gri[x - 1, y] * compassMatrisler[m, 3] +
                                gri[x, y] * compassMatrisler[m, 4] +
                                gri[x + 1, y] * compassMatrisler[m, 5] +
                                gri[x - 1, y + 1] * compassMatrisler[m, 6] +
                                gri[x, y + 1] * compassMatrisler[m, 7] +
                                gri[x + 1, y + 1] * compassMatrisler[m, 8]);

                            if (gVal > maxG)
                            {
                                maxG = gVal;
                                enIyiYon = m;
                            }
                        }

                        if (maxG >= esik * 2)
                        {
                            compassSayac++;
                            Color c = AciToRenk(yonAcilari[enIyiYon]);
                            int idx = y * stride + x * 3;
                            compassDst[idx] = c.B; compassDst[idx + 1] = c.G; compassDst[idx + 2] = c.R;
                        }
                    }
                }

                return (BytesToBitmap(sobelDst, w, h, stride), BytesToBitmap(compassDst, w, h, stride), sobelSayac, compassSayac);
            });

            kopya.Dispose();
            pbSobelAci.Image = res.Item1;
            pbCompassAci.Image = res.Item2;
            lblSobelDurum.Text = $"{res.Item3:N0} px";
            lblCompassDurum.Text = $"{res.Item4:N0} px";

            btnUygula.Enabled = true;
            _islemSuruyor = false;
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