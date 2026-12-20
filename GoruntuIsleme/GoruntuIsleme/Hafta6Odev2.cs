using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev2 : Form
    {
        private PictureBox pbOrijinal, pbAra, pbKenar, pbSonuc;
        private Label lblBoyut, lblAraDurum, lblKenarDurum, lblSonucDurum;
        private Label lblOzet;
        private ComboBox cmbAlgoritma, cmbMatrisBoyut;
        private TrackBar trkKatsayi;
        private Label lblKatsayiDeger;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta6Odev2()
        {
            Text = "Hafta 6 - Ödev 2 | Konvolüsyon ve Unsharp Masking Netleştirme";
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

            Button btnSonraki = StilButon("Ödev 3 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev3());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 1", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev1());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 2",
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
                Text = "Konvolüsyon & Unsharp Masking Netleştirme",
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
                Text = "Netleştirme Yöntemi:",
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
                "3x3 Konvolüsyon Çekirdeği",
                "Mean (Ortalama) + Kenar Ekleme",
                "Median (Ortanca) + Kenar Ekleme",
                "Gauss (Gaussian) + Kenar Ekleme"
            });
            cmbAlgoritma.SelectedIndex = 1;
            pnlSag.Controls.Add(cmbAlgoritma);

            Label lblMatris = new Label
            {
                Text = "Bulanıklaştırma Matris Boyutu:",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 204),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblMatris);

            cmbMatrisBoyut = new ComboBox
            {
                Location = new Point(18, 226),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMatrisBoyut.Items.AddRange(new object[] { "3 x 3", "5 x 5", "7 x 7" });
            cmbMatrisBoyut.SelectedIndex = 0;
            pnlSag.Controls.Add(cmbMatrisBoyut);

            lblKatsayiDeger = new Label
            {
                Text = "Keskinleştirme Katsayısı (k): 1.0",
                ForeColor = RenkMetinKoyu,
                Location = new Point(18, 268),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKatsayiDeger);

            trkKatsayi = new TrackBar
            {
                Location = new Point(18, 290),
                Width = 270,
                Minimum = 2,
                Maximum = 25,
                Value = 10,
                TickFrequency = 2,
                Enabled = true
            };
            pnlSag.Controls.Add(trkKatsayi);

            cmbAlgoritma.SelectedIndexChanged += (s, e) =>
            {
                bool matrisModu = cmbAlgoritma.SelectedIndex == 0;
                cmbMatrisBoyut.Enabled = !matrisModu;
                if (_arayuzHazir && _orijinalBitmap != null)
                    BtnUygula_Click(this, EventArgs.Empty);
            };

            cmbMatrisBoyut.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    BtnUygula_Click(this, EventArgs.Empty);
            };

            trkKatsayi.ValueChanged += (s, e) =>
            {
                lblKatsayiDeger.Text = $"Keskinleştirme Katsayısı (k): {trkKatsayi.Value / 10.0:F1}";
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
                Text = "İŞLEM ANALİZİ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "• Yöntem : -\n" +
                       "• Matris : -\n" +
                       "• Katsayı (k) : -\n" +
                       "• Süre : -\n\n" +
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
            tblKartlar.Controls.Add(KartOlustur("2. Ara Katman (Bulanık)", "Hazır", out pbAra, out lblAraDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Kenar / Detay Maskesi", "Maske", out pbKenar, out lblKenarDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Netleştirilmiş Sonuç", "Clamp", out pbSonuc, out lblSonucDurum), 1, 1);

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
                    g.DrawString("TEST", f, yazi, 280, 102);

                using (Pen caprazKalem = new Pen(Color.FromArgb(234, 88, 12), 5))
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
            GorselAtaVeTemizle(pbAra, null);
            GorselAtaVeTemizle(pbKenar, null);
            GorselAtaVeTemizle(pbSonuc, null);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblAraDurum.Text = "Hazır";
            lblKenarDurum.Text = "Maske";
            lblSonucDurum.Text = "Clamp";
            lblOzet.Text = "• Yöntem : -\n" +
                           "• Matris : -\n" +
                           "• Katsayı (k) : -\n" +
                           "• Süre : -\n\n" +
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
            int matrisBoyut = cmbMatrisBoyut.SelectedIndex == 0 ? 3 : (cmbMatrisBoyut.SelectedIndex == 1 ? 5 : 7);
            double k = trkKatsayi.Value / 10.0;
            string seciliAd = cmbAlgoritma.SelectedItem?.ToString() ?? "Konvolüsyon";

            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);
            byte[] araBuf = new byte[h * stride];
            byte[] kenarBuf = new byte[h * stride];
            byte[] sonucBuf = new byte[h * stride];

            if (secim == 0)
            {
                // 3x3 Konvolüsyon netleştirme çekirdeği
                int[] matris = { 0, -1, 0, -1, 5, -1, 0, -1, 0 };
                lblAraDurum.Text = "3x3 Çekirdek";
                lblKenarDurum.Text = "Fark Maskesi";

                for (int y = 0; y < h; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = row + x * 3;
                        int origB = origBuf[idx];
                        int origG = origBuf[idx + 1];
                        int origR = origBuf[idx + 2];

                        if (x == 0 || y == 0 || x == w - 1 || y == h - 1)
                        {
                            araBuf[idx] = (byte)origB;
                            araBuf[idx + 1] = (byte)origG;
                            araBuf[idx + 2] = (byte)origR;
                            kenarBuf[idx] = 128;
                            kenarBuf[idx + 1] = 128;
                            kenarBuf[idx + 2] = 128;
                            sonucBuf[idx] = (byte)origB;
                            sonucBuf[idx + 1] = (byte)origG;
                            sonucBuf[idx + 2] = (byte)origR;
                            continue;
                        }

                        int tR = 0, tG = 0, tB = 0, mIdx = 0;
                        for (int j = -1; j <= 1; j++)
                        {
                            int nRow = (y + j) * stride;
                            for (int i = -1; i <= 1; i++)
                            {
                                int nIdx = nRow + (x + i) * 3;
                                int wMat = matris[mIdx++];
                                tB += origBuf[nIdx] * wMat;
                                tG += origBuf[nIdx + 1] * wMat;
                                tR += origBuf[nIdx + 2] * wMat;
                            }
                        }

                        int dB = tB - origB;
                        int dG = tG - origG;
                        int dR = tR - origR;

                        araBuf[idx] = Clamp(tB);
                        araBuf[idx + 1] = Clamp(tG);
                        araBuf[idx + 2] = Clamp(tR);

                        // Kenar maskesini görünür kılmak için 128 merkezli gösterim
                        kenarBuf[idx] = Clamp(128 + dB);
                        kenarBuf[idx + 1] = Clamp(128 + dG);
                        kenarBuf[idx + 2] = Clamp(128 + dR);

                        sonucBuf[idx] = Clamp((int)Math.Round(origB + k * dB));
                        sonucBuf[idx + 1] = Clamp((int)Math.Round(origG + k * dG));
                        sonucBuf[idx + 2] = Clamp((int)Math.Round(origR + k * dR));
                    }
                }
            }
            else
            {
                // Unsharp Masking: Orijinal + k * (Orijinal - Bulanık)
                araBuf = BulaniklastirBuf(origBuf, w, h, stride, secim, matrisBoyut);
                lblAraDurum.Text = $"{seciliAd.Split('+')[0].Trim()} ({matrisBoyut}x{matrisBoyut})";
                lblKenarDurum.Text = "Orijinal - Bulanık";

                for (int i = 0; i < origBuf.Length; i += 3)
                {
                    int dB = origBuf[i] - araBuf[i];
                    int dG = origBuf[i + 1] - araBuf[i + 1];
                    int dR = origBuf[i + 2] - araBuf[i + 2];

                    // Negatif/pozitif kenar farklarını 128 gri merkezinde görselleştir
                    kenarBuf[i] = Clamp(128 + dB * 2);
                    kenarBuf[i + 1] = Clamp(128 + dG * 2);
                    kenarBuf[i + 2] = Clamp(128 + dR * 2);

                    sonucBuf[i] = Clamp((int)Math.Round(origBuf[i] + k * dB));
                    sonucBuf[i + 1] = Clamp((int)Math.Round(origBuf[i + 1] + k * dG));
                    sonucBuf[i + 2] = Clamp((int)Math.Round(origBuf[i + 2] + k * dR));
                }
            }

            sw.Stop();

            GorselAtaVeTemizle(pbAra, BitmapYaz24(araBuf, w, h, stride));
            GorselAtaVeTemizle(pbKenar, BitmapYaz24(kenarBuf, w, h, stride));
            GorselAtaVeTemizle(pbSonuc, BitmapYaz24(sonucBuf, w, h, stride));

            lblSonucDurum.Text = $"{sw.ElapsedMilliseconds} ms • k={k:F1}";

            string matrisBilgi = secim == 0 ? "3 × 3 Çekirdek" : $"{matrisBoyut} × {matrisBoyut}";
            lblOzet.Text = $"• Yöntem : {seciliAd}\n" +
                           $"• Matris : {matrisBilgi}\n" +
                           $"• Katsayı (k) : {k:F1}\n" +
                           $"• İşlem Süresi : {sw.ElapsedMilliseconds} ms\n\n" +
                           "Formül:\n" +
                           "Maske = Orijinal − Bulanık\n" +
                           "Sonuç = Orijinal + k × Maske\n\n" +
                           "Katsayı (k) arttıkça kenar\nkontrastı ve keskinlik artar.";
        }

        private static void GorselAtaVeTemizle(PictureBox pb, Bitmap yeniBmp)
        {
            Image eski = pb.Image;
            pb.Image = yeniBmp;
            if (!ReferenceEquals(eski, yeniBmp))
                eski?.Dispose();
            pb.Refresh();
        }

        private byte[] BulaniklastirBuf(byte[] kaynak, int w, int h, int stride, int tip, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;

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

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idxOut = rowOut + x * 3;

                    if (tip == 2)
                    {
                        int[] rDizi = new int[kapasite];
                        int[] gDizi = new int[kapasite];
                        int[] bDizi = new int[kapasite];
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
                        Array.Sort(rDizi);
                        Array.Sort(gDizi);
                        Array.Sort(bDizi);
                        cikis[idxOut] = Clamp(bDizi[orta]);
                        cikis[idxOut + 1] = Clamp(gDizi[orta]);
                        cikis[idxOut + 2] = Clamp(rDizi[orta]);
                    }
                    else
                    {
                        double tR = 0, tG = 0, tB = 0;
                        double bolen = (tip == 3) ? gaussToplam : (boyut * boyut);

                        for (int j = -yari; j <= yari; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int nRow = ny * stride;
                            for (int i = -yari; i <= yari; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = nRow + nx * 3;
                                double agirlik = (tip == 3) ? gauss[j + yari, i + yari] : 1.0;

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