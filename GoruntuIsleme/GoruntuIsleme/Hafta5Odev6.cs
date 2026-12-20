using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev6 : Form
    {
        private PictureBox pbOrijinal, pbSonuc;
        private Label lblBoyut, lblSonucDurum, lblFircaDeger;
        private Label lblOzet, lblDurum;
        private ComboBox cmbFiltre, cmbBoyut;
        private TrackBar trkFircaBoyut;
        private CheckBox chkFircaModu;

        private Bitmap _orijinalBitmap;
        private Bitmap _islenmisBitmap;
        private Bitmap _gosterimOrijinal;
        private bool _ciziliyor;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta5Odev6()
        {
            Text = "Hafta 5 - Ödev 6 | Fırça ve Bölgesel Yumuşatma / Kenar Seçimi";
            Size = new Size(1280, 780);
            MinimumSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            VarsayilanGorseliYukleVeCalistir();
        }

        private void ArayuzuOlustur()
        {
            // Sağ kontrol paneli
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 310,
                BackColor = Color.White,
                Padding = new Padding(18)
            };
            Controls.Add(pnlSag);

            // Alt durum çubuğu
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.White,
                Padding = new Padding(16, 8, 16, 8)
            };
            Controls.Add(pnlAlt);

            Label lblAltRozet = new Label
            {
                Text = "Bölgesel / Fırça",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(10, 5, 10, 5),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlAlt.Controls.Add(lblAltRozet);

            lblDurum = new Label
            {
                Text = "Hazır. Fırça modu açıkken orijinal görüntü üzerinde sürükleyerek işlem yapabilirsiniz.",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Dock = DockStyle.Left,
                AutoSize = true,
                Padding = new Padding(4, 6, 0, 0)
            };
            pnlAlt.Controls.Add(lblDurum);

            // Üst bar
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
                Width = 420,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 7 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev7());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 5", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev5());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 5 • Ödev 6",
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
                Text = "Fırça ile Bölgesel Filtreleme ve Kenar Seçimi",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.2f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "İŞLEM VE FIRÇA AYARLARI",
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

            Button btnUygula = StilButon("Tümüne Uygula", RenkMavi, Color.White, 168, 36);
            btnUygula.Location = new Point(18, 90);
            btnUygula.Click += (s, e) => FiltreyiTumuneUygula();
            pnlSag.Controls.Add(btnUygula);

            Button btnSifirla = StilButon("Sıfırla", Color.White, RenkMavi, 94, 36);
            btnSifirla.Location = new Point(194, 90);
            btnSifirla.Click += BtnSifirla_Click;
            pnlSag.Controls.Add(btnSifirla);

            Label lblFiltreBaslik = new Label
            {
                Text = "Uygulanacak Filtre:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 142),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblFiltreBaslik);

            cmbFiltre = new ComboBox
            {
                Location = new Point(18, 164),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFiltre.Items.AddRange(new object[]
            {
                "Mean (Ortalama) Yumuşatma",
                "Median (Ortanca) Gürültü Giderme",
                "Gauss (Gaussian) Yumuşatma",
                "Sobel Kenar Belirleme"
            });
            cmbFiltre.SelectedIndex = 0;
            cmbFiltre.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreyiTumuneUygula();
            };
            pnlSag.Controls.Add(cmbFiltre);

            Label lblBoyutBaslik = new Label
            {
                Text = "Şablon Boyutu:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 202),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblBoyutBaslik);

            cmbBoyut = new ComboBox
            {
                Location = new Point(18, 224),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBoyut.Items.AddRange(new object[] { "3x3 Şablon", "5x5 Şablon", "7x7 Şablon" });
            cmbBoyut.SelectedIndex = 1;
            cmbBoyut.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreyiTumuneUygula();
            };
            pnlSag.Controls.Add(cmbBoyut);

            chkFircaModu = new CheckBox
            {
                Text = "Fırça ile Bölgesel Uygulama Aktif",
                Checked = true,
                AutoSize = true,
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 264)
            };
            pnlSag.Controls.Add(chkFircaModu);

            lblFircaDeger = new Label
            {
                Text = "Fırça Yarıçapı: 24 px",
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 294),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblFircaDeger);

            trkFircaBoyut = new TrackBar
            {
                Location = new Point(18, 316),
                Width = 270,
                Minimum = 8,
                Maximum = 60,
                Value = 24,
                TickFrequency = 8
            };
            trkFircaBoyut.ValueChanged += (s, e) =>
            {
                lblFircaDeger.Text = $"Fırça Yarıçapı: {trkFircaBoyut.Value} px";
            };
            pnlSag.Controls.Add(trkFircaBoyut);

            // Sağ panel özet kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 376),
                Size = new Size(270, 240),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "KULLANIM VE ÖZET",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "• Sol görüntü üzerinde fare ile\n" +
                       "  basılı tutup gezdirerek yalnızca\n" +
                       "  seçili alana filtre uygulayın.\n\n" +
                       "• 'Tümüne Uygula' ile tüm resmi\n" +
                       "  tek seferde işleyebilirsiniz.\n\n" +
                       "• 'Sıfırla' ile ilk hale dönün.",
                Font = new Font("Segoe UI", 8.9f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(246, 190)
            };
            pnlOzet.Controls.Add(lblOzet);

            // Ortadaki 1x2 esnek kart ızgarası
            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(16, 4, 16, 12)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("1. Orijinal Görüntü (Fırça Alanı)", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("2. İşlenmiş Sonuç", "Hazır", out pbSonuc, out lblSonucDurum), 1, 0);

            // Fırça olaylarını bağla
            pbOrijinal.Cursor = Cursors.Cross;
            pbOrijinal.MouseDown += PbOrijinal_MouseDown;
            pbOrijinal.MouseMove += PbOrijinal_MouseMove;
            pbOrijinal.MouseUp += (s, e) => _ciziliyor = false;

            _arayuzHazir = true;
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

        private int SeciliBoyut()
        {
            return cmbBoyut.SelectedIndex == 0 ? 3 : (cmbBoyut.SelectedIndex == 1 ? 5 : 7);
        }

        private void VarsayilanGorseliYukleVeCalistir()
        {
            _orijinalBitmap?.Dispose();
            _islenmisBitmap?.Dispose();
            _gosterimOrijinal?.Dispose();

            _orijinalBitmap = VarsayilanTestBitmapOlustur(420, 320);
            _gosterimOrijinal = new Bitmap(_orijinalBitmap);
            pbOrijinal.Image = _gosterimOrijinal;
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";

            FiltreyiTumuneUygula();
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(236, 242, 249));

                using (Pen izgara = new Pen(Color.FromArgb(210, 222, 235), 1))
                {
                    for (int x = 0; x < w; x += 28) g.DrawLine(izgara, x, 0, x, h);
                    for (int y = 0; y < h; y += 28) g.DrawLine(izgara, 0, y, w, y);
                }

                using (Brush mavi = new SolidBrush(Color.FromArgb(14, 165, 233)))
                    g.FillEllipse(mavi, 42, 52, 136, 136);

                using (Brush lacivert = new SolidBrush(Color.FromArgb(26, 54, 93)))
                    g.FillRectangle(lacivert, 210, 58, 166, 124);

                using (Font f = new Font("Segoe UI", 22f, FontStyle.Bold))
                using (Brush beyaz = new SolidBrush(Color.White))
                    g.DrawString("FIRÇA", f, beyaz, 244, 100);

                using (Pen turuncu = new Pen(Color.FromArgb(234, 88, 12), 5))
                {
                    g.DrawLine(turuncu, 46, 242, 374, 218);
                    g.DrawLine(turuncu, 46, 274, 374, 250);
                }
            }
            return bmp;
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap gecici = new Bitmap(ofd.FileName))
                    {
                        Bitmap yeniOrig = new Bitmap(gecici.Width, gecici.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(yeniOrig))
                            g.DrawImage(gecici, 0, 0, gecici.Width, gecici.Height);

                        _orijinalBitmap?.Dispose();
                        _gosterimOrijinal?.Dispose();
                        _orijinalBitmap = yeniOrig;
                        _gosterimOrijinal = new Bitmap(_orijinalBitmap);
                    }

                    pbOrijinal.Image = _gosterimOrijinal;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    FiltreyiTumuneUygula();
                }
            }
        }

        private void BtnSifirla_Click(object sender, EventArgs e)
        {
            if (_orijinalBitmap == null)
            {
                VarsayilanGorseliYukleVeCalistir();
                return;
            }

            _gosterimOrijinal?.Dispose();
            _gosterimOrijinal = new Bitmap(_orijinalBitmap);
            pbOrijinal.Image = _gosterimOrijinal;

            _islenmisBitmap?.Dispose();
            _islenmisBitmap = new Bitmap(_orijinalBitmap);
            pbSonuc.Image = _islenmisBitmap;
            lblSonucDurum.Text = "Sıfırlandı";
            lblDurum.Text = "Görüntü ilk haline sıfırlandı.";
        }

        private void FiltreyiTumuneUygula()
        {
            if (_orijinalBitmap == null) return;

            int boyut = SeciliBoyut();
            int tip = cmbFiltre.SelectedIndex;
            Stopwatch sw = Stopwatch.StartNew();

            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);
            byte[] sonucBuf = FiltreBufUygula(origBuf, _orijinalBitmap.Width, _orijinalBitmap.Height, stride, tip, boyut);

            sw.Stop();

            _islenmisBitmap?.Dispose();
            _islenmisBitmap = BitmapYaz24(sonucBuf, _orijinalBitmap.Width, _orijinalBitmap.Height, stride);
            pbSonuc.Image = _islenmisBitmap;
            pbSonuc.Refresh();

            lblSonucDurum.Text = $"{boyut}x{boyut} • {sw.ElapsedMilliseconds} ms";
            lblDurum.Text = $"Tamamlandı: {cmbFiltre.SelectedItem} ({boyut}x{boyut}) tüm görüntüye {sw.ElapsedMilliseconds} ms içinde uygulandı.";
        }

        private void PbOrijinal_MouseDown(object sender, MouseEventArgs e)
        {
            if (!chkFircaModu.Checked || _orijinalBitmap == null || e.Button != MouseButtons.Left) return;
            _ciziliyor = true;
            FircaUygula(e.Location);
        }

        private void PbOrijinal_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_ciziliyor || !chkFircaModu.Checked || _orijinalBitmap == null) return;
            FircaUygula(e.Location);
        }

        private void FircaUygula(Point fareKonum)
        {
            if (!GoruntuKoordinatinaCevir(pbOrijinal, _orijinalBitmap, fareKonum, out Point imgPt)) return;

            int r = trkFircaBoyut.Value;
            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            int x0 = Math.Max(0, imgPt.X - r);
            int y0 = Math.Max(0, imgPt.Y - r);
            int x1 = Math.Min(w - 1, imgPt.X + r);
            int y1 = Math.Min(h - 1, imgPt.Y + r);

            if (_islenmisBitmap == null || _islenmisBitmap.Width != w || _islenmisBitmap.Height != h)
            {
                _islenmisBitmap?.Dispose();
                _islenmisBitmap = new Bitmap(_orijinalBitmap);
            }

            // Seçilen dairesel alanı kaynak + sonuç üzerine çiz
            using (Graphics gO = Graphics.FromImage(_gosterimOrijinal))
            using (Pen kalem = new Pen(Color.FromArgb(140, 14, 165, 233), 2))
            {
                gO.DrawEllipse(kalem, imgPt.X - r, imgPt.Y - r, r * 2, r * 2);
            }

            int boyut = SeciliBoyut();
            int tip = cmbFiltre.SelectedIndex;
            int r2 = r * r;

            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);
            byte[] sonucBuf = BitmapOku24(_islenmisBitmap, out int _);
            byte[] filtreli = FiltreBufUygula(origBuf, w, h, stride, tip, boyut);

            for (int y = y0; y <= y1; y++)
            {
                int dy = y - imgPt.Y;
                int row = y * stride;
                for (int x = x0; x <= x1; x++)
                {
                    int dx = x - imgPt.X;
                    if (dx * dx + dy * dy <= r2)
                    {
                        int idx = row + x * 3;
                        sonucBuf[idx] = filtreli[idx];
                        sonucBuf[idx + 1] = filtreli[idx + 1];
                        sonucBuf[idx + 2] = filtreli[idx + 2];
                    }
                }
            }

            _islenmisBitmap.Dispose();
            _islenmisBitmap = BitmapYaz24(sonucBuf, w, h, stride);

            pbOrijinal.Invalidate();
            pbSonuc.Image = _islenmisBitmap;
            pbSonuc.Invalidate();
            lblSonucDurum.Text = $"Fırça ({imgPt.X}, {imgPt.Y})";
            lblDurum.Text = $"Fırça ile ({imgPt.X}, {imgPt.Y}) bölgesine {cmbFiltre.SelectedItem} uygulandı.";
        }

        private static bool GoruntuKoordinatinaCevir(PictureBox pb, Image img, Point fare, out Point imgPt)
        {
            imgPt = Point.Empty;
            if (img == null || pb.ClientSize.Width <= 0 || pb.ClientSize.Height <= 0) return false;

            float oranImg = (float)img.Width / img.Height;
            float oranPb = (float)pb.ClientSize.Width / pb.ClientSize.Height;

            int drawW, drawH, offX, offY;
            if (oranImg > oranPb)
            {
                drawW = pb.ClientSize.Width;
                drawH = (int)(drawW / oranImg);
                offX = 0;
                offY = (pb.ClientSize.Height - drawH) / 2;
            }
            else
            {
                drawH = pb.ClientSize.Height;
                drawW = (int)(drawH * oranImg);
                offY = 0;
                offX = (pb.ClientSize.Width - drawW) / 2;
            }

            if (fare.X < offX || fare.X >= offX + drawW || fare.Y < offY || fare.Y >= offY + drawH)
                return false;

            int ix = (int)((fare.X - offX) * (float)img.Width / drawW);
            int iy = (int)((fare.Y - offY) * (float)img.Height / drawH);
            imgPt = new Point(Math.Min(img.Width - 1, Math.Max(0, ix)), Math.Min(img.Height - 1, Math.Max(0, iy)));
            return true;
        }

        private static byte[] FiltreBufUygula(byte[] kaynak, int w, int h, int stride, int tip, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;

            if (tip == 3)
            {
                // Sobel Kenar Belirleme
                int[] sx = { -1, 0, 1, -2, 0, 2, -1, 0, 1 };
                int[] sy = { -1, -2, -1, 0, 0, 0, 1, 2, 1 };

                for (int y = 1; y < h - 1; y++)
                {
                    int rowOut = y * stride;
                    for (int x = 1; x < w - 1; x++)
                    {
                        int gx = 0, gy = 0, m = 0;
                        for (int j = -1; j <= 1; j++)
                        {
                            int nRow = (y + j) * stride;
                            for (int i = -1; i <= 1; i++)
                            {
                                int nIdx = nRow + (x + i) * 3;
                                int gri = (int)(0.114 * kaynak[nIdx] + 0.587 * kaynak[nIdx + 1] + 0.299 * kaynak[nIdx + 2]);
                                gx += gri * sx[m];
                                gy += gri * sy[m];
                                m++;
                            }
                        }
                        byte mag = Clamp((int)Math.Round(Math.Sqrt(gx * gx + gy * gy)));
                        int idxOut = rowOut + x * 3;
                        cikis[idxOut] = mag;
                        cikis[idxOut + 1] = mag;
                        cikis[idxOut + 2] = mag;
                    }
                }
                return cikis;
            }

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

            int kapasite = boyut * boyut;
            int orta = kapasite / 2;
            byte[] bDizi = new byte[kapasite];
            byte[] gDizi = new byte[kapasite];
            byte[] rDizi = new byte[kapasite];

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idxOut = rowOut + x * 3;

                    if (tip == 1)
                    {
                        int sayac = 0;
                        for (int j = -yari; j <= yari; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int nRow = ny * stride;
                            for (int i = -yari; i <= yari; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = nRow + nx * 3;
                                bDizi[sayac] = kaynak[nIdx];
                                gDizi[sayac] = kaynak[nIdx + 1];
                                rDizi[sayac] = kaynak[nIdx + 2];
                                sayac++;
                            }
                        }
                        Array.Sort(bDizi);
                        Array.Sort(gDizi);
                        Array.Sort(rDizi);
                        cikis[idxOut] = bDizi[orta];
                        cikis[idxOut + 1] = gDizi[orta];
                        cikis[idxOut + 2] = rDizi[orta];
                    }
                    else
                    {
                        double tB = 0, tG = 0, tR = 0;
                        double bolen = tip == 2 ? gaussToplam : kapasite;
                        for (int j = -yari; j <= yari; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int nRow = ny * stride;
                            for (int i = -yari; i <= yari; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = nRow + nx * 3;
                                double agirlik = tip == 2 ? gauss[j + yari, i + yari] : 1.0;
                                tB += kaynak[nIdx] * agirlik;
                                tG += kaynak[nIdx + 1] * agirlik;
                                tR += kaynak[nIdx + 2] * agirlik;
                            }
                        }
                        cikis[idxOut] = Clamp((int)Math.Round(tB / bolen));
                        cikis[idxOut + 1] = Clamp((int)Math.Round(tG / bolen));
                        cikis[idxOut + 2] = Clamp((int)Math.Round(tR / bolen));
                    }
                }
            }
            return cikis;
        }

        private static byte[] BitmapOku24(Bitmap bmp, out int stride)
        {
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData data = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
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
            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData data = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                Marshal.Copy(buf, 0, data.Scan0, buf.Length);
            }
            finally
            {
                bmp.UnlockBits(data);
            }
            return bmp;
        }

        private static byte Clamp(int deger) => (byte)(deger < 0 ? 0 : (deger > 255 ? 255 : deger));
    }
}