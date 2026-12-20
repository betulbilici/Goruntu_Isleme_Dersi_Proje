using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev8 : Form
    {
        private PictureBox pbOrijinal, pbSonuc;
        private Label lblBoyut, lblSonucDurum;
        private Label lblMatrisOzet;
        private Label lblDurum;
        private ComboBox cmbBoyut, cmbModel;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta5Odev8()
        {
            Text = "Hafta 5 - Ödev 8 | Piramit Şablon (1, 3, 5, 7) Bulanıklaştırma Filtresi";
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
                Width = 320,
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
                Text = "Katman: 1-3-5-7",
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

            Button btnSonraki = StilButon("Hafta 6 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev1());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 7", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev7());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 5 • Ödev 8",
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
                Text = "Piramit Şablon (1, 3, 5, 7 Doğrusal Ağırlıklı Katmanlar) Filtresi",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.2f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "PİRAMİT ŞABLON PARAMETRELERİ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(18, 16),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 178, 38);
            btnFotoSec.Location = new Point(18, 46);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnSifirla = StilButon("Sıfırla", Color.White, RenkMavi, 96, 38);
            btnSifirla.Location = new Point(204, 46);
            btnSifirla.Click += BtnSifirla_Click;
            pnlSag.Controls.Add(btnSifirla);

            Label lblBoyutBaslik = new Label
            {
                Text = "Piramit Katman Boyutu:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 102),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblBoyutBaslik);

            cmbBoyut = new ComboBox
            {
                Location = new Point(18, 124),
                Width = 282,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBoyut.Items.AddRange(new object[]
            {
                "3x3 Piramit (Katmanlar: 1, 3)",
                "5x5 Piramit (Katmanlar: 1, 3, 5)",
                "7x7 Piramit (Katmanlar: 1, 3, 5, 7)"
            });
            cmbBoyut.SelectedIndex = 2;
            pnlSag.Controls.Add(cmbBoyut);

            Label lblModelBaslik = new Label
            {
                Text = "Ağırlık Dağılım Modeli:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 166),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblModelBaslik);

            cmbModel = new ComboBox
            {
                Location = new Point(18, 188),
                Width = 282,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbModel.Items.AddRange(new object[]
            {
                "İç İçe Katmanlı Piramit (1, 3, 5, 7)",
                "Karesel Piramit Ağırlıkları (1, 4, 9, 16)"
            });
            cmbModel.SelectedIndex = 0;
            pnlSag.Controls.Add(cmbModel);

            cmbBoyut.SelectedIndexChanged += (s, e) =>
            {
                int n = SeciliBoyut();
                lblAltRozet.Text = n == 3 ? "Katman: 1-3" : (n == 5 ? "Katman: 1-3-5" : "Katman: 1-3-5-7");
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreyiUygula();
            };

            cmbModel.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreyiUygula();
            };

            // Sağ panel matris ve özet kutusu
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 238),
                Size = new Size(282, 390),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "PİRAMİT AĞIRLIK MATRİSİ:",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkMavi,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblMatrisOzet = new Label
            {
                Text = "-",
                Font = new Font("Consolas", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(258, 340)
            };
            pnlOzet.Controls.Add(lblMatrisOzet);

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
            tblKartlar.Controls.Add(KartOlustur("2. Piramit Şablon Uygulanmış Sonuç", "7x7 Piramit", out pbSonuc, out lblSonucDurum), 1, 0);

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
            _orijinalBitmap = VarsayilanTestBitmapOlustur(380, 420);
            GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            FiltreyiUygula();
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(246, 248, 252));

                using (Brush maviKare = new SolidBrush(Color.FromArgb(2, 132, 199)))
                    g.FillRectangle(maviKare, 22, 24, 155, 155);

                using (Brush turuncuDaire = new SolidBrush(Color.FromArgb(234, 88, 12)))
                    g.FillEllipse(turuncuDaire, 195, 24, 160, 160);

                using (Pen koyuCizgi = new Pen(Color.FromArgb(15, 23, 42), 3))
                {
                    for (int y = 212; y <= 380; y += 16)
                        g.DrawLine(koyuCizgi, 22, y, w - 22, y);
                }

                using (Brush beyazKutu = new SolidBrush(Color.White))
                    g.FillRectangle(beyazKutu, 78, 255, 224, 86);

                using (Pen pembeCerceve = new Pen(Color.FromArgb(225, 29, 72), 4))
                    g.DrawRectangle(pembeCerceve, 78, 255, 224, 86);

                using (Font f = new Font("Segoe UI", 22f, FontStyle.Bold))
                using (Brush yaziBrush = new SolidBrush(Color.FromArgb(225, 29, 72)))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("1 • 3 • 5 • 7", f, yaziBrush, new RectangleF(78, 255, 224, 86), sf);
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
                        _orijinalBitmap = yeniOrig;
                    }

                    GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    FiltreyiUygula();
                }
            }
        }

        private void BtnSifirla_Click(object sender, EventArgs e)
        {
            _arayuzHazir = false;
            cmbBoyut.SelectedIndex = 2;
            cmbModel.SelectedIndex = 0;
            _arayuzHazir = true;
            VarsayilanGorseliYukleVeCalistir();
        }

        private int[,] PiramitMatrisOlustur(int n, bool karesel, out int toplamAgirlik, out int merkezAgirlik)
        {
            int[,] matris = new int[n, n];
            toplamAgirlik = 0;

            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    int kenarMesafe = Math.Min(Math.Min(x, y), Math.Min(n - 1 - x, n - 1 - y));
                    int w = karesel ? (kenarMesafe + 1) * (kenarMesafe + 1) : (1 + 2 * kenarMesafe);
                    matris[y, x] = w;
                    toplamAgirlik += w;
                }
            }

            merkezAgirlik = matris[n / 2, n / 2];
            return matris;
        }

        private void FiltreyiUygula()
        {
            if (_orijinalBitmap == null) return;

            int n = SeciliBoyut();
            bool karesel = cmbModel.SelectedIndex == 1;
            int yari = n / 2;

            int[,] matris = PiramitMatrisOlustur(n, karesel, out int toplamAgirlik, out int merkezAgirlik);

            Stopwatch sw = Stopwatch.StartNew();

            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);
            byte[] sonucBuf = new byte[h * stride];

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int tB = 0, tG = 0, tR = 0;

                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;
                            int agirlik = matris[j + yari, i + yari];

                            tB += origBuf[nIdx] * agirlik;
                            tG += origBuf[nIdx + 1] * agirlik;
                            tR += origBuf[nIdx + 2] * agirlik;
                        }
                    }

                    int idxOut = rowOut + x * 3;
                    sonucBuf[idxOut] = Clamp((int)Math.Round(tB / (double)toplamAgirlik));
                    sonucBuf[idxOut + 1] = Clamp((int)Math.Round(tG / (double)toplamAgirlik));
                    sonucBuf[idxOut + 2] = Clamp((int)Math.Round(tR / (double)toplamAgirlik));
                }
            }

            sw.Stop();

            GorselAtaVeTemizle(pbSonuc, BitmapYaz24(sonucBuf, w, h, stride));
            lblSonucDurum.Text = $"{n}x{n} Piramit";
            lblDurum.Text = $"Tamamlandı: {n}x{n} Piramit şablon (Toplam ağırlık: {toplamAgirlik}) {sw.ElapsedMilliseconds} ms içinde uygulandı.";

            StringBuilder sb = new StringBuilder();
            int genislik = karesel ? 3 : 2;
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    sb.Append(matris[y, x].ToString().PadLeft(genislik));
                }
                sb.AppendLine();
            }

            double merkezYuzde = (merkezAgirlik * 100.0) / toplamAgirlik;
            sb.AppendLine();
            sb.AppendLine($"• Şablon Boyutu  : {n}x{n}");
            sb.AppendLine($"• Toplam Ağırlık : {toplamAgirlik} (1 / {toplamAgirlik})");
            sb.AppendLine($"• Merkez Ağırlık : {merkezAgirlik} / {toplamAgirlik} (%{merkezYuzde:F1})");
            sb.AppendLine($"• İşlem Süresi   : {sw.ElapsedMilliseconds} ms");
            sb.AppendLine();
            sb.AppendLine("TEKNİK ÖZET:");
            sb.AppendLine("• Mean filtresinde tüm ağırlıklar");
            sb.AppendLine("  1 iken, Piramit şablonda kenardan");
            sb.AppendLine("  merkeze doğrusal artış uygulanır.");
            sb.AppendLine("• Gauss eğrisine kıyasla tam sayı");
            sb.AppendLine("  ağırlıklarıyla hızlı hesaplanır.");

            lblMatrisOzet.Text = sb.ToString();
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

        private static byte Clamp(int deger) => (byte)(deger < 0 ? 0 : (deger > 255 ? 255 : deger));
    }
}