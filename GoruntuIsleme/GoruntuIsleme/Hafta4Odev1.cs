using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta4Odev1 : Form
    {
        private PictureBox pbOrijinal, pbSonuc;
        private Label lblBoyut, lblSonucDurum;
        private Label lblOzet, lblDurum;
        private ComboBox cmbIslem;
        private TrackBar trkParam1, trkParam2;
        private Label lblParam1, lblParam2;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta4Odev1()
        {
            Text = "Hafta 4 - Ödev 1 | Geometrik Dönüşümler (Öteleme / Döndürme / Ölçekleme / Aynalama)";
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
                Text = "Geometrik Dönüşüm",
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
                Text = "Hazır.",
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

            Button btnSonraki = StilButon("Hafta 5 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev1());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Hafta 3", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev9());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 4 • Ödev 1",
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
                Text = "Temel Geometrik Dönüşümler",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.2f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "DÖNÜŞÜM PARAMETRELERİ",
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

            Button btnUygula = StilButon("Uygula", RenkMavi, Color.White, 168, 36);
            btnUygula.Location = new Point(18, 90);
            btnUygula.Click += (s, e) => DonusumUygula();
            pnlSag.Controls.Add(btnUygula);

            Button btnSifirla = StilButon("Sıfırla", Color.White, RenkMavi, 94, 36);
            btnSifirla.Location = new Point(194, 90);
            btnSifirla.Click += BtnSifirla_Click;
            pnlSag.Controls.Add(btnSifirla);

            Label lblIslem = new Label
            {
                Text = "Dönüşüm Türü:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 144),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblIslem);

            cmbIslem = new ComboBox
            {
                Location = new Point(18, 166),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbIslem.Items.AddRange(new object[]
            {
                "Öteleme (Translation)",
                "Döndürme (Rotation)",
                "Ölçekleme (Scaling)",
                "Aynalama (Yatay)",
                "Aynalama (Dikey)",
                "Aynalama (Her İki Eksen)"
            });
            cmbIslem.SelectedIndex = 0;
            pnlSag.Controls.Add(cmbIslem);

            lblParam1 = new Label
            {
                Text = "X Öteleme (dx): 40 px",
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 210),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblParam1);

            trkParam1 = new TrackBar
            {
                Location = new Point(18, 232),
                Width = 270,
                Minimum = -150,
                Maximum = 150,
                Value = 40,
                TickFrequency = 30
            };
            pnlSag.Controls.Add(trkParam1);

            lblParam2 = new Label
            {
                Text = "Y Öteleme (dy): 20 px",
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 286),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblParam2);

            trkParam2 = new TrackBar
            {
                Location = new Point(18, 308),
                Width = 270,
                Minimum = -150,
                Maximum = 150,
                Value = 20,
                TickFrequency = 30
            };
            pnlSag.Controls.Add(trkParam2);

            cmbIslem.SelectedIndexChanged += (s, e) =>
            {
                ParametreArayuzunuGuncelle();
                if (_arayuzHazir && _orijinalBitmap != null)
                    DonusumUygula();
            };

            trkParam1.ValueChanged += (s, e) =>
            {
                ParametreEtiketleriniGuncelle();
                if (_arayuzHazir && _orijinalBitmap != null)
                    DonusumUygula();
            };

            trkParam2.ValueChanged += (s, e) =>
            {
                ParametreEtiketleriniGuncelle();
                if (_arayuzHazir && _orijinalBitmap != null)
                    DonusumUygula();
            };

            // Sağ panel özet kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 370),
                Size = new Size(270, 260),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "DÖNÜŞÜM ANALİZİ",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "Hazır.",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(246, 210)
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

            tblKartlar.Controls.Add(KartOlustur("1. Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Dönüştürülmüş Sonuç", "Hazır", out pbSonuc, out lblSonucDurum), 1, 0);

            ParametreArayuzunuGuncelle();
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

        private void ParametreArayuzunuGuncelle()
        {
            bool eskiDurum = _arayuzHazir;
            _arayuzHazir = false;

            int secim = cmbIslem.SelectedIndex;
            if (secim == 0) // Öteleme
            {
                trkParam1.Enabled = true;
                trkParam1.Minimum = -150; trkParam1.Maximum = 150; trkParam1.Value = 40; trkParam1.TickFrequency = 30;
                trkParam2.Enabled = true;
                trkParam2.Minimum = -150; trkParam2.Maximum = 150; trkParam2.Value = 20; trkParam2.TickFrequency = 30;
            }
            else if (secim == 1) // Döndürme
            {
                trkParam1.Enabled = true;
                trkParam1.Minimum = -180; trkParam1.Maximum = 180; trkParam1.Value = 30; trkParam1.TickFrequency = 30;
                trkParam2.Enabled = false;
                trkParam2.Minimum = 0; trkParam2.Maximum = 100; trkParam2.Value = 0;
            }
            else if (secim == 2) // Ölçekleme
            {
                trkParam1.Enabled = true;
                trkParam1.Minimum = 25; trkParam1.Maximum = 200; trkParam1.Value = 125; trkParam1.TickFrequency = 25;
                trkParam2.Enabled = true;
                trkParam2.Minimum = 25; trkParam2.Maximum = 200; trkParam2.Value = 125; trkParam2.TickFrequency = 25;
            }
            else // Aynalama
            {
                trkParam1.Enabled = false;
                trkParam2.Enabled = false;
            }

            ParametreEtiketleriniGuncelle();
            _arayuzHazir = eskiDurum;
        }

        private void ParametreEtiketleriniGuncelle()
        {
            int secim = cmbIslem.SelectedIndex;
            if (secim == 0)
            {
                lblParam1.Text = $"X Öteleme (dx): {trkParam1.Value} px";
                lblParam2.Text = $"Y Öteleme (dy): {trkParam2.Value} px";
            }
            else if (secim == 1)
            {
                lblParam1.Text = $"Döndürme Açısı: {trkParam1.Value}°";
                lblParam2.Text = "İkinci parametre kullanılmıyor";
            }
            else if (secim == 2)
            {
                lblParam1.Text = $"X Ölçek (sx): {trkParam1.Value / 100.0:F2}x";
                lblParam2.Text = $"Y Ölçek (sy): {trkParam2.Value / 100.0:F2}x";
            }
            else
            {
                lblParam1.Text = "Aynalama modunda parametre gerekmez";
                lblParam2.Text = "-";
            }
        }

        private void VarsayilanGorseliYukleVeCalistir()
        {
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = VarsayilanTestBitmapOlustur(420, 320);
            GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            DonusumUygula();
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

                using (Brush lacivert = new SolidBrush(Color.FromArgb(26, 54, 93)))
                    g.FillRectangle(lacivert, 42, 48, 150, 120);

                using (Brush mavi = new SolidBrush(Color.FromArgb(14, 165, 233)))
                    g.FillEllipse(mavi, 220, 62, 140, 140);

                using (Font f = new Font("Segoe UI", 22f, FontStyle.Bold))
                using (Brush beyaz = new SolidBrush(Color.White))
                    g.DrawString("H4-1", f, beyaz, 76, 90);

                using (Pen turuncu = new Pen(Color.FromArgb(234, 88, 12), 5))
                    g.DrawLine(turuncu, 46, 250, 370, 220);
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
                        _orijinalBitmap = yeniOrig;
                    }

                    GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    DonusumUygula();
                }
            }
        }

        private void BtnSifirla_Click(object sender, EventArgs e)
        {
            _arayuzHazir = false;
            cmbIslem.SelectedIndex = 0;
            ParametreArayuzunuGuncelle();
            _arayuzHazir = true;
            VarsayilanGorseliYukleVeCalistir();
        }

        private void DonusumUygula()
        {
            if (_orijinalBitmap == null) return;

            Stopwatch sw = Stopwatch.StartNew();

            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            int secim = cmbIslem.SelectedIndex;

            byte[] src = BitmapOku24(_orijinalBitmap, out int stride);
            byte[] dst = new byte[h * stride];

            // Arka planı açık gri yap
            for (int i = 0; i < dst.Length; i += 3)
            {
                dst[i] = 248;
                dst[i + 1] = 250;
                dst[i + 2] = 252;
            }

            double cx = w / 2.0;
            double cy = h / 2.0;

            int dx = trkParam1.Value;
            int dy = trkParam2.Value;
            double rad = -trkParam1.Value * Math.PI / 180.0;
            double cos = Math.Cos(rad);
            double sin = Math.Sin(rad);
            double sx = Math.Max(0.25, trkParam1.Value / 100.0);
            double sy = Math.Max(0.25, trkParam2.Value / 100.0);

            for (int y = 0; y < h; y++)
            {
                int rowDst = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int srcX = -1, srcY = -1;

                    switch (secim)
                    {
                        case 0: // Öteleme (Ters eşleme)
                            srcX = x - dx;
                            srcY = y - dy;
                            break;

                        case 1: // Döndürme (Merkez etrafında ters eşleme)
                            double tx = x - cx;
                            double ty = y - cy;
                            srcX = (int)Math.Round(tx * cos - ty * sin + cx);
                            srcY = (int)Math.Round(tx * sin + ty * cos + cy);
                            break;

                        case 2: // Ölçekleme (Merkezden ters eşleme)
                            srcX = (int)Math.Round((x - cx) / sx + cx);
                            srcY = (int)Math.Round((y - cy) / sy + cy);
                            break;

                        case 3: // Yatay Aynalama
                            srcX = (w - 1) - x;
                            srcY = y;
                            break;

                        case 4: // Dikey Aynalama
                            srcX = x;
                            srcY = (h - 1) - y;
                            break;

                        case 5: // Her İki Eksen Aynalama
                            srcX = (w - 1) - x;
                            srcY = (h - 1) - y;
                            break;
                    }

                    if (srcX >= 0 && srcX < w && srcY >= 0 && srcY < h)
                    {
                        int sIdx = srcY * stride + srcX * 3;
                        int dIdx = rowDst + x * 3;
                        dst[dIdx] = src[sIdx];
                        dst[dIdx + 1] = src[sIdx + 1];
                        dst[dIdx + 2] = src[sIdx + 2];
                    }
                }
            }

            sw.Stop();

            GorselAtaVeTemizle(pbSonuc, BitmapYaz24(dst, w, h, stride));
            lblSonucDurum.Text = $"{sw.ElapsedMilliseconds} ms";
            lblDurum.Text = $"Tamamlandı: {cmbIslem.SelectedItem} {sw.ElapsedMilliseconds} ms içinde uygulandı.";

            string aciklama;
            switch (secim)
            {
                case 0: aciklama = $"x' = x + ({dx}),  y' = y + ({dy})"; break;
                case 1: aciklama = $"Açı = {trkParam1.Value}°\nMerkez = ({w / 2}, {h / 2})"; break;
                case 2: aciklama = $"sx = {sx:F2}x,  sy = {sy:F2}x"; break;
                case 3: aciklama = "x' = (W - 1) - x,  y' = y"; break;
                case 4: aciklama = "x' = x,  y' = (H - 1) - y"; break;
                default: aciklama = "x' = (W - 1) - x,  y' = (H - 1) - y"; break;
            }

            lblOzet.Text =
                $"• İşlem : {cmbIslem.SelectedItem}\n" +
                $"• Süre  : {sw.ElapsedMilliseconds} ms\n" +
                $"• Boyut : {w} × {h}\n\n" +
                "FORMÜL / PARAMETRE:\n" +
                $"{aciklama}\n\n" +
                "Ters eşleme (inverse mapping)\n" +
                "kullanıldığı için boşluk (delik)\n" +
                "oluşmaz.";
        }

        private static void GorselAtaVeTemizle(PictureBox pb, Bitmap yeniBmp)
        {
            Image eski = pb.Image;
            pb.Image = yeniBmp;
            if (!ReferenceEquals(eski, yeniBmp))
                eski?.Dispose();
            pb.Refresh();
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
    }
}