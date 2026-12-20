using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta7Odev5 : Form
    {
        private PictureBox pbTestGoruntu, pbKenarHaritasi;
        private Label lblBoyut, lblHaritaDurum, lblHedefAciBilgi, lblKarsilastirmaYorum;
        private TrackBar trkHedefAci;
        private TextBox txtGercekAci, txtSobelAci, txtCompassAci;
        private Button btnHesapla;

        private Bitmap _aktifBitmap;
        private double? _bilinenGercekAci = 48.0;
        private bool _sonCizimDaginik = false;
        private bool _islemSuruyor = false;
        private bool _fareyleCiziliyor = false;
        private Point _cizimBaslangic;
        private Point _cizimSon;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);

        public Hafta7Odev5()
        {
            Text = "Hafta 7 - Ödev 5 | Çizgi Açısı Tespiti (Sobel vs Compass Hassasiyeti)";
            Size = new Size(1380, 820);
            MinimumSize = new Size(1180, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            DuzCizgiCiz(48);
        }

        private void ArayuzuOlustur()
        {
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 336,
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

            Button btnSonraki = StilButon("Ödev 6 →", RenkMavi, Color.White, 110, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev6());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 4", Color.White, RenkMavi, 110, 36);
            btnOnceki.FlatAppearance.BorderSize = 1;
            btnOnceki.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev4());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 7 • Ödev 5",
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
                Text = "Çizgi Eğim Açısı Hesaplama (Sobel ve Compass)",
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            int icGen = 302;

            Label lblPanelBaslik = new Label
            {
                Text = "ÇİZGİ VE AÇI ÖLÇÜMÜ",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            lblHedefAciBilgi = new Label
            {
                Text = "Çizilecek Referans Açı: 48°",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 42),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblHedefAciBilgi);

            trkHedefAci = new TrackBar
            {
                Location = new Point(16, 64),
                Width = icGen,
                Height = 36,
                AutoSize = false,
                Minimum = 5,
                Maximum = 85,
                Value = 48,
                TickFrequency = 10
            };
            trkHedefAci.Scroll += async (s, e) =>
            {
                lblHedefAciBilgi.Text = $"Çizilecek Referans Açı: {trkHedefAci.Value}°";
                if (_sonCizimDaginik)
                    DaginikCizgiCiz(trkHedefAci.Value);
                else
                    DuzCizgiCiz(trkHedefAci.Value);
                await AcilariHesaplaAsync();
            };
            pnlSag.Controls.Add(trkHedefAci);

            Button btnDuzCiz = StilButon("Düz Çizgi", RenkLacivert, Color.White, 147, 36);
            btnDuzCiz.Location = new Point(16, 106);
            btnDuzCiz.Click += async (s, e) => { DuzCizgiCiz(trkHedefAci.Value); await AcilariHesaplaAsync(); };
            pnlSag.Controls.Add(btnDuzCiz);

            Button btnDaginikCiz = StilButon("Dağınık Çizgi", Color.FromArgb(51, 65, 85), Color.White, 147, 36);
            btnDaginikCiz.Location = new Point(171, 106);
            btnDaginikCiz.Click += async (s, e) => { DaginikCizgiCiz(trkHedefAci.Value); await AcilariHesaplaAsync(); };
            pnlSag.Controls.Add(btnDaginikCiz);

            Button btnFotoSec = StilButon("Fotoğraf Seç", Color.White, RenkLacivert, 147, 34);
            btnFotoSec.Location = new Point(16, 148);
            btnFotoSec.FlatAppearance.BorderSize = 1;
            btnFotoSec.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            btnHesapla = StilButon("Hesapla", RenkMavi, Color.White, 147, 34);
            btnHesapla.Location = new Point(171, 148);
            btnHesapla.Click += async (s, e) => await AcilariHesaplaAsync();
            pnlSag.Controls.Add(btnHesapla);

            Label lblSonucBaslik = new Label
            {
                Text = "HESAPLANAN AÇI DEĞERLERİ",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 194),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblSonucBaslik);

            txtGercekAci = AciTextBoxOlustur(pnlSag, "Referans Açı:", 220, "48.00°");
            txtSobelAci = AciTextBoxOlustur(pnlSag, "Sobel Açısı:", 268, "-");
            txtCompassAci = AciTextBoxOlustur(pnlSag, "Compass Açısı:", 316, "-");

            Panel pnlAnaliz = new Panel
            {
                Location = new Point(16, 366),
                Size = new Size(icGen, 353),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlAnaliz);

            Label lblAnalizBaslik = new Label
            {
                Text = "HASSASİYET ANALİZİ",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlAnaliz.Controls.Add(lblAnalizBaslik);

            lblKarsilastirmaYorum = new Label
            {
                Text = string.Join(Environment.NewLine, new[]
                {
                    "• Kaydırıcıyı çektiğinde çizgi ve açı otomatik güncellenir.",
                    "",
                    "• Sol ekranda fareyle sürükleyerek kendi çizgini çekebilirsin.",
                    "",
                    "• Sobel sürekli oran kullandığı için ara açılarda Compass'a (45° adımlı) göre daha hassastır."
                }),
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(icGen - 24, 300)
            };
            pnlAnaliz.Controls.Add(lblKarsilastirmaYorum);

            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14, 4, 14, 14)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("Siyah Zemin Test Görüntüsü (Fareyle Çiz)", "600×450", out pbTestGoruntu, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("Kenar ve Yön Tespiti Çıktısı", "Hazır", out pbKenarHaritasi, out lblHaritaDurum), 1, 0);

            pbTestGoruntu.Cursor = Cursors.Cross;
            pbTestGoruntu.MouseDown += PbTestGoruntu_MouseDown;
            pbTestGoruntu.MouseMove += PbTestGoruntu_MouseMove;
            pbTestGoruntu.MouseUp += PbTestGoruntu_MouseUp;
            pbTestGoruntu.Paint += PbTestGoruntu_Paint;
        }

        private Point ResimKoordinatinaCevir(Point ekranNoktasi)
        {
            if (_aktifBitmap == null || pbTestGoruntu.Width == 0 || pbTestGoruntu.Height == 0)
                return Point.Empty;

            float oranX = (float)pbTestGoruntu.Width / _aktifBitmap.Width;
            float oranY = (float)pbTestGoruntu.Height / _aktifBitmap.Height;
            float olcek = Math.Min(oranX, oranY);

            float cizimW = _aktifBitmap.Width * olcek;
            float cizimH = _aktifBitmap.Height * olcek;
            float ofsetX = (pbTestGoruntu.Width - cizimW) / 2f;
            float ofsetY = (pbTestGoruntu.Height - cizimH) / 2f;

            int rx = (int)Math.Max(0, Math.Min(_aktifBitmap.Width - 1, (ekranNoktasi.X - ofsetX) / olcek));
            int ry = (int)Math.Max(0, Math.Min(_aktifBitmap.Height - 1, (ekranNoktasi.Y - ofsetY) / olcek));
            return new Point(rx, ry);
        }

        private void PbTestGoruntu_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _islemSuruyor || _aktifBitmap == null) return;
            _fareyleCiziliyor = true;
            _cizimBaslangic = ResimKoordinatinaCevir(e.Location);
            _cizimSon = _cizimBaslangic;
        }

        private void PbTestGoruntu_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_fareyleCiziliyor) return;
            _cizimSon = ResimKoordinatinaCevir(e.Location);
            pbTestGoruntu.Invalidate();
        }

        private async void PbTestGoruntu_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_fareyleCiziliyor) return;
            _fareyleCiziliyor = false;
            _cizimSon = ResimKoordinatinaCevir(e.Location);

            double dx = _cizimSon.X - _cizimBaslangic.X;
            double dy = _cizimBaslangic.Y - _cizimSon.Y;
            if (Math.Sqrt(dx * dx + dy * dy) < 10)
            {
                pbTestGoruntu.Invalidate();
                return;
            }

            Bitmap yeni = new Bitmap(_aktifBitmap.Width, _aktifBitmap.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(yeni))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Black);
                using (Pen kalem = new Pen(Color.White, 4f))
                    g.DrawLine(kalem, _cizimBaslangic, _cizimSon);
            }

            GorseliAta(pbTestGoruntu, yeni, disposeOld: false);
            _aktifBitmap?.Dispose();
            _aktifBitmap = yeni;
            pbTestGoruntu.Invalidate();

            double aci = Math.Atan2(Math.Abs(dy), Math.Abs(dx)) * 180.0 / Math.PI;
            _bilinenGercekAci = aci;
            txtGercekAci.Text = $"{aci:F2}° (Manuel)";
            await AcilariHesaplaAsync();
        }

        private void PbTestGoruntu_Paint(object sender, PaintEventArgs e)
        {
            if (!_fareyleCiziliyor || _aktifBitmap == null || pbTestGoruntu.Width == 0 || pbTestGoruntu.Height == 0) return;

            float oranX = (float)pbTestGoruntu.Width / _aktifBitmap.Width;
            float oranY = (float)pbTestGoruntu.Height / _aktifBitmap.Height;
            float olcek = Math.Min(oranX, oranY);
            float ofsetX = (pbTestGoruntu.Width - _aktifBitmap.Width * olcek) / 2f;
            float ofsetY = (pbTestGoruntu.Height - _aktifBitmap.Height * olcek) / 2f;

            PointF p1 = new PointF(ofsetX + _cizimBaslangic.X * olcek, ofsetY + _cizimBaslangic.Y * olcek);
            PointF p2 = new PointF(ofsetX + _cizimSon.X * olcek, ofsetY + _cizimSon.Y * olcek);

            using (Pen onizleme = new Pen(Color.FromArgb(14, 165, 233), 2.5f) { DashStyle = DashStyle.Dash })
                e.Graphics.DrawLine(onizleme, p1, p2);
        }

        private TextBox AciTextBoxOlustur(Panel parent, string etiket, int y, string varsayilan)
        {
            Label lbl = new Label { Text = etiket, ForeColor = RenkMetinKoyu, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold), Location = new Point(16, y + 4), Size = new Size(165, 22) };
            parent.Controls.Add(lbl);

            TextBox txt = new TextBox { Text = varsayilan, ReadOnly = true, TextAlign = HorizontalAlignment.Center, Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), ForeColor = RenkLacivert, BackColor = Color.FromArgb(248, 250, 252), Location = new Point(185, y), Width = 133 };
            parent.Controls.Add(txt);
            return txt;
        }

        private static void GorseliAta(PictureBox pb, Bitmap yeni, bool disposeOld = true)
        {
            Image eski = pb.Image;
            pb.Image = yeni;
            if (disposeOld && !ReferenceEquals(eski, yeni))
                eski?.Dispose();
        }

        private void DuzCizgiCiz(int aciDerece)
        {
            if (_islemSuruyor) return;
            _sonCizimDaginik = false;
            _bilinenGercekAci = aciDerece;
            int w = 600, h = 450;
            Bitmap yeni = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            using (Graphics g = Graphics.FromImage(yeni))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Black);

                double rad = aciDerece * Math.PI / 180.0;
                int cx = w / 2, cy = h / 2;
                int yarimUzunluk = 165;
                float dx = (float)(Math.Cos(rad) * yarimUzunluk);
                float dy = (float)(Math.Sin(rad) * yarimUzunluk);

                using (Pen kalem = new Pen(Color.White, 4f))
                    g.DrawLine(kalem, cx - dx, cy + dy, cx + dx, cy - dy);
            }

            GorseliAta(pbTestGoruntu, yeni, disposeOld: false);
            _aktifBitmap?.Dispose();
            _aktifBitmap = yeni;
            GorseliAta(pbKenarHaritasi, null);
            lblBoyut.Text = $"{w}×{h}";
            lblHaritaDurum.Text = "Hazır";
            txtGercekAci.Text = $"{aciDerece:F2}° (Düz)";
            txtSobelAci.Text = "-";
            txtCompassAci.Text = "-";
        }

        private void DaginikCizgiCiz(int ortalamaAciDerece)
        {
            if (_islemSuruyor) return;
            _sonCizimDaginik = true;
            _bilinenGercekAci = ortalamaAciDerece;
            int w = 600, h = 450;
            Bitmap yeni = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            using (Graphics g = Graphics.FromImage(yeni))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Black);

                double rad = ortalamaAciDerece * Math.PI / 180.0;
                int cx = w / 2, cy = h / 2;
                int yarimUzunluk = 175;
                double cosA = Math.Cos(rad), sinA = Math.Sin(rad);
                double nx = -sinA, ny = -cosA;

                int adimSayisi = 45;
                PointF[] noktalar = new PointF[adimSayisi + 1];
                for (int i = 0; i <= adimSayisi; i++)
                {
                    double t = -yarimUzunluk + (2.0 * yarimUzunluk * i / adimSayisi);
                    double dalga = Math.Sin(i * 0.65) * 9.0 + Math.Cos(i * 1.3) * 4.0;
                    noktalar[i] = new PointF((float)(cx + t * cosA + dalga * nx), (float)(cy - t * sinA + dalga * ny));
                }

                using (Pen kalem = new Pen(Color.White, 6f))
                {
                    kalem.StartCap = LineCap.Round;
                    kalem.EndCap = LineCap.Round;
                    g.DrawCurve(kalem, noktalar, 0.4f);
                }
            }

            GorseliAta(pbTestGoruntu, yeni, disposeOld: false);
            _aktifBitmap?.Dispose();
            _aktifBitmap = yeni;
            GorseliAta(pbKenarHaritasi, null);
            lblBoyut.Text = $"{w}×{h}";
            lblHaritaDurum.Text = "Hazır";
            txtGercekAci.Text = $"~{ortalamaAciDerece:F2}° (Dağınık)";
            txtSobelAci.Text = "-";
            txtCompassAci.Text = "-";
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
                    _bilinenGercekAci = null;
                    GorseliAta(pbTestGoruntu, yeni, disposeOld: false);
                    _aktifBitmap?.Dispose();
                    _aktifBitmap = yeni;
                    GorseliAta(pbKenarHaritasi, null);
                    lblBoyut.Text = $"{_aktifBitmap.Width}×{_aktifBitmap.Height}";
                    txtGercekAci.Text = "Dış Resim";
                    txtSobelAci.Text = "-";
                    txtCompassAci.Text = "-";
                }
            }
        }

        private async Task AcilariHesaplaAsync()
        {
            if (_islemSuruyor || _aktifBitmap == null) return;
            _islemSuruyor = true;
            btnHesapla.Enabled = false;
            lblHaritaDurum.Text = "Hesaplanıyor...";

            Bitmap kopya = (Bitmap)_aktifBitmap.Clone();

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

                double sumSin2Sobel = 0, sumCos2Sobel = 0, toplamAgirlikSobel = 0;
                byte[] dst = new byte[stride * h];

                for (int y = 1; y < h - 1; y++)
                {
                    for (int x = 1; x < w - 1; x++)
                    {
                        int gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1]
                                 - 2 * gri[x - 1, y] + 2 * gri[x + 1, y]
                                 - gri[x - 1, y + 1] + gri[x + 1, y + 1];
                        int gy = -gri[x - 1, y - 1] - 2 * gri[x, y - 1] - gri[x + 1, y - 1]
                                 + gri[x - 1, y + 1] + 2 * gri[x, y + 1] + gri[x + 1, y + 1];

                        double mag = Math.Sqrt(gx * gx + gy * gy);
                        if (mag > 80)
                        {
                            double gradRad = Math.Atan2(gy, gx);
                            double cizgiRad = gradRad + Math.PI / 2.0;
                            sumSin2Sobel += mag * Math.Sin(2.0 * cizgiRad);
                            sumCos2Sobel += mag * Math.Cos(2.0 * cizgiRad);
                            toplamAgirlikSobel += mag;

                            int idx = y * stride + x * 3;
                            dst[idx] = 233; dst[idx + 1] = 165; dst[idx + 2] = 14;
                        }
                    }
                }

                double sobelAci = 0;
                if (toplamAgirlikSobel > 0)
                {
                    sobelAci = 0.5 * Math.Atan2(sumSin2Sobel, sumCos2Sobel) * 180.0 / Math.PI;
                    if (sobelAci < 0) sobelAci += 180.0;
                    if (sobelAci > 90.0) sobelAci = 180.0 - sobelAci;
                }

                int[,] compassMatrisler = {
                    { -1, -1,  1, -1, -2,  1, -1, -1,  1 },
                    { -1,  1,  1, -1, -2,  1, -1, -1,  1 },
                    {  1,  1,  1, -1, -2,  1, -1, -1, -1 },
                    {  1,  1,  1,  1, -2, -1,  1, -1, -1 },
                    {  1, -1, -1,  1, -2, -1,  1, -1, -1 },
                    {  1, -1, -1,  1, -2, -1,  1,  1, -1 },
                    { -1, -1, -1, -1, -2, -1,  1,  1,  1 },
                    { -1, -1,  1, -1, -2,  1,  1,  1,  1 }
                };
                double[] cizgiAcilari = { 90, 45, 0, 45, 90, 45, 0, 45 };

                double sumSin2Comp = 0, sumCos2Comp = 0, toplamAgirlikComp = 0;
                for (int y = 1; y < h - 1; y++)
                {
                    for (int x = 1; x < w - 1; x++)
                    {
                        int maxG = 0, enIyiYon = 0;
                        for (int m = 0; m < 8; m++)
                        {
                            int g = Math.Abs(
                                gri[x - 1, y - 1] * compassMatrisler[m, 0] +
                                gri[x, y - 1] * compassMatrisler[m, 1] +
                                gri[x + 1, y - 1] * compassMatrisler[m, 2] +
                                gri[x - 1, y] * compassMatrisler[m, 3] +
                                gri[x, y] * compassMatrisler[m, 4] +
                                gri[x + 1, y] * compassMatrisler[m, 5] +
                                gri[x - 1, y + 1] * compassMatrisler[m, 6] +
                                gri[x, y + 1] * compassMatrisler[m, 7] +
                                gri[x + 1, y + 1] * compassMatrisler[m, 8]);
                            if (g > maxG) { maxG = g; enIyiYon = m; }
                        }

                        if (maxG > 140)
                        {
                            double rad = cizgiAcilari[enIyiYon] * Math.PI / 180.0;
                            sumSin2Comp += maxG * Math.Sin(2.0 * rad);
                            sumCos2Comp += maxG * Math.Cos(2.0 * rad);
                            toplamAgirlikComp += maxG;
                        }
                    }
                }

                double compassAci = 0;
                if (toplamAgirlikComp > 0)
                {
                    compassAci = 0.5 * Math.Atan2(sumSin2Comp, sumCos2Comp) * 180.0 / Math.PI;
                    if (compassAci < 0) compassAci += 180.0;
                    if (compassAci > 90.0) compassAci = 180.0 - compassAci;
                }

                Bitmap outBmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                BitmapData outData = outBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                Marshal.Copy(dst, 0, outData.Scan0, dst.Length);
                outBmp.UnlockBits(outData);

                return (outBmp, sobelAci, compassAci);
            });

            kopya.Dispose();
            GorseliAta(pbKenarHaritasi, res.outBmp);
            lblHaritaDurum.Text = "Ölçüldü";

            txtSobelAci.Text = $"{res.sobelAci:F2}°";
            txtCompassAci.Text = $"{res.compassAci:F2}°";

            if (_bilinenGercekAci.HasValue)
            {
                double sobelHata = Math.Abs(res.sobelAci - _bilinenGercekAci.Value);
                double compassHata = Math.Abs(res.compassAci - _bilinenGercekAci.Value);
                lblKarsilastirmaYorum.Text = string.Join(Environment.NewLine, new[]
                {
                    $"• Referans Çizgi Açısı: {_bilinenGercekAci.Value:F2}°",
                    $"• Sobel Ölçümü: {res.sobelAci:F2}° (Hata: {sobelHata:F2}°)",
                    $"• Compass Ölçümü: {res.compassAci:F2}° (Hata: {compassHata:F2}°)",
                    "",
                    "• Sonuç: Sobel sürekli oran kullandığı için ara açılarda Compass'a göre daha hassastır; dağınık çizgide de ortalama eğimi yakalar."
                });
            }

            btnHesapla.Enabled = true;
            _islemSuruyor = false;
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = RenkKart, Margin = new Padding(6), Padding = new Padding(10) };
            Panel pnlKartUst = new Panel { Dock = DockStyle.Top, Height = 26, BackColor = Color.Transparent };
            kart.Controls.Add(pnlKartUst);

            lblRozet = new Label { Text = rozetMetin, Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = RenkMavi, BackColor = RenkAcikMavi, AutoSize = true, Dock = DockStyle.Right, Padding = new Padding(5, 2, 5, 2) };
            pnlKartUst.Controls.Add(lblRozet);

            Label lbl = new Label { Text = baslik, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = RenkMetinKoyu, Dock = DockStyle.Left, AutoSize = true };
            pnlKartUst.Controls.Add(lbl);

            pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Black };
            kart.Controls.Add(pb);
            pb.BringToFront();
            return kart;
        }

        private Button StilButon(string metin, Color arkaPlan, Color yaziRengi, int genislik, int yukseklik)
        {
            if (arkaPlan == RenkMavi || arkaPlan == Color.White)
                return FormGezintiYardimcisi.OvalNavButonOlustur(metin, arkaPlan == RenkMavi, genislik, yukseklik);

            Button btn = new Button { Text = metin, Size = new Size(genislik, yukseklik), BackColor = arkaPlan, ForeColor = yaziRengi, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbTestGoruntu?.Image?.Dispose();
                pbKenarHaritasi?.Image?.Dispose();
                _aktifBitmap?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}