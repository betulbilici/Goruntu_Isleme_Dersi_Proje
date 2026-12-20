using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev1 : Form
    {
        private PictureBox pbOrijinal, pbYatay, pbDikey, pbSonuc;
        private Label lblBoyut, lblYatayDurum, lblDikeyDurum, lblSonucDurum;
        private Label lblOzet;
        private ComboBox cmbAlgoritma, cmbCiktiTipi;
        private TrackBar trkEsik;
        private Label lblEsikDeger;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta6Odev1()
        {
            Text = "Hafta 6 - Ödev 1 | Kenar Bulma ve Keskinleştirme (Sobel / Prewitt / Roberts / Laplacian)";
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

            Button btnSonraki = StilButon("Ödev 2 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev2());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Hafta 5", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev8());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 1",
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
                Text = "Kenar Bulma Algoritmaları ve Gradyan Analizi",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "GÖRÜNTÜ VE İŞLEMLER",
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
            btnUygula.Click += BtnUygula_Click;
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 94, 36);
            btnTemizle.Location = new Point(194, 90);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            Label lblAlg = new Label
            {
                Text = "Kenar Bulma Yöntemi:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 142),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblAlg);

            cmbAlgoritma = new ComboBox
            {
                Location = new Point(18, 164),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbAlgoritma.Items.AddRange(new object[]
            {
                "Sobel (3x3 Gradyan)",
                "Prewitt (3x3 Gradyan)",
                "Roberts Cross (2x2 Çapraz)",
                "Laplacian (3x3 İkinci Türev)"
            });
            cmbAlgoritma.SelectedIndex = 0;
            pnlSag.Controls.Add(cmbAlgoritma);

            Label lblCikti = new Label
            {
                Text = "Çıktı Görünüm Tipi:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 204),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblCikti);

            cmbCiktiTipi = new ComboBox
            {
                Location = new Point(18, 226),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCiktiTipi.Items.AddRange(new object[]
            {
                "Gri Tonlama Gradyan",
                "İkili (Eşikli Siyah-Beyaz)"
            });
            cmbCiktiTipi.SelectedIndex = 0;
            pnlSag.Controls.Add(cmbCiktiTipi);

            lblEsikDeger = new Label
            {
                Text = "Eşik Değeri: 60",
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 268),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblEsikDeger);

            trkEsik = new TrackBar
            {
                Location = new Point(18, 290),
                Width = 270,
                Minimum = 10,
                Maximum = 200,
                Value = 60,
                TickFrequency = 20,
                Enabled = false
            };
            pnlSag.Controls.Add(trkEsik);

            cmbAlgoritma.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    BtnUygula_Click(this, EventArgs.Empty);
            };

            cmbCiktiTipi.SelectedIndexChanged += (s, e) =>
            {
                trkEsik.Enabled = cmbCiktiTipi.SelectedIndex == 1;
                if (_arayuzHazir && _orijinalBitmap != null)
                    BtnUygula_Click(this, EventArgs.Empty);
            };

            trkEsik.ValueChanged += (s, e) =>
            {
                lblEsikDeger.Text = $"Eşik Değeri: {trkEsik.Value}";
                if (_arayuzHazir && _orijinalBitmap != null)
                    BtnUygula_Click(this, EventArgs.Empty);
            };

            // Sağ panel özet kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(18, 355),
                Size = new Size(270, 290),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "KENAR ANALİZİ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "• Yöntem : -\n" +
                       "• Görünüm : -\n" +
                       "• İşlem Süresi : -\n\n" +
                       "Fotoğraf seçip 'Uygula' butonuna basın.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 42),
                Size = new Size(246, 235)
            };
            pnlOzet.Controls.Add(lblOzet);

            // Ortadaki 2x2 esnek kart ızgarası
            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(16, 4, 16, 16)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("1. Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Yatay Gradyan (Gx)", "Hazır", out pbYatay, out lblYatayDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Dikey Gradyan (Gy)", "Hazır", out pbDikey, out lblDikeyDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Birleşik Kenar Sonucu", "Gradyan", out pbSonuc, out lblSonucDurum), 1, 1);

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

        private void VarsayilanGorseliYukleVeCalistir()
        {
            if (_orijinalBitmap != null) return;

            _orijinalBitmap = VarsayilanTestBitmapOlustur(480, 320);
            pbOrijinal.Image = _orijinalBitmap;
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";

            BtnUygula_Click(this, EventArgs.Empty);
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(228, 236, 245));

                using (Pen izgaraKalemi = new Pen(Color.FromArgb(205, 217, 230), 1))
                {
                    for (int x = 0; x < w; x += 32)
                        g.DrawLine(izgaraKalemi, x, 0, x, h);
                    for (int y = 0; y < h; y += 32)
                        g.DrawLine(izgaraKalemi, 0, y, w, y);
                }

                using (Brush daireFirca = new SolidBrush(Color.FromArgb(14, 165, 233)))
                    g.FillEllipse(daireFirca, 48, 56, 130, 130);

                using (Brush kareFirca = new SolidBrush(Color.FromArgb(26, 54, 93)))
                    g.FillRectangle(kareFirca, 225, 62, 195, 118);

                using (Font f = new Font("Segoe UI", 22f, FontStyle.Bold))
                using (Brush yazi = new SolidBrush(Color.White))
                    g.DrawString("KENAR", f, yazi, 266, 102);

                using (Pen caprazKalem = new Pen(Color.FromArgb(234, 88, 12), 6))
                {
                    g.DrawLine(caprazKalem, 56, 255, 425, 225);
                    g.DrawLine(caprazKalem, 56, 285, 425, 255);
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
                        {
                            g.DrawImage(gecici, 0, 0, gecici.Width, gecici.Height);
                        }

                        Image eski = pbOrijinal.Image;
                        pbOrijinal.Image = yeniOrig;
                        if (!ReferenceEquals(eski, _orijinalBitmap))
                            eski?.Dispose();
                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = yeniOrig;
                    }

                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    BtnUygula_Click(this, EventArgs.Empty);
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            GorselAtaVeTemizle(pbOrijinal, null);
            GorselAtaVeTemizle(pbYatay, null);
            GorselAtaVeTemizle(pbDikey, null);
            GorselAtaVeTemizle(pbSonuc, null);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblYatayDurum.Text = "Hazır";
            lblDikeyDurum.Text = "Hazır";
            lblSonucDurum.Text = "Gradyan";
            lblOzet.Text = "• Yöntem : -\n" +
                           "• Görünüm : -\n" +
                           "• İşlem Süresi : -\n\n" +
                           "Fotoğraf seçip 'Uygula' butonuna basın.";
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Stopwatch sw = Stopwatch.StartNew();

            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            int secim = cmbAlgoritma.SelectedIndex;
            bool ikiliMod = cmbCiktiTipi.SelectedIndex == 1;
            int esik = trkEsik.Value;
            string seciliAd = cmbAlgoritma.SelectedItem?.ToString() ?? "Sobel";

            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);
            byte[] gri = new byte[w * h];

            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idx = row + x * 3;
                    gri[y * w + x] = (byte)Math.Round(0.114 * origBuf[idx] + 0.587 * origBuf[idx + 1] + 0.299 * origBuf[idx + 2]);
                }
            }

            byte[] gxBuf = new byte[h * stride];
            byte[] gyBuf = new byte[h * stride];
            byte[] sonucBuf = new byte[h * stride];

            int[] sobelX = { -1, 0, 1, -2, 0, 2, -1, 0, 1 };
            int[] sobelY = { -1, -2, -1, 0, 0, 0, 1, 2, 1 };
            int[] prewittX = { -1, 0, 1, -1, 0, 1, -1, 0, 1 };
            int[] prewittY = { -1, -1, -1, 0, 0, 0, 1, 1, 1 };
            int[] laplacian = { 0, -1, 0, -1, 4, -1, 0, -1, 0 };

            int kenarPikselSayisi = 0;

            for (int y = 1; y < h - 1; y++)
            {
                int rowOut = y * stride;
                for (int x = 1; x < w - 1; x++)
                {
                    int gx = 0, gy = 0, mag = 0;

                    if (secim == 0 || secim == 1)
                    {
                        int[] kx = secim == 0 ? sobelX : prewittX;
                        int[] ky = secim == 0 ? sobelY : prewittY;
                        int m = 0;
                        for (int j = -1; j <= 1; j++)
                        {
                            for (int i = -1; i <= 1; i++)
                            {
                                byte p = gri[(y + j) * w + (x + i)];
                                gx += p * kx[m];
                                gy += p * ky[m];
                                m++;
                            }
                        }
                        mag = (int)Math.Round(Math.Sqrt(gx * gx + gy * gy));
                    }
                    else if (secim == 2)
                    {
                        // Roberts Cross 2x2
                        byte p00 = gri[y * w + x];
                        byte p01 = gri[y * w + (x + 1)];
                        byte p10 = gri[(y + 1) * w + x];
                        byte p11 = gri[(y + 1) * w + (x + 1)];
                        gx = p00 - p11;
                        gy = p01 - p10;
                        mag = (int)Math.Round(Math.Sqrt(gx * gx + gy * gy));
                    }
                    else
                    {
                        // Laplacian 3x3
                        int m = 0;
                        for (int j = -1; j <= 1; j++)
                        {
                            for (int i = -1; i <= 1; i++)
                            {
                                gx += gri[(y + j) * w + (x + i)] * laplacian[m++];
                            }
                        }
                        gy = gri[y * w + x];
                        mag = Math.Abs(gx);
                    }

                    byte gxv = Clamp(Math.Abs(gx));
                    byte gyv = Clamp(Math.Abs(gy));
                    byte mv = ikiliMod ? (byte)(mag >= esik ? 255 : 0) : Clamp(mag);

                    if (mag >= esik) kenarPikselSayisi++;

                    int idxOut = rowOut + x * 3;
                    gxBuf[idxOut] = gxv; gxBuf[idxOut + 1] = gxv; gxBuf[idxOut + 2] = gxv;
                    gyBuf[idxOut] = gyv; gyBuf[idxOut + 1] = gyv; gyBuf[idxOut + 2] = gyv;
                    sonucBuf[idxOut] = mv; sonucBuf[idxOut + 1] = mv; sonucBuf[idxOut + 2] = mv;
                }
            }

            sw.Stop();

            GorselAtaVeTemizle(pbYatay, BitmapYaz24(gxBuf, w, h, stride));
            GorselAtaVeTemizle(pbDikey, BitmapYaz24(gyBuf, w, h, stride));
            GorselAtaVeTemizle(pbSonuc, BitmapYaz24(sonucBuf, w, h, stride));

            lblYatayDurum.Text = secim == 3 ? "Laplacian" : "|Gx|";
            lblDikeyDurum.Text = secim == 3 ? "Gri Ton" : "|Gy|";
            lblSonucDurum.Text = $"{sw.ElapsedMilliseconds} ms";

            double kenarOran = (kenarPikselSayisi * 100.0) / Math.Max(1, w * h);
            lblOzet.Text = $"• Yöntem : {seciliAd}\n" +
                           $"• Görünüm : {(ikiliMod ? $"İkili (Eşik={esik})" : "Gri Gradyan")}\n" +
                           $"• İşlem Süresi : {sw.ElapsedMilliseconds} ms\n" +
                           $"• Kenar Oranı : %{kenarOran:F1}\n\n" +
                           "Formül:\n" +
                           (secim == 3
                               ? "L = |Δ²I| (2. türev)"
                               : "G = √(Gx² + Gy²)");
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