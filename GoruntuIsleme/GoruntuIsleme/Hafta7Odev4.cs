using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta7Odev4 : Form
    {
        private PictureBox pbOrijinal, pbCompass, pbKirsch, pbRobinson;
        private Label lblBoyut, lblCompassDurum, lblKirschDurum, lblRobinsonDurum, lblEsikDeger;
        private TrackBar trkEsik;
        private ComboBox cmbRenkModu;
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

        private readonly Color[] YonRenkleri = new Color[]
        {
            Color.FromArgb(255, 59, 48),   // 0°   - Kırmızı
            Color.FromArgb(255, 149, 0),   // 45°  - Turuncu
            Color.FromArgb(255, 214, 10),  // 90°  - Parlak Sarı
            Color.FromArgb(52, 199, 89),   // 135° - Yeşil
            Color.FromArgb(0, 199, 190),   // 180° - Turkuaz
            Color.FromArgb(0, 122, 255),   // 225° - Mavi
            Color.FromArgb(175, 82, 222),  // 270° - Mor
            Color.FromArgb(255, 45, 85)    // 315° - Pembe
        };

        public Hafta7Odev4()
        {
            Text = "Hafta 7 - Ödev 4 | Compass Algoritması (3 Matris Türü ile Renkli Kenarlar)";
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
                Width = 385,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 5 →", RenkMavi, Color.White, 110, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev5());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Form1());
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 3", Color.White, RenkMavi, 110, 36);
            btnOnceki.FlatAppearance.BorderSize = 1;
            btnOnceki.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev3());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 7 • Ödev 4",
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
                Text = "Compass Algoritması (3 Matris Türü)",
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            Label lblPanelBaslik = new Label
            {
                Text = "COMPASS KONTROLLERİ",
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
            btnUygula.Click += async (s, e) => await CompassMatrisleriUygulaAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 97, 36);
            btnTemizle.Location = new Point(199, 86);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            lblEsikDeger = new Label
            {
                Text = "Kenar Eşik Değeri: 60",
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
                Minimum = 20,
                Maximum = 200,
                Value = 60,
                TickFrequency = 20
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Kenar Eşik Değeri: {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            Label lblMod = new Label
            {
                Text = "Çizgi Renklendirme Modu:",
                ForeColor = RenkMetinGri,
                Location = new Point(16, 200),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblMod);

            cmbRenkModu = new ComboBox
            {
                Location = new Point(16, 222),
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRenkModu.Items.AddRange(new object[]
            {
                "8-Yön Açısına Göre Çok Renkli",
                "Yüksek Kontrastlı Altın Sarısı",
                "Yüksek Kontrastlı Neon Turkuaz"
            });
            cmbRenkModu.SelectedIndex = 0;
            cmbRenkModu.SelectedIndexChanged += async (s, e) =>
            {
                if (_orijinalBitmap != null) await CompassMatrisleriUygulaAsync();
            };
            pnlSag.Controls.Add(cmbRenkModu);

            Panel pnlBilgi = new Panel
            {
                Location = new Point(16, 264),
                Size = new Size(280, 410),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlBilgi);

            Label lblBilgiBaslik = new Label
            {
                Text = "3 MATRİS KARŞILAŞTIRMASI",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlBilgi.Controls.Add(lblBilgiBaslik);

            Label lblAciklama = new Label
            {
                Text = "• 1. Klasik Compass Matrisi:\n" +
                       "  -1, -2 ve +1 katsayılarıyla 8 yönde dengeli kenar tepkisi üretir; ince detayları korur.\n\n" +
                       "• 2. Kirsch Matrisi (-3, 0, +5):\n" +
                       "  Kenar yönündeki 3 piksele +5 ağırlık verdiği için en parlak ve en keskin çizgileri çıkarır.\n\n" +
                       "• 3. Robinson Matrisi (-1, 0, +1):\n" +
                       "  0 merkezli simetrik yapısı sayesinde gürültüye karşı daha yumuşak ve temiz hatlar verir.\n\n" +
                       "• Renkler (0°–315°):\n" +
                       "  Kırmızı(0°), Turuncu(45°), Sarı(90°), Yeşil(135°), Turkuaz(180°), Mavi(225°), Mor(270°), Pembe(315°).",
                Font = new Font("Segoe UI", 8.6f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(256, 360)
            };
            pnlBilgi.Controls.Add(lblAciklama);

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

            tblKartlar.Controls.Add(KartOlustur("Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("1. Klasik Compass (8 Matris)", "Hazır", out pbCompass, out lblCompassDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Kirsch Matrisi (8 Matris)", "Hazır", out pbKirsch, out lblKirschDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("3. Robinson Matrisi (8 Matris)", "Hazır", out pbRobinson, out lblRobinsonDurum), 1, 1);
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
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    _ = CompassMatrisleriUygulaAsync();
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            pbOrijinal.Image = null;
            pbCompass.Image = null;
            pbKirsch.Image = null;
            pbRobinson.Image = null;
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblCompassDurum.Text = "Hazır";
            lblKirschDurum.Text = "Hazır";
            lblRobinsonDurum.Text = "Hazır";
        }

        private async Task CompassMatrisleriUygulaAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblCompassDurum.Text = "...";
            lblKirschDurum.Text = "...";
            lblRobinsonDurum.Text = "...";

            int esik = trkEsik.Value;
            int renkModu = cmbRenkModu.SelectedIndex;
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

                int[,] matrisCompass = {
                    { -1, -1,  1, -1, -2,  1, -1, -1,  1 },
                    { -1,  1,  1, -1, -2,  1, -1, -1,  1 },
                    {  1,  1,  1, -1, -2,  1, -1, -1, -1 },
                    {  1,  1,  1,  1, -2, -1,  1, -1, -1 },
                    {  1, -1, -1,  1, -2, -1,  1, -1, -1 },
                    {  1, -1, -1,  1, -2, -1,  1,  1, -1 },
                    { -1, -1, -1, -1, -2, -1,  1,  1,  1 },
                    { -1, -1,  1, -1, -2,  1,  1,  1,  1 }
                };

                int[,] matrisKirsch = {
                    { -3, -3,  5, -3,  0,  5, -3, -3,  5 },
                    { -3,  5,  5, -3,  0,  5, -3, -3, -3 },
                    {  5,  5,  5, -3,  0, -3, -3, -3, -3 },
                    {  5,  5, -3,  5,  0, -3, -3, -3, -3 },
                    {  5, -3, -3,  5,  0, -3,  5, -3, -3 },
                    { -3, -3, -3,  5,  0, -3,  5,  5, -3 },
                    { -3, -3, -3, -3,  0, -3,  5,  5,  5 },
                    { -3, -3, -3, -3,  0,  5, -3,  5,  5 }
                };

                int[,] matrisRobinson = {
                    { -1,  0,  1, -1,  0,  1, -1,  0,  1 },
                    {  0,  1,  1, -1,  0,  1, -1, -1,  0 },
                    {  1,  1,  1,  0,  0,  0, -1, -1, -1 },
                    {  1,  1,  0,  1,  0, -1,  0, -1, -1 },
                    {  1,  0, -1,  1,  0, -1,  1,  0, -1 },
                    {  0, -1, -1,  1,  0, -1,  1,  1,  0 },
                    { -1, -1, -1,  0,  0,  0,  1,  1,  1 },
                    { -1, -1,  0, -1,  0,  1,  0,  1,  1 }
                };

                Bitmap bmpCompass = MatrisSetiUygula(gri, w, h, stride, matrisCompass, esik * 2, 220, renkModu, out int c1);
                Bitmap bmpKirsch = MatrisSetiUygula(gri, w, h, stride, matrisKirsch, esik * 5, 650, renkModu, out int c2);
                Bitmap bmpRobinson = MatrisSetiUygula(gri, w, h, stride, matrisRobinson, (int)(esik * 1.5), 180, renkModu, out int c3);

                return (bmpCompass, bmpKirsch, bmpRobinson, c1, c2, c3);
            });

            kopya.Dispose();
            pbCompass.Image = res.bmpCompass;
            pbKirsch.Image = res.bmpKirsch;
            pbRobinson.Image = res.bmpRobinson;

            lblCompassDurum.Text = $"{res.c1:N0} px";
            lblKirschDurum.Text = $"{res.c2:N0} px";
            lblRobinsonDurum.Text = $"{res.c3:N0} px";

            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }

        private Bitmap MatrisSetiUygula(byte[,] gri, int w, int h, int stride, int[,] matris, int minEsik, int normOlcek, int renkModu, out int sayac)
        {
            byte[] dst = new byte[stride * h];
            sayac = 0;

            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int p1 = gri[x - 1, y - 1], p2 = gri[x, y - 1], p3 = gri[x + 1, y - 1];
                    int p4 = gri[x - 1, y], p5 = gri[x, y], p6 = gri[x + 1, y];
                    int p7 = gri[x - 1, y + 1], p8 = gri[x, y + 1], p9 = gri[x + 1, y + 1];

                    int gm = 0;
                    int enIyiYon = 0;

                    for (int i = 0; i < 8; i++)
                    {
                        int g = Math.Abs(
                            p1 * matris[i, 0] + p2 * matris[i, 1] + p3 * matris[i, 2] +
                            p4 * matris[i, 3] + p5 * matris[i, 4] + p6 * matris[i, 5] +
                            p7 * matris[i, 6] + p8 * matris[i, 7] + p9 * matris[i, 8]);

                        if (g > gm)
                        {
                            gm = g;
                            enIyiYon = i;
                        }
                    }

                    if (gm >= minEsik)
                    {
                        sayac++;
                        double parlaklik = Math.Min(1.0, Math.Max(0.35, (double)gm / normOlcek));

                        Color temelRenk;
                        if (renkModu == 0) temelRenk = YonRenkleri[enIyiYon];
                        else if (renkModu == 1) temelRenk = Color.FromArgb(255, 230, 0);
                        else temelRenk = Color.FromArgb(0, 240, 255);

                        int idx = y * stride + x * 3;
                        dst[idx] = (byte)(temelRenk.B * parlaklik);
                        dst[idx + 1] = (byte)(temelRenk.G * parlaklik);
                        dst[idx + 2] = (byte)(temelRenk.R * parlaklik);
                    }
                }
            }

            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            Marshal.Copy(dst, 0, data.Scan0, dst.Length);
            bmp.UnlockBits(data);
            return bmp;
        }
    }
}