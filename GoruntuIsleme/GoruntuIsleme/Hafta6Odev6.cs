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
    public class Hafta6Odev6 : Form
    {
        private PictureBox pbTuval;
        private Label lblBoyut, lblDurum, lblOzet;
        private ComboBox cmbBolgeSekli, cmbIcAlgoritma, cmbDisAlgoritma;
        private TrackBar trkYogunluk;
        private Label lblYogunluk;
        private Button btnUygula, btnTersCevir, btnBolgeSifirla;

        private Bitmap _orijinalBitmap;
        private Bitmap _sonucBitmap;
        private bool _islemSuruyor = false;
        private bool _icNetDisBulanik = true;

        // Bölge seçimi durumu (resim koordinatında)
        private Rectangle _dikdortgenBolge = new Rectangle(180, 95, 340, 240);
        private readonly List<Point> _cokgenNoktalar = new List<Point>();
        private bool _surukleniyor = false;
        private Point _baslangicResimNokta;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta6Odev6()
        {
            Text = "Hafta 6 - Ödev 6 | Bölge İçi Netleştirme / Dışı Bulanıklaştırma";
            Size = new Size(1340, 810);
            MinimumSize = new Size(1140, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            VarsayilanSahneyiYukle();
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

            Button btnHafta7 = StilButon("Hafta 7 →", RenkMavi, Color.White, 120, 36);
            btnHafta7.Margin = new Padding(8, 0, 0, 0);
            btnHafta7.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev1());
            pnlNavButonlar.Controls.Add(btnHafta7);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 5", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev5());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 6",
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
                Text = "Bölge Bazlı Netleştirme ve Bulanıklaştırma",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            int icGen = 320;

            Label lblPanelBaslik = new Label
            {
                Text = "BÖLGE VE ALGORİTMA AYARLARI",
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

            btnBolgeSifirla = StilButon("Bölgeyi Sıfırla", Color.White, RenkMavi, 100, 36);
            btnBolgeSifirla.Location = new Point(238, 40);
            btnBolgeSifirla.FlatAppearance.BorderSize = 1;
            btnBolgeSifirla.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnBolgeSifirla.Click += BtnBolgeSifirla_Click;
            pnlSag.Controls.Add(btnBolgeSifirla);

            btnUygula = StilButon("Uygula", RenkMavi, Color.White, 168, 36);
            btnUygula.Location = new Point(18, 84);
            btnUygula.Click += async (s, e) => await UygulaAsync();
            pnlSag.Controls.Add(btnUygula);

            btnTersCevir = StilButon("İç/Dış Değiştir", Color.White, RenkLacivert, 144, 36);
            btnTersCevir.Location = new Point(194, 84);
            btnTersCevir.FlatAppearance.BorderSize = 1;
            btnTersCevir.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnTersCevir.Click += async (s, e) =>
            {
                _icNetDisBulanik = !_icNetDisBulanik;
                await UygulaAsync();
            };
            pnlSag.Controls.Add(btnTersCevir);

            Label lblBolge = new Label { Text = "Bölge Şekli:", ForeColor = RenkMetinGri, Location = new Point(18, 134), AutoSize = true };
            cmbBolgeSekli = new ComboBox { Location = new Point(18, 154), Width = icGen, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBolgeSekli.Items.AddRange(new object[] { "Dikdörtgen Çerçeve", "Çokgen (Poligon Bölge)" });
            cmbBolgeSekli.SelectedIndex = 0;
            cmbBolgeSekli.SelectedIndexChanged += (s, e) => pbTuval.Invalidate();
            pnlSag.Controls.AddRange(new Control[] { lblBolge, cmbBolgeSekli });

            Label lblIc = new Label { Text = "İç Bölge Algoritması:", ForeColor = RenkMetinGri, Location = new Point(18, 190), AutoSize = true };
            cmbIcAlgoritma = new ComboBox { Location = new Point(18, 210), Width = icGen, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbIcAlgoritma.Items.AddRange(new object[]
            {
                "Unsharp Mask (Netleştirme)",
                "Konvolüsyon Matris (Netleştirme)",
                "Sobel Kenar Vurgusu",
                "Gaussian Blur (Bulanık)",
                "Orijinal (Değişiklik Yok)"
            });
            cmbIcAlgoritma.SelectedIndex = 0;
            pnlSag.Controls.AddRange(new Control[] { lblIc, cmbIcAlgoritma });

            Label lblDis = new Label { Text = "Dış Bölge Algoritması:", ForeColor = RenkMetinGri, Location = new Point(18, 246), AutoSize = true };
            cmbDisAlgoritma = new ComboBox { Location = new Point(18, 266), Width = icGen, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDisAlgoritma.Items.AddRange(new object[]
            {
                "Gaussian Blur (Bulanıklaştırma)",
                "Box Blur (Ortalama Bulanık)",
                "Unsharp Mask (Netleştirme)",
                "Sobel Kenar Vurgusu",
                "Orijinal (Değişiklik Yok)"
            });
            cmbDisAlgoritma.SelectedIndex = 0;
            pnlSag.Controls.AddRange(new Control[] { lblDis, cmbDisAlgoritma });

            lblYogunluk = new Label { Text = "Etki Yoğunluğu: 1.3x", ForeColor = RenkMetinKoyu, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(18, 304), AutoSize = true };
            trkYogunluk = new TrackBar { Location = new Point(18, 324), Width = icGen, Height = 34, AutoSize = false, Minimum = 5, Maximum = 25, Value = 13, TickFrequency = 4 };
            trkYogunluk.Scroll += (s, e) => lblYogunluk.Text = $"Etki Yoğunluğu: {trkYogunluk.Value / 10.0:F1}x";
            pnlSag.Controls.AddRange(new Control[] { lblYogunluk, trkYogunluk });

            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 376),
                Size = new Size(icGen, 320),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "KULLANIM VE ÖZET",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "Mod: İç Net / Dış Bulanık\n\n" +
                       "• Dikdörtgen: Sol tıkla sürükleyerek bölge seçin.\n" +
                       "• Çokgen: Sol tıkla köşe ekleyin; sağ tık veya çift tık ile kapatın.\n" +
                       "• 'İç/Dış Değiştir': İç ve dış algoritmaları anında yer değiştirir.\n" +
                       "• Seçili bölgenin sınırına belirgin çizgi çizilir.",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(icGen - 24, 270)
            };
            pnlOzet.Controls.Add(lblOzet);

            Panel pnlSol = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 4, 16, 16) };
            Controls.Add(pnlSol);
            pnlSol.BringToFront();

            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = RenkKart, Margin = new Padding(8), Padding = new Padding(12) };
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

            lblDurum = new Label
            {
                Text = "Hazır",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                BackColor = Color.FromArgb(241, 245, 249),
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(6, 3, 6, 3)
            };
            pnlKartUst.Controls.Add(lblDurum);

            Label lblKartBaslik = new Label
            {
                Text = "Bölge Seçim ve Karşılaştırma Tuvali",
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
            pbTuval.MouseDown += PbTuval_MouseDown;
            pbTuval.MouseMove += PbTuval_MouseMove;
            pbTuval.MouseUp += PbTuval_MouseUp;
            pbTuval.MouseDoubleClick += PbTuval_MouseDoubleClick;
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

        private void VarsayilanSahneyiYukle()
        {
            _orijinalBitmap = OdakSahnesiOlustur(760, 480);
            _dikdortgenBolge = new Rectangle(230, 110, 300, 260);
            _cokgenNoktalar.Clear();
            _cokgenNoktalar.AddRange(new[]
            {
                new Point(380, 95),
                new Point(535, 195),
                new Point(475, 375),
                new Point(285, 375),
                new Point(225, 195)
            });

            pbTuval.Image = (Bitmap)_orijinalBitmap.Clone();
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
        }

        private static Bitmap OdakSahnesiOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (LinearGradientBrush bg = new LinearGradientBrush(
                    new Rectangle(0, 0, w, h),
                    Color.FromArgb(226, 232, 240),
                    Color.FromArgb(148, 163, 184),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillRectangle(bg, 0, 0, w, h);
                }

                for (int x = 24; x < w - 24; x += 48)
                {
                    using (Pen p = new Pen(Color.FromArgb(70, 30, 41, 59), 2f))
                        g.DrawLine(p, x, 24, x + 90, h - 24);
                }

                Rectangle odak = new Rectangle(w / 2 - 140, h / 2 - 125, 280, 250);
                using (SolidBrush kartBr = new SolidBrush(Color.FromArgb(15, 23, 42)))
                    g.FillRectangle(kartBr, odak);

                using (LinearGradientBrush icGrad = new LinearGradientBrush(
                    odak, Color.FromArgb(14, 165, 233), Color.FromArgb(99, 102, 241), 45f))
                {
                    g.FillEllipse(icGrad, odak.X + 45, odak.Y + 35, 190, 180);
                }

                using (Pen halka = new Pen(Color.White, 4f))
                    g.DrawEllipse(halka, odak.X + 75, odak.Y + 65, 130, 120);

                using (Font f = new Font("Segoe UI", 16f, FontStyle.Bold))
                using (SolidBrush yazi = new SolidBrush(Color.White))
                    g.DrawString("ROI FOCUS", f, yazi, odak.X + 74, odak.Y + 112);
            }
            return bmp;
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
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

                    _orijinalBitmap?.Dispose();
                    _orijinalBitmap = yeniOrig;

                    _sonucBitmap?.Dispose();
                    _sonucBitmap = null;

                    pbTuval.Image = (Bitmap)_orijinalBitmap.Clone();
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    BtnBolgeSifirla_Click(sender, e);
                }
            }
        }

        private void BtnBolgeSifirla_Click(object sender, EventArgs e)
        {
            if (_orijinalBitmap == null) return;
            int w = _orijinalBitmap.Width, h = _orijinalBitmap.Height;
            _dikdortgenBolge = new Rectangle((int)(w * 0.25), (int)(h * 0.2), (int)(w * 0.5), (int)(h * 0.6));

            _cokgenNoktalar.Clear();
            _cokgenNoktalar.AddRange(new[]
            {
                new Point(w / 2, (int)(h * 0.18)),
                new Point((int)(w * 0.72), (int)(h * 0.42)),
                new Point((int)(w * 0.63), (int)(h * 0.80)),
                new Point((int)(w * 0.37), (int)(h * 0.80)),
                new Point((int)(w * 0.28), (int)(h * 0.42))
            });
            pbTuval.Invalidate();
        }

        private void PbTuval_MouseDown(object sender, MouseEventArgs e)
        {
            if (_orijinalBitmap == null || _islemSuruyor) return;
            Point rNokta = EkranToResim(e.Location);

            if (cmbBolgeSekli.SelectedIndex == 0)
            {
                if (e.Button == MouseButtons.Left)
                {
                    _surukleniyor = true;
                    _baslangicResimNokta = rNokta;
                    _dikdortgenBolge = new Rectangle(rNokta.X, rNokta.Y, 1, 1);
                    pbTuval.Invalidate();
                }
            }
            else
            {
                if (e.Button == MouseButtons.Left)
                {
                    if (!_surukleniyor && _cokgenNoktalar.Count >= 3 && e.Clicks == 1 && ModifierKeys.HasFlag(Keys.Shift))
                        _cokgenNoktalar.Clear();
                    _cokgenNoktalar.Add(rNokta);
                    pbTuval.Invalidate();
                }
                else if (e.Button == MouseButtons.Right && _cokgenNoktalar.Count >= 3)
                {
                    _ = UygulaAsync();
                }
            }
        }

        private void PbTuval_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_surukleniyor || _orijinalBitmap == null || cmbBolgeSekli.SelectedIndex != 0) return;
            Point rNokta = EkranToResim(e.Location);

            int x = Math.Min(_baslangicResimNokta.X, rNokta.X);
            int y = Math.Min(_baslangicResimNokta.Y, rNokta.Y);
            int w = Math.Max(10, Math.Abs(rNokta.X - _baslangicResimNokta.X));
            int h = Math.Max(10, Math.Abs(rNokta.Y - _baslangicResimNokta.Y));
            _dikdortgenBolge = new Rectangle(x, y, w, h);
            pbTuval.Invalidate();
        }

        private void PbTuval_MouseUp(object sender, MouseEventArgs e)
        {
            if (_surukleniyor)
            {
                _surukleniyor = false;
                _ = UygulaAsync();
            }
        }

        private void PbTuval_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (cmbBolgeSekli.SelectedIndex == 1 && _cokgenNoktalar.Count >= 3)
                _ = UygulaAsync();
        }

        private void PbTuval_Paint(object sender, PaintEventArgs e)
        {
            if (_orijinalBitmap == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            EkranDonusumAl(out float oran, out float offsetX, out float offsetY);

            using (Pen sinirKalem = new Pen(_icNetDisBulanik ? Color.FromArgb(14, 165, 233) : Color.FromArgb(234, 88, 12), 2.5f))
            {
                if (cmbBolgeSekli.SelectedIndex == 0)
                {
                    RectangleF r = new RectangleF(
                        offsetX + _dikdortgenBolge.X * oran,
                        offsetY + _dikdortgenBolge.Y * oran,
                        _dikdortgenBolge.Width * oran,
                        _dikdortgenBolge.Height * oran);
                    e.Graphics.DrawRectangle(sinirKalem, r.X, r.Y, r.Width, r.Height);
                }
                else if (_cokgenNoktalar.Count >= 2)
                {
                    PointF[] pts = new PointF[_cokgenNoktalar.Count];
                    for (int i = 0; i < _cokgenNoktalar.Count; i++)
                        pts[i] = new PointF(offsetX + _cokgenNoktalar[i].X * oran, offsetY + _cokgenNoktalar[i].Y * oran);

                    if (pts.Length >= 3)
                        e.Graphics.DrawPolygon(sinirKalem, pts);
                    else
                        e.Graphics.DrawLine(sinirKalem, pts[0], pts[1]);

                    foreach (PointF p in pts)
                        e.Graphics.FillEllipse(Brushes.White, p.X - 4, p.Y - 4, 8, 8);
                }
            }
        }

        private async Task UygulaAsync()
        {
            if (_islemSuruyor || _orijinalBitmap == null) return;

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            btnTersCevir.Enabled = false;
            lblDurum.Text = "İşleniyor...";

            int icSecim = cmbIcAlgoritma.SelectedIndex;
            int disSecim = cmbDisAlgoritma.SelectedIndex;
            if (!_icNetDisBulanik)
            {
                int tmp = icSecim;
                icSecim = disSecim;
                disSecim = tmp;
            }

            double yogunluk = trkYogunluk.Value / 10.0;
            bool cokgenMod = cmbBolgeSekli.SelectedIndex == 1 && _cokgenNoktalar.Count >= 3;
            Rectangle rect = _dikdortgenBolge;
            Point[] poly = _cokgenNoktalar.ToArray();

            Bitmap kaynak = (Bitmap)_orijinalBitmap.Clone();

            Bitmap sonuc = await Task.Run(() =>
            {
                int w = kaynak.Width, h = kaynak.Height;
                byte[] src = BitmapOku24(kaynak, out int stride);

                byte[] icBuf = AlgoritmaUygula(src, w, h, stride, icSecim, yogunluk);
                byte[] disBuf = AlgoritmaUygula(src, w, h, stride, disSecim, yogunluk);

                bool[,] icMaske = new bool[w, h];
                if (cokgenMod)
                {
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddPolygon(poly);
                        for (int y = 0; y < h; y++)
                            for (int x = 0; x < w; x++)
                                icMaske[x, y] = path.IsVisible(x, y);
                    }
                }
                else
                {
                    for (int y = Math.Max(0, rect.Y); y < Math.Min(h, rect.Bottom); y++)
                        for (int x = Math.Max(0, rect.X); x < Math.Min(w, rect.Right); x++)
                            icMaske[x, y] = true;
                }

                byte[] dst = new byte[src.Length];
                for (int y = 0; y < h; y++)
                {
                    int rowOff = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = rowOff + x * 3;
                        byte[] secili = icMaske[x, y] ? icBuf : disBuf;
                        dst[idx] = secili[idx];
                        dst[idx + 1] = secili[idx + 1];
                        dst[idx + 2] = secili[idx + 2];
                    }
                }

                return BitmapYaz24(dst, w, h, stride);
            });

            kaynak.Dispose();
            _sonucBitmap?.Dispose();
            _sonucBitmap = sonuc;

            Image eski = pbTuval.Image;
            pbTuval.Image = (Bitmap)_sonucBitmap.Clone();
            eski?.Dispose();

            lblOzet.Text = $"Mod: {(_icNetDisBulanik ? "İç Net / Dış Bulanık" : "İç Bulanık / Dış Net")}\n\n" +
                          $"• Şekil: {(cokgenMod ? $"Çokgen ({poly.Length} köşe)" : "Dikdörtgen")}\n" +
                          $"• İç Algoritma: {cmbIcAlgoritma.SelectedItem}\n" +
                          $"• Dış Algoritma: {cmbDisAlgoritma.SelectedItem}\n" +
                          $"• Yoğunluk: {yogunluk:F1}x";

            lblDurum.Text = "Tamamlandı";
            btnUygula.Enabled = true;
            btnTersCevir.Enabled = true;
            _islemSuruyor = false;
            pbTuval.Invalidate();
        }

        private static byte[] AlgoritmaUygula(byte[] src, int w, int h, int stride, int tip, double yogunluk)
        {
            byte[] dst = new byte[src.Length];
            if (tip == 4)
            {
                Buffer.BlockCopy(src, 0, dst, 0, src.Length);
                return dst;
            }

            if (tip == 3)
            {
                int[,] k =
                {
                    { 1,  4,  6,  4, 1 },
                    { 4, 16, 24, 16, 4 },
                    { 6, 24, 36, 24, 6 },
                    { 4, 16, 24, 16, 4 },
                    { 1,  4,  6,  4, 1 }
                };
                int div = 256;
                for (int y = 0; y < h; y++)
                {
                    int rowOff = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int tB = 0, tG = 0, tR = 0;
                        for (int j = -2; j <= 2; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int nRow = ny * stride;
                            for (int i = -2; i <= 2; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int wVal = k[j + 2, i + 2];
                                int nIdx = nRow + nx * 3;
                                tB += src[nIdx] * wVal;
                                tG += src[nIdx + 1] * wVal;
                                tR += src[nIdx + 2] * wVal;
                            }
                        }
                        int idx = rowOff + x * 3;
                        dst[idx] = ClampByte(tB / div);
                        dst[idx + 1] = ClampByte(tG / div);
                        dst[idx + 2] = ClampByte(tR / div);
                    }
                }
                return dst;
            }

            if (tip == 2)
            {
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
                for (int y = 1; y < h - 1; y++)
                {
                    int rowOff = y * stride;
                    for (int x = 1; x < w - 1; x++)
                    {
                        int gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1] - 2 * gri[x - 1, y] + 2 * gri[x + 1, y] - gri[x - 1, y + 1] + gri[x + 1, y + 1];
                        int gy = -gri[x - 1, y - 1] - 2 * gri[x, y - 1] - gri[x + 1, y - 1] + gri[x - 1, y + 1] + 2 * gri[x, y + 1] + gri[x + 1, y + 1];
                        byte mag = ClampByte((int)(Math.Sqrt(gx * gx + gy * gy) * yogunluk));
                        int idx = rowOff + x * 3;
                        dst[idx] = mag; dst[idx + 1] = mag; dst[idx + 2] = mag;
                    }
                }
                return dst;
            }

            byte[] blur = new byte[src.Length];
            for (int y = 0; y < h; y++)
            {
                int rowOff = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int tB = 0, tG = 0, tR = 0, cnt = 0;
                    for (int j = -1; j <= 1; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -1; i <= 1; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;
                            tB += src[nIdx]; tG += src[nIdx + 1]; tR += src[nIdx + 2];
                            cnt++;
                        }
                    }
                    int idx = rowOff + x * 3;
                    blur[idx] = ClampByte(tB / cnt);
                    blur[idx + 1] = ClampByte(tG / cnt);
                    blur[idx + 2] = ClampByte(tR / cnt);
                }
            }

            if (tip == 1)
                return blur;

            for (int y = 0; y < h; y++)
            {
                int rowOff = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idx = rowOff + x * 3;
                    dst[idx] = ClampByte((int)Math.Round(src[idx] + yogunluk * (src[idx] - blur[idx])));
                    dst[idx + 1] = ClampByte((int)Math.Round(src[idx + 1] + yogunluk * (src[idx + 1] - blur[idx + 1])));
                    dst[idx + 2] = ClampByte((int)Math.Round(src[idx + 2] + yogunluk * (src[idx + 2] - blur[idx + 2])));
                }
            }
            return dst;
        }

        private void EkranDonusumAl(out float oran, out float offsetX, out float offsetY)
        {
            int imgW = _orijinalBitmap.Width, imgH = _orijinalBitmap.Height;
            int boxW = Math.Max(1, pbTuval.ClientSize.Width), boxH = Math.Max(1, pbTuval.ClientSize.Height);
            oran = Math.Min((float)boxW / imgW, (float)boxH / imgH);
            offsetX = (boxW - imgW * oran) / 2f;
            offsetY = (boxH - imgH * oran) / 2f;
        }

        private Point EkranToResim(Point ekran)
        {
            EkranDonusumAl(out float oran, out float offsetX, out float offsetY);
            int rx = Math.Min(_orijinalBitmap.Width - 1, Math.Max(0, (int)Math.Round((ekran.X - offsetX) / oran)));
            int ry = Math.Min(_orijinalBitmap.Height - 1, Math.Max(0, (int)Math.Round((ekran.Y - offsetY) / oran)));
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
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                Marshal.Copy(buf, 0, data.Scan0, Math.Min(buf.Length, data.Stride * h));
            }
            finally
            {
                bmp.UnlockBits(data);
            }
            return bmp;
        }

        private static byte ClampByte(int v) => (byte)(v < 0 ? 0 : (v > 255 ? 255 : v));

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbTuval?.Image?.Dispose();
                _sonucBitmap?.Dispose();
                _orijinalBitmap?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}