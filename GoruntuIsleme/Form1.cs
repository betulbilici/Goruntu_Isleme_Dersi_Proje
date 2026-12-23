using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Form1 : Form
    {
        private readonly LinkLabel[] _haftaLinkleri;
        private readonly Size _standartBoyut = new Size(1250, 720);
        private bool _ilkAcilis = true;
        private Image _arkaPlanResmi;
        private readonly Panel[] _modernSatirlar = new Panel[10];
        private int _aktifOkGenislik = 42;
        private float _aktifFontBoyutu = 11f;

        public Form1()
        {
            InitializeComponent();

            _haftaLinkleri = new LinkLabel[]
            {
                linkLabel1, linkLabel2, linkLabel3, linkLabel4, linkLabel5,
                linkLabel6, linkLabel7, linkLabel8, linkLabel9, linkLabel10
            };

            // Resmi OnPaintBackground'da en-boy oranını koruyarak tüm ekranı kaplayacak ("cover") şekilde çiz
            _arkaPlanResmi = this.BackgroundImage;
            this.BackgroundImage = null;

            this.AutoScaleMode = AutoScaleMode.None;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.BackColor = Color.FromArgb(4, 12, 24);
            this.ClientSize = _standartBoyut;
            this.MinimumSize = new Size(880, 560);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Görüntü İşleme Ders Projesi - Ana Menü";

            this.Load += Form1_Load;
            this.Resize += (s, e) => MenuyuHizala();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (_arkaPlanResmi == null || ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                base.OnPaintBackground(e);
                return;
            }

            e.Graphics.Clear(BackColor);
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // Cover ölçekleme: oranı bozmadan pencerenin tamamını kaplar (kenarda boşluk kalmaz)
            float oran = Math.Max(
                ClientSize.Width / (float)_arkaPlanResmi.Width,
                ClientSize.Height / (float)_arkaPlanResmi.Height);
            float cizW = _arkaPlanResmi.Width * oran;
            float cizH = _arkaPlanResmi.Height * oran;
            float x = (ClientSize.Width - cizW) / 2f;
            float y = (ClientSize.Height - cizH) / 2f;

            e.Graphics.DrawImage(_arkaPlanResmi, x, y, cizW, cizH);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_ilkAcilis)
            {
                _ilkAcilis = false;
                NormalBoundsOrtala();
                MenuyuHizala();
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (this.Visible)
                MenuyuHizala();
        }

        public void BuyukAcAmaKuculunceOrtaliKalsin()
        {
            NormalBoundsOrtala();
            this.WindowState = FormWindowState.Maximized;
            MenuyuHizala();
        }

        private void NormalBoundsOrtala()
        {
            Rectangle alan = Screen.FromControl(this).WorkingArea;

            int frameW = this.Width - this.ClientSize.Width;
            int frameH = this.Height - this.ClientSize.Height;
            int hedefW = Math.Min(_standartBoyut.Width + frameW, alan.Width - 12);
            int hedefH = Math.Min(_standartBoyut.Height + frameH, alan.Height - 12);

            int x = alan.Left + Math.Max(0, (alan.Width - hedefW) / 2);
            int y = alan.Top + Math.Max(0, (alan.Height - hedefH) / 2);

            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;

            this.Bounds = new Rectangle(x, y, hedefW, hedefH);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ModernCamMenuyuOlustur();
        }

        private void ModernCamMenuyuOlustur()
        {
            // Eski keskin köşeli linkleri gizle (Designer dosyasına dokunmadan)
            for (int i = 0; i < _haftaLinkleri.Length; i++)
            {
                if (_haftaLinkleri[i] != null)
                    _haftaLinkleri[i].Visible = false;
            }

            for (int i = 0; i < 10; i++)
            {
                if (_modernSatirlar[i] != null) continue;
                int haftaNo = i + 1;
                Panel satir = ModernHaftaSatiriOlustur(haftaNo);
                Controls.Add(satir);
                satir.BringToFront();
                _modernSatirlar[i] = satir;
            }

            MenuyuHizala();
        }

        private Panel ModernHaftaSatiriOlustur(int haftaNo)
        {
            Color zeminNormal = Color.FromArgb(210, 10, 22, 42);
            Color zeminHoverAna = Color.FromArgb(240, 14, 165, 233);
            Color zeminHoverOk = Color.FromArgb(240, 2, 132, 199);
            Color kenarNormal = Color.FromArgb(105, 125, 211, 252);
            Color kenarHover = Color.FromArgb(230, 186, 230, 253);
            Color yaziNormal = Color.FromArgb(240, 249, 255);
            Color numaraRenk = Color.FromArgb(56, 189, 248);

            bool hoverAna = false;
            bool hoverOk = false;

            Panel satir = new Panel
            {
                Size = new Size(240, 44),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            satir.GetType().GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(satir, true, null);

            satir.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Rectangle rect = new Rectangle(1, 1, satir.Width - 3, satir.Height - 3);
                int r = Math.Max(10, satir.Height / 4);
                int okGen = _aktifOkGenislik;
                int ayiracX = satir.Width - okGen;

                using GraphicsPath path = ModernKartPanel.YuvarlakKoseYolu(rect, r);

                // Ana yarı saydam cam zemin
                using (SolidBrush brZemin = new SolidBrush(zeminNormal))
                    g.FillPath(brZemin, path);

                // Sol bölüm hover dolgusu
                if (hoverAna)
                {
                    Region eskiClip = g.Clip;
                    g.SetClip(path);
                    using (SolidBrush brHover = new SolidBrush(zeminHoverAna))
                        g.FillRectangle(brHover, 0, 0, ayiracX, satir.Height);
                    g.Clip = eskiClip;
                }

                // Sağ ok bölümü hover dolgusu
                if (hoverOk)
                {
                    Region eskiClip = g.Clip;
                    g.SetClip(path);
                    using (SolidBrush brHoverOk = new SolidBrush(zeminHoverOk))
                        g.FillRectangle(brHoverOk, ayiracX, 0, okGen + 2, satir.Height);
                    g.Clip = eskiClip;
                }

                // Sol kenarda ince parlak vurgu çizgisi
                int vurguX = Math.Max(10, satir.Height / 4);
                int vurguY = Math.Max(8, satir.Height / 4);
                int vurguW = satir.Height >= 52 ? 4 : 3;
                using (SolidBrush brVurgu = new SolidBrush(hoverAna ? Color.White : numaraRenk))
                    g.FillRectangle(brVurgu, vurguX, vurguY, vurguW, satir.Height - 2 * vurguY);

                // İnce dikey ayraç
                using (Pen pAyirac = new Pen(Color.FromArgb(hoverAna || hoverOk ? 130 : 70, 186, 230, 253), 1.1f))
                    g.DrawLine(pAyirac, ayiracX, 9, ayiracX, satir.Height - 9);

                // Dış çerçeve
                using (Pen pKenar = new Pen(hoverAna || hoverOk ? kenarHover : kenarNormal, 1.25f))
                    g.DrawPath(pKenar, path);

                // "Hafta X" yazısı
                Rectangle yaziAlan = new Rectangle(vurguX + vurguW + 10, 0, ayiracX - (vurguX + vurguW + 12), satir.Height);
                using (Font f = new Font("Segoe UI Semibold", _aktifFontBoyutu, FontStyle.Bold))
                {
                    TextRenderer.DrawText(
                        g,
                        $"Hafta {haftaNo}",
                        f,
                        yaziAlan,
                        yaziNormal,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }

                // Sağ "▾" simgesi
                Rectangle okAlan = new Rectangle(ayiracX, 0, okGen, satir.Height);
                using (Font fOk = new Font("Segoe UI", _aktifFontBoyutu * 0.92f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(
                        g,
                        "▾",
                        fOk,
                        okAlan,
                        hoverOk ? Color.White : Color.FromArgb(215, 186, 230, 253),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };

            satir.MouseMove += (s, e) =>
            {
                bool yeniOk = e.X >= satir.Width - _aktifOkGenislik;
                bool yeniAna = !yeniOk;
                if (yeniAna != hoverAna || yeniOk != hoverOk)
                {
                    hoverAna = yeniAna;
                    hoverOk = yeniOk;
                    satir.Invalidate();
                }
            };

            satir.MouseLeave += (s, e) =>
            {
                if (hoverAna || hoverOk)
                {
                    hoverAna = false;
                    hoverOk = false;
                    satir.Invalidate();
                }
            };

            satir.MouseClick += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                if (e.X >= satir.Width - _aktifOkGenislik)
                {
                    ContextMenuStrip menu = FormGezintiYardimcisi.HaftaOdevMenusuOlustur(this, haftaNo);
                    menu.Show(satir, new Point(0, satir.Height + 3));
                }
                else
                {
                    HaftayiAc(haftaNo);
                }
            };

            return satir;
        }

        private void MenuyuHizala()
        {
            int aktifAdet = _modernSatirlar.Length;
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

            double olcek = Math.Clamp(Math.Min(ClientSize.Width / 1250.0, ClientSize.Height / 720.0), 0.80, 1.55);
            int genislik = (int)Math.Round(240 * olcek);
            int bosluk = (int)Math.Round(10 * olcek);
            int ustAltPay = Math.Max(20, (int)Math.Round(ClientSize.Height * 0.05));
            int uygunDikeyAlan = Math.Max(360, ClientSize.Height - 2 * ustAltPay);

            int satirYukseklik = Math.Clamp(
                (uygunDikeyAlan - (aktifAdet - 1) * bosluk) / aktifAdet,
                32,
                64);
            int aralikY = satirYukseklik + bosluk;
            int toplamYukseklik = ((aktifAdet - 1) * aralikY) + satirYukseklik;

            _aktifOkGenislik = Math.Clamp((int)Math.Round(42 * olcek), 38, 60);
            _aktifFontBoyutu = Math.Clamp((float)(10.8 * olcek), 10.5f, 14.5f);

            int sagKenarPayi = Math.Max(28, (int)(ClientSize.Width * 0.032));
            int baslangicX = Math.Max(16, ClientSize.Width - genislik - sagKenarPayi);
            int baslangicY = Math.Max(24, (ClientSize.Height - toplamYukseklik) / 2);

            for (int i = 0; i < aktifAdet; i++)
            {
                if (_modernSatirlar[i] != null)
                {
                    _modernSatirlar[i].Size = new Size(genislik, satirYukseklik);
                    _modernSatirlar[i].Location = new Point(baslangicX, baslangicY + (i * aralikY));
                    _modernSatirlar[i].Invalidate();
                }
            }
        }

        private void HaftayiAc(int haftaNo)
        {
            switch (haftaNo)
            {
                case 1:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev1());
                    break;
                case 2:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta2Odev1());
                    break;
                case 3:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev1());
                    break;
                case 4:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta4Odev1());
                    break;
                case 5:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev1());
                    break;
                case 6:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev1());
                    break;
                case 7:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev1());
                    break;
                case 8:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta8Odev1());
                    break;
                case 9:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev1());
                    break;
                case 10:
                    FormGezintiYardimcisi.FormGecisYap(this, new Hafta10Odev1());
                    break;
                default:
                    MessageBox.Show($"Hafta {haftaNo} ödevi henüz eklenmedi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }
    }
}
