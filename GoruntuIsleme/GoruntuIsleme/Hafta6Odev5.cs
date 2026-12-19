using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev5 : Form
    {
        private PictureBox pbTuval;
        private Label lblBoyut, lblKoordinat;
        private ComboBox cmbSize, cmbEdge, cmbIntensity, cmbAlgoritma;
        private RadioButton rbShapeDaire, rbShapeKare;
        private RadioButton rbModHover, rbModBoya;

        private Bitmap _orijinalBitmap;
        private Bitmap _netTamBitmap;
        private Bitmap _calismaBitmap;

        private Point _mouseKonum = new Point(-1, -1);
        private bool _mouseIceride = false;
        private bool _cizimYapiliyor = false;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta6Odev5()
        {
            Text = "Hafta 6 - Ödev 5 | Sharpen Tool (Size / Shape / Edge / Intensity)";
            Size = new Size(1340, 810);
            MinimumSize = new Size(1160, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            VarsayilanGorseliYukleVeCalistir();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 356,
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
                Width = 405,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 6 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev6());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 4", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev4());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 5",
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
                Text = "Sharpen Tool (Mouse Takip Eden Netleştirme)",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            int icGen = 320;

            Label lblPanelBaslik = new Label
            {
                Text = "SHARPEN TOOL PROPERTIES",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(18, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 212, 36);
            btnFotoSec.Location = new Point(18, 40);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnSifirla = StilButon("Sıfırla", Color.White, RenkMavi, 100, 36);
            btnSifirla.Location = new Point(238, 40);
            btnSifirla.FlatAppearance.BorderSize = 1;
            btnSifirla.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnSifirla.Click += (s, e) =>
            {
                if (_orijinalBitmap == null) return;
                Bitmap yeniCalisma = (Bitmap)_orijinalBitmap.Clone();
                GorselAtaVeTemizle(pbTuval, yeniCalisma, false);
                _calismaBitmap = yeniCalisma;
                pbTuval.Invalidate();
            };
            pnlSag.Controls.Add(btnSifirla);

            // a) Size (açılır menü)
            Label lblSize = new Label { Text = "Size (px):", ForeColor = RenkMetinKoyu, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(18, 94), Width = 110 };
            cmbSize = new ComboBox { Location = new Point(136, 90), Width = 202, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSize.Items.AddRange(new object[] { 32, 50, 66, 100, 140 });
            cmbSize.SelectedIndex = 2; // 66
            cmbSize.SelectedIndexChanged += (s, e) => pbTuval.Invalidate();
            pnlSag.Controls.AddRange(new Control[] { lblSize, cmbSize });

            // b) Shape (Kare / Daire)
            Label lblShape = new Label { Text = "Shape:", ForeColor = RenkMetinKoyu, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(18, 132), Width = 110 };
            rbShapeDaire = new RadioButton { Text = "Daire", Location = new Point(136, 130), Width = 85, Checked = true, ForeColor = RenkMetinKoyu };
            rbShapeKare = new RadioButton { Text = "Kare", Location = new Point(230, 130), Width = 95, ForeColor = RenkMetinKoyu };
            rbShapeDaire.CheckedChanged += (s, e) => pbTuval.Invalidate();
            rbShapeKare.CheckedChanged += (s, e) => pbTuval.Invalidate();
            pnlSag.Controls.AddRange(new Control[] { lblShape, rbShapeDaire, rbShapeKare });

            // c) Edge (100, 50, 0)
            Label lblEdge = new Label { Text = "Edge:", ForeColor = RenkMetinKoyu, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(18, 170), Width = 110 };
            cmbEdge = new ComboBox { Location = new Point(136, 166), Width = 202, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEdge.Items.AddRange(new object[] { 100, 50, 0 });
            cmbEdge.SelectedIndex = 0; // 100
            cmbEdge.SelectedIndexChanged += (s, e) => pbTuval.Invalidate();
            pnlSag.Controls.AddRange(new Control[] { lblEdge, cmbEdge });

            // d) Intensity
            Label lblIntensity = new Label { Text = "Intensity:", ForeColor = RenkMetinKoyu, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(18, 208), Width = 110 };
            cmbIntensity = new ComboBox { Location = new Point(136, 204), Width = 202, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbIntensity.Items.AddRange(new object[] { 25, 50, 75, 100, 150 });
            cmbIntensity.SelectedIndex = 3; // 100
            cmbIntensity.SelectedIndexChanged += (s, e) => { NetOnbellegiGuncelle(); pbTuval.Invalidate(); };
            pnlSag.Controls.AddRange(new Control[] { lblIntensity, cmbIntensity });

            // e) Algoritma (Matris / Kenar Bulma)
            Label lblAlg = new Label { Text = "Algoritma:", ForeColor = RenkMetinGri, Location = new Point(18, 248), AutoSize = true };
            cmbAlgoritma = new ComboBox { Location = new Point(18, 270), Width = icGen, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAlgoritma.Items.AddRange(new object[]
            {
                "Matris Algoritması (Konvolüsyon)",
                "Kenar Bulma / Unsharp Mask"
            });
            cmbAlgoritma.SelectedIndex = 0;
            cmbAlgoritma.SelectedIndexChanged += (s, e) => { NetOnbellegiGuncelle(); pbTuval.Invalidate(); };
            pnlSag.Controls.AddRange(new Control[] { lblAlg, cmbAlgoritma });

            // Çalışma Modu
            GroupBox grpMod = new GroupBox
            {
                Text = "Uygulama Modu",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(18, 314),
                Size = new Size(icGen, 84)
            };
            pnlSag.Controls.Add(grpMod);

            rbModHover = new RadioButton { Text = "Mouse Takip (Canlı Bölge)", Location = new Point(12, 24), Width = 296, Checked = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbModBoya = new RadioButton { Text = "Sol Tık ile Kalıcı Boya", Location = new Point(12, 50), Width = 296, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbModHover.CheckedChanged += (s, e) => pbTuval.Invalidate();
            grpMod.Controls.AddRange(new Control[] { rbModHover, rbModBoya });

            // Bilgi Kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 414),
                Size = new Size(icGen, 296),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "DURUM VE KURAL ÖZETİ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblKoordinat = new Label
            {
                Text = "Konum: (-, -)\n\n" +
                       "• Size: seçili bölgenin piksel boyutu.\n" +
                       "• Shape: Kare veya Daire.\n" +
                       "• Edge 100: merkezden kenara kademeli azalma.\n" +
                       "• Edge 50: yarıçapın yarısından sonra azalma.\n" +
                       "• Edge 0: sabit/keskin geçiş.\n" +
                       "• Tekerlek: Size değerini değiştirir.",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(icGen - 24, 246)
            };
            pnlOzet.Controls.Add(lblKoordinat);

            // SOL ANA TUVAL KARTI
            Panel pnlSol = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 4, 16, 16) };
            Controls.Add(pnlSol);
            pnlSol.BringToFront();

            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(8), Padding = new Padding(12) };
            pnlSol.Controls.Add(kart);

            Panel pnlKartUst = new Panel { Dock = DockStyle.Top, Height = 28, BackColor = Color.Transparent };
            kart.Controls.Add(pnlKartUst);

            lblBoyut = new Label
            {
                Text = "0×0",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(6, 3, 6, 3)
            };
            pnlKartUst.Controls.Add(lblBoyut);

            Label lblKartBaslik = new Label
            {
                Text = "Sharpen Tool Tuvali (Mouse ile Gezdirin)",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Dock = DockStyle.Left,
                AutoSize = true
            };
            pnlKartUst.Controls.Add(lblKartBaslik);

            pbTuval = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                Cursor = Cursors.Cross
            };
            pbTuval.MouseEnter += (s, e) => { _mouseIceride = true; pbTuval.Invalidate(); };
            pbTuval.MouseLeave += (s, e) => { _mouseIceride = false; pbTuval.Invalidate(); };
            pbTuval.MouseMove += PbTuval_MouseMove;
            pbTuval.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { _cizimYapiliyor = true; KaliciFircaUygula(e.Location); } };
            pbTuval.MouseUp += (s, e) => _cizimYapiliyor = false;
            pbTuval.MouseWheel += (s, e) =>
            {
                int idx = cmbSize.SelectedIndex;
                if (e.Delta > 0 && idx < cmbSize.Items.Count - 1) cmbSize.SelectedIndex = idx + 1;
                else if (e.Delta < 0 && idx > 0) cmbSize.SelectedIndex = idx - 1;
            };
            pbTuval.Paint += PbTuval_Paint;
            kart.Controls.Add(pbTuval);
            pbTuval.BringToFront();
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

        private void VarsayilanGorseliYukleVeCalistir()
        {
            if (_orijinalBitmap != null) return;

            _orijinalBitmap = FircaTestSahnesiOlustur(720, 460);
            _calismaBitmap = (Bitmap)_orijinalBitmap.Clone();
            pbTuval.Image = _calismaBitmap;
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            NetOnbellegiGuncelle();
        }

        private static Bitmap FircaTestSahnesiOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int ufukY = (int)(h * 0.62);

                using (LinearGradientBrush gokyuzu = new LinearGradientBrush(
                    new Rectangle(0, 0, w, ufukY + 1),
                    Color.FromArgb(20, 42, 84),
                    Color.FromArgb(253, 198, 128),
                    LinearGradientMode.Vertical))
                {
                    ColorBlend cb = new ColorBlend(3)
                    {
                        Colors = new[]
                        {
                            Color.FromArgb(20, 42, 84),
                            Color.FromArgb(196, 92, 118),
                            Color.FromArgb(253, 198, 128)
                        },
                        Positions = new[] { 0f, 0.58f, 1f }
                    };
                    gokyuzu.InterpolationColors = cb;
                    g.FillRectangle(gokyuzu, 0, 0, w, ufukY + 1);
                }

                int gunesX = (int)(w * 0.54);
                int gunesY = (int)(ufukY * 0.72);
                using (SolidBrush hale = new SolidBrush(Color.FromArgb(65, 255, 224, 150)))
                    g.FillEllipse(hale, gunesX - 88, gunesY - 88, 176, 176);
                using (SolidBrush gunes = new SolidBrush(Color.FromArgb(255, 246, 204)))
                    g.FillEllipse(gunes, gunesX - 42, gunesY - 42, 84, 84);

                using (SolidBrush bulut = new SolidBrush(Color.FromArgb(85, 255, 240, 230)))
                {
                    g.FillEllipse(bulut, 58, 56, 150, 38);
                    g.FillEllipse(bulut, 110, 42, 110, 34);
                    g.FillEllipse(bulut, 495, 74, 165, 36);
                }

                Point[] daglar =
                {
                    new Point(0, ufukY),
                    new Point(0, ufukY - 68),
                    new Point(115, ufukY - 122),
                    new Point(235, ufukY - 56),
                    new Point(370, ufukY - 148),
                    new Point(510, ufukY - 74),
                    new Point(630, ufukY - 110),
                    new Point(w, ufukY - 64),
                    new Point(w, ufukY)
                };
                using (SolidBrush dagFirca = new SolidBrush(Color.FromArgb(46, 56, 89)))
                    g.FillPolygon(dagFirca, daglar);

                using (LinearGradientBrush su = new LinearGradientBrush(
                    new Rectangle(0, ufukY, w, h - ufukY),
                    Color.FromArgb(30, 64, 98),
                    Color.FromArgb(12, 26, 46),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(su, 0, ufukY, w, h - ufukY);
                }

                for (int y = ufukY + 8; y < h; y += 11)
                {
                    float oran = (y - ufukY) / (float)(h - ufukY);
                    int gen = (int)(180 * (1f - oran * 0.55f));
                    int alpha = Math.Max(25, (int)(155 * (1f - oran)));
                    using (Pen yansima = new Pen(Color.FromArgb(alpha, 255, 206, 145), 3f))
                        g.DrawLine(yansima, gunesX - gen / 2, y, gunesX + gen / 2, y);
                }

                int kuleX = 128;
                Point[] kule =
                {
                    new Point(kuleX - 24, ufukY + 12),
                    new Point(kuleX + 24, ufukY + 12),
                    new Point(kuleX + 14, ufukY - 118),
                    new Point(kuleX - 14, ufukY - 118)
                };
                using (SolidBrush kuleFirca = new SolidBrush(Color.FromArgb(18, 24, 38)))
                    g.FillPolygon(kuleFirca, kule);

                using (SolidBrush isik = new SolidBrush(Color.FromArgb(255, 236, 160)))
                    g.FillRectangle(isik, kuleX - 11, ufukY - 134, 22, 16);

                using (Pen cerceve = new Pen(Color.FromArgb(226, 232, 240), 1.5f))
                    g.DrawRectangle(cerceve, 18, 18, w - 36, h - 36);

                using (Font f = new Font("Segoe UI", 11f, FontStyle.Bold))
                using (SolidBrush yazi = new SolidBrush(Color.FromArgb(220, 241, 245, 249)))
                    g.DrawString("SHARPEN TOOL TEST", f, yazi, 34, h - 46);
            }
            return bmp;
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap yeniOrig;
                    using (Bitmap yuklenen = new Bitmap(ofd.FileName))
                    {
                        yeniOrig = new Bitmap(yuklenen.Width, yuklenen.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(yeniOrig))
                            g.DrawImage(yuklenen, 0, 0, yuklenen.Width, yuklenen.Height);
                    }

                    Bitmap yeniCalisma = (Bitmap)yeniOrig.Clone();
                    GorselAtaVeTemizle(pbTuval, yeniCalisma, false);
                    _calismaBitmap = yeniCalisma;

                    _orijinalBitmap?.Dispose();
                    _orijinalBitmap = yeniOrig;

                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    NetOnbellegiGuncelle();
                }
            }
        }

        private static void GorselAtaVeTemizle(PictureBox pb, Bitmap yeniBmp, bool keepRef)
        {
            Image eski = pb.Image;
            pb.Image = yeniBmp;
            if (!keepRef && !ReferenceEquals(eski, yeniBmp))
                eski?.Dispose();
            pb.Refresh();
        }

        private double SiddetAl() => (cmbIntensity?.SelectedItem is int val ? val : 100) / 100.0;
        private int BoyutAl() => cmbSize?.SelectedItem is int val ? val : 66;
        private int EdgeDegeriAl() => cmbEdge?.SelectedItem is int val ? val : 100;

        private void NetOnbellegiGuncelle()
        {
            if (_orijinalBitmap == null) return;
            _netTamBitmap?.Dispose();
            _netTamBitmap = null;

            double siddet = SiddetAl();
            int w = _orijinalBitmap.Width, h = _orijinalBitmap.Height;
            byte[] src = BitmapOku24(_orijinalBitmap, out int stride);
            byte[] dst = new byte[src.Length];

            if (cmbAlgoritma.SelectedIndex == 0)
            {
                int[] matris = { 0, -2, 0, -2, 11, -2, 0, -2, 0 };
                for (int y = 0; y < h; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = rowOffset + x * 3;
                        if (x == 0 || y == 0 || x == w - 1 || y == h - 1)
                        {
                            dst[idx] = src[idx]; dst[idx + 1] = src[idx + 1]; dst[idx + 2] = src[idx + 2];
                            continue;
                        }
                        int tB = 0, tG = 0, tR = 0, mIdx = 0;
                        for (int j = -1; j <= 1; j++)
                        {
                            int nRow = (y + j) * stride;
                            for (int i = -1; i <= 1; i++)
                            {
                                int nIdx = nRow + (x + i) * 3;
                                int wVal = matris[mIdx++];
                                tB += src[nIdx] * wVal; tG += src[nIdx + 1] * wVal; tR += src[nIdx + 2] * wVal;
                            }
                        }
                        dst[idx] = ClampByte((int)Math.Round(src[idx] + siddet * ((tB / 3.0) - src[idx])));
                        dst[idx + 1] = ClampByte((int)Math.Round(src[idx + 1] + siddet * ((tG / 3.0) - src[idx + 1])));
                        dst[idx + 2] = ClampByte((int)Math.Round(src[idx + 2] + siddet * ((tR / 3.0) - src[idx + 2])));
                    }
                }
            }
            else
            {
                for (int y = 0; y < h; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = rowOffset + x * 3;
                        int tB = 0, tG = 0, tR = 0;
                        for (int j = -1; j <= 1; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int rowOff = ny * stride;
                            for (int i = -1; i <= 1; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = rowOff + nx * 3;
                                tB += src[nIdx]; tG += src[nIdx + 1]; tR += src[nIdx + 2];
                            }
                        }
                        int bB = tB / 9, bG = tG / 9, bR = tR / 9;
                        dst[idx] = ClampByte((int)Math.Round(src[idx] + siddet * (src[idx] - bB)));
                        dst[idx + 1] = ClampByte((int)Math.Round(src[idx + 1] + siddet * (src[idx + 1] - bG)));
                        dst[idx + 2] = ClampByte((int)Math.Round(src[idx + 2] + siddet * (src[idx + 2] - bR)));
                    }
                }
            }

            _netTamBitmap = BitmapYaz24(dst, w, h, stride);
        }

        private void PbTuval_MouseMove(object sender, MouseEventArgs e)
        {
            _mouseKonum = e.Location;
            if (_orijinalBitmap == null) return;

            Point resimNokta = EkranToResim(e.Location, out _, out _, out _);
            lblKoordinat.Text = $"Konum: ({resimNokta.X}, {resimNokta.Y}) | Size: {BoyutAl()} | Edge: {EdgeDegeriAl()}\n\n" +
                                "• Size: seçili bölgenin piksel boyutu.\n" +
                                "• Shape: Kare veya Daire.\n" +
                                "• Edge 100: merkezden kenara kademeli azalma.\n" +
                                "• Edge 50: yarıçapın yarısından sonra azalma.\n" +
                                "• Edge 0: sabit/keskin geçiş.\n" +
                                "• Tekerlek: Size değerini değiştirir.";

            if (rbModBoya.Checked && _cizimYapiliyor)
                KaliciFircaUygula(e.Location);

            pbTuval.Invalidate();
        }

        private static double MesafeAlphaHesapla(int dx, int dy, int yaricap, bool kare, int edge)
        {
            double normDist = kare
                ? Math.Max(Math.Abs(dx), Math.Abs(dy)) / (double)yaricap
                : Math.Sqrt(dx * dx + dy * dy) / (double)yaricap;

            if (normDist >= 1.0) return 0.0;

            if (edge <= 0) return 1.0; // Edge 0: sabit
            if (edge >= 100) return Math.Max(0.0, Math.Min(1.0, 1.0 - normDist)); // Edge 100: merkezden kenara azalma

            // Edge 50: yarıçapın yarısından sonra azalma
            if (normDist <= 0.5) return 1.0;
            return Math.Max(0.0, Math.Min(1.0, (1.0 - normDist) / 0.5));
        }

        private void KaliciFircaUygula(Point ekranNokta)
        {
            if (_calismaBitmap == null || _netTamBitmap == null) return;
            Point merkez = EkranToResim(ekranNokta, out float oran, out _, out _);
            int r = Math.Max(2, (int)Math.Round((BoyutAl() / 2.0) / oran));
            bool kare = rbShapeKare.Checked;
            int edge = EdgeDegeriAl();

            int w = _calismaBitmap.Width, h = _calismaBitmap.Height;
            int minX = Math.Max(0, merkez.X - r);
            int maxX = Math.Min(w - 1, merkez.X + r);
            int minY = Math.Max(0, merkez.Y - r);
            int maxY = Math.Min(h - 1, merkez.Y + r);

            byte[] calBuf = BitmapOku24(_calismaBitmap, out int stride);
            byte[] netBuf = BitmapOku24(_netTamBitmap, out _);

            for (int y = minY; y <= maxY; y++)
            {
                int dy = y - merkez.Y;
                int rowOff = y * stride;
                for (int x = minX; x <= maxX; x++)
                {
                    int dx = x - merkez.X;
                    double alpha = MesafeAlphaHesapla(dx, dy, r, kare, edge);
                    if (alpha <= 0.0) continue;

                    int idx = rowOff + x * 3;
                    calBuf[idx] = ClampByte((int)Math.Round(calBuf[idx] * (1.0 - alpha) + netBuf[idx] * alpha));
                    calBuf[idx + 1] = ClampByte((int)Math.Round(calBuf[idx + 1] * (1.0 - alpha) + netBuf[idx + 1] * alpha));
                    calBuf[idx + 2] = ClampByte((int)Math.Round(calBuf[idx + 2] * (1.0 - alpha) + netBuf[idx + 2] * alpha));
                }
            }

            BitmapYazYerine24(_calismaBitmap, calBuf, stride);
            pbTuval.Invalidate();
        }

        private void PbTuval_Paint(object sender, PaintEventArgs e)
        {
            if (_orijinalBitmap == null || _netTamBitmap == null || !_mouseIceride) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            bool kare = rbShapeKare.Checked;
            int edge = EdgeDegeriAl();

            EkranToResim(_mouseKonum, out float oran, out float offsetX, out float offsetY);
            Point merkez = EkranToResim(_mouseKonum, out _, out _, out _);
            int r = Math.Max(2, (int)Math.Round((BoyutAl() / 2.0) / oran));

            if (rbModHover.Checked)
            {
                using (Bitmap mercekBmp = MercekTamponuOlustur(merkez, r, kare, edge))
                {
                    float drawX = offsetX + (merkez.X - r) * oran;
                    float drawY = offsetY + (merkez.Y - r) * oran;
                    float drawW = mercekBmp.Width * oran;
                    float drawH = mercekBmp.Height * oran;
                    e.Graphics.DrawImage(mercekBmp, drawX, drawY, drawW, drawH);
                }
            }

            float ekranR = Math.Max(4f, r * oran);
            float ekranX = offsetX + merkez.X * oran;
            float ekranY = offsetY + merkez.Y * oran;

            using (Pen disHalka = new Pen(Color.FromArgb(14, 165, 233), 2f))
            using (Pen icHalka = new Pen(Color.White, 1f) { DashStyle = DashStyle.Dash })
            {
                if (kare)
                {
                    e.Graphics.DrawRectangle(disHalka, ekranX - ekranR, ekranY - ekranR, ekranR * 2, ekranR * 2);
                    e.Graphics.DrawRectangle(icHalka, ekranX - ekranR + 2, ekranY - ekranR + 2, (ekranR - 2) * 2, (ekranR - 2) * 2);
                }
                else
                {
                    e.Graphics.DrawEllipse(disHalka, ekranX - ekranR, ekranY - ekranR, ekranR * 2, ekranR * 2);
                    e.Graphics.DrawEllipse(icHalka, ekranX - ekranR + 2, ekranY - ekranR + 2, (ekranR - 2) * 2, (ekranR - 2) * 2);
                }
            }
        }

        private Bitmap MercekTamponuOlustur(Point merkez, int r, bool kare, int edge)
        {
            int w = _calismaBitmap.Width, h = _calismaBitmap.Height;
            int minX = Math.Max(0, merkez.X - r);
            int maxX = Math.Min(w - 1, merkez.X + r);
            int minY = Math.Max(0, merkez.Y - r);
            int maxY = Math.Min(h - 1, merkez.Y + r);

            int patchW = Math.Max(1, maxX - minX + 1);
            int patchH = Math.Max(1, maxY - minY + 1);

            byte[] calBuf = BitmapOku24(_calismaBitmap, out int stride);
            byte[] netBuf = BitmapOku24(_netTamBitmap, out _);

            Bitmap patch = new Bitmap(patchW, patchH, PixelFormat.Format32bppArgb);
            BitmapData data = patch.LockBits(new Rectangle(0, 0, patchW, patchH), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            int pStride = data.Stride;
            byte[] pBuf = new byte[pStride * patchH];

            try
            {
                for (int y = minY; y <= maxY; y++)
                {
                    int dy = y - merkez.Y;
                    int rowOff = y * stride;
                    int pRow = (y - minY) * pStride;
                    for (int x = minX; x <= maxX; x++)
                    {
                        int dx = x - merkez.X;
                        double alpha = MesafeAlphaHesapla(dx, dy, r, kare, edge);
                        int idx = rowOff + x * 3;
                        int pIdx = pRow + (x - minX) * 4;

                        byte b = ClampByte((int)Math.Round(calBuf[idx] * (1.0 - alpha) + netBuf[idx] * alpha));
                        byte g = ClampByte((int)Math.Round(calBuf[idx + 1] * (1.0 - alpha) + netBuf[idx + 1] * alpha));
                        byte rCol = ClampByte((int)Math.Round(calBuf[idx + 2] * (1.0 - alpha) + netBuf[idx + 2] * alpha));

                        pBuf[pIdx] = b;
                        pBuf[pIdx + 1] = g;
                        pBuf[pIdx + 2] = rCol;
                        pBuf[pIdx + 3] = (byte)Math.Round(alpha * 255.0);
                    }
                }
                Marshal.Copy(pBuf, 0, data.Scan0, pBuf.Length);
            }
            finally
            {
                patch.UnlockBits(data);
            }

            return patch;
        }

        private Point EkranToResim(Point ekran, out float oran, out float offsetX, out float offsetY)
        {
            int imgW = _orijinalBitmap.Width, imgH = _orijinalBitmap.Height;
            int boxW = Math.Max(1, pbTuval.ClientSize.Width), boxH = Math.Max(1, pbTuval.ClientSize.Height);

            oran = Math.Min((float)boxW / imgW, (float)boxH / imgH);
            offsetX = (boxW - imgW * oran) / 2f;
            offsetY = (boxH - imgH * oran) / 2f;

            int rx = Math.Min(imgW - 1, Math.Max(0, (int)Math.Round((ekran.X - offsetX) / oran)));
            int ry = Math.Min(imgH - 1, Math.Max(0, (int)Math.Round((ekran.Y - offsetY) / oran)));
            return new Point(rx, ry);
        }

        private static byte[] BitmapOku24(Bitmap bmp, out int stride)
        {
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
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
            BitmapYazYerine24(bmp, buf, stride);
            return bmp;
        }

        private static void BitmapYazYerine24(Bitmap bmp, byte[] buf, int stride)
        {
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                Marshal.Copy(buf, 0, data.Scan0, Math.Min(buf.Length, data.Stride * bmp.Height));
            }
            finally
            {
                bmp.UnlockBits(data);
            }
        }

        private static byte ClampByte(int v) => (byte)(v < 0 ? 0 : (v > 255 ? 255 : v));

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbTuval.Image = null;
                _calismaBitmap?.Dispose();
                _calismaBitmap = null;
                _netTamBitmap?.Dispose();
                _netTamBitmap = null;
                _orijinalBitmap?.Dispose();
                _orijinalBitmap = null;
            }
            base.Dispose(disposing);
        }
    }
}