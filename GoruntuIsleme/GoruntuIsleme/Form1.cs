using System;
using System.Drawing;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Form1 : Form
    {
        private readonly LinkLabel[] _haftaLinkleri;
        private readonly Size _standartBoyut = new Size(1250, 720);
        private bool _ilkAcilis = true;
        private readonly Button[] _altMenuButonlari = new Button[10];

        public Form1()
        {
            InitializeComponent();

            _haftaLinkleri = new LinkLabel[]
            {
                linkLabel1, linkLabel2, linkLabel3, linkLabel4, linkLabel5,
                linkLabel6, linkLabel7, linkLabel8, linkLabel9, linkLabel10
            };

            this.AutoScaleMode = AutoScaleMode.None;
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(4, 12, 24);
            this.BackgroundImageLayout = ImageLayout.Zoom;
            this.ClientSize = _standartBoyut;
            this.MinimumSize = new Size(1050, 680);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Görüntü İşleme Ders Projesi - Ana Menü";

            this.Load += Form1_Load;
            this.Resize += (s, e) => MenuyuHizala();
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
            int hedefW = _standartBoyut.Width + frameW;
            int hedefH = _standartBoyut.Height + frameH;

            int x = alan.Left + Math.Max(0, (alan.Width - hedefW) / 2);
            int y = alan.Top + Math.Max(0, (alan.Height - hedefH) / 2);

            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;

            this.Bounds = new Rectangle(x, y, hedefW, hedefH);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ModernLinkLabelMenusuAyarla();
        }

        private void ModernLinkLabelMenusuAyarla()
        {
            Color normalZemin = Color.FromArgb(220, 12, 24, 44);
            Color normalYazi = Color.FromArgb(236, 248, 255);
            Color hoverZemin = Color.FromArgb(245, 14, 165, 233);
            Color hoverYazi = Color.White;

            for (int i = 0; i < _haftaLinkleri.Length; i++)
            {
                LinkLabel lnk = _haftaLinkleri[i];
                if (lnk == null) continue;

                lnk.Text = $"  ▶  Hafta {i + 1}";
                lnk.Tag = i + 1;

                lnk.AutoSize = false;
                lnk.Size = new Size(168, 34);
                lnk.TextAlign = ContentAlignment.MiddleLeft;

                lnk.Font = new Font("Segoe UI Semibold", 10.2f, FontStyle.Bold);
                lnk.BackColor = normalZemin;
                lnk.LinkColor = normalYazi;
                lnk.ActiveLinkColor = Color.FromArgb(0, 255, 200);
                lnk.VisitedLinkColor = normalYazi;
                lnk.LinkBehavior = LinkBehavior.NeverUnderline;

                lnk.MouseEnter -= Lnk_MouseEnter;
                lnk.MouseEnter += Lnk_MouseEnter;

                lnk.MouseLeave -= Lnk_MouseLeave;
                lnk.MouseLeave += Lnk_MouseLeave;

                lnk.Click -= HaftaLinki_Click;
                lnk.Click += HaftaLinki_Click;

                if (_altMenuButonlari[i] == null)
                {
                    int haftaNo = i + 1;
                    Button btnOk = new Button
                    {
                        Text = "▾",
                        Tag = haftaNo,
                        Size = new Size(34, 34),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = normalZemin,
                        ForeColor = normalYazi,
                        Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                        Cursor = Cursors.Hand
                    };
                    btnOk.FlatAppearance.BorderSize = 0;
                    btnOk.MouseEnter += (s, ev) => { btnOk.BackColor = hoverZemin; btnOk.ForeColor = hoverYazi; };
                    btnOk.MouseLeave += (s, ev) => { btnOk.BackColor = normalZemin; btnOk.ForeColor = normalYazi; };
                    btnOk.Click += (s, ev) =>
                    {
                        ContextMenuStrip menu = FormGezintiYardimcisi.HaftaOdevMenusuOlustur(this, haftaNo);
                        menu.Show(btnOk, new Point(0, btnOk.Height + 2));
                    };
                    Controls.Add(btnOk);
                    _altMenuButonlari[i] = btnOk;
                }
            }

            MenuyuHizala();

            void Lnk_MouseEnter(object s, EventArgs ev)
            {
                LinkLabel l = (LinkLabel)s;
                l.BackColor = hoverZemin;
                l.LinkColor = hoverYazi;
                l.Cursor = Cursors.Hand;
            }

            void Lnk_MouseLeave(object s, EventArgs ev)
            {
                LinkLabel l = (LinkLabel)s;
                l.BackColor = normalZemin;
                l.LinkColor = normalYazi;
            }
        }

        private void MenuyuHizala()
        {
            int aktifAdet = 0;
            int linkYukseklik = 34;

            for (int i = 0; i < _haftaLinkleri.Length; i++)
            {
                if (_haftaLinkleri[i] != null)
                {
                    aktifAdet++;
                    linkYukseklik = _haftaLinkleri[i].Height;
                }
            }

            if (aktifAdet == 0) return;

            int sagKenarPayi = Math.Max(28, (int)(this.ClientSize.Width * 0.025));
            int okGenislik = 36;
            int genislik = (_haftaLinkleri[0]?.Width ?? 168) + okGenislik;
            int baslangicX = Math.Max(16, this.ClientSize.Width - genislik - sagKenarPayi);

            int uygunDikeyAlan = Math.Max(360, this.ClientSize.Height - 160);
            int aralikY = Math.Max(linkYukseklik + 4, Math.Min(48, uygunDikeyAlan / aktifAdet));
            int toplamYukseklik = ((aktifAdet - 1) * aralikY) + linkYukseklik;
            int baslangicY = Math.Max(70, (this.ClientSize.Height - toplamYukseklik) / 2);

            for (int i = 0; i < _haftaLinkleri.Length; i++)
            {
                if (_haftaLinkleri[i] != null)
                {
                    int y = baslangicY + (i * aralikY);
                    _haftaLinkleri[i].Location = new Point(baslangicX, y);
                    if (_altMenuButonlari[i] != null)
                        _altMenuButonlari[i].Location = new Point(_haftaLinkleri[i].Right + 2, y);
                }
            }
        }

        private void HaftaLinki_Click(object sender, EventArgs e)
        {
            LinkLabel tiklanan = sender as LinkLabel;
            if (tiklanan?.Tag == null) return;

            int haftaNo = Convert.ToInt32(tiklanan.Tag);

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