using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev3 : Form
    {
        private PictureBox pbOrijinal, pbAra, pbKirpilmis, pbNormalize;
        private Label lblBoyut, lblAraDurum, lblKirpilmisDurum, lblNormalizeDurum;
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

        public Hafta6Odev3()
        {
            Text = "Hafta 6 - Ödev 3 | Normalizasyonlu Netleştirme Sistemi";
            Size = new Size(1280, 780);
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
                Width = 310,
                BackColor = Color.White,
                Padding = new Padding(18)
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
                Width = 420,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 4 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev4());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 2", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev2());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 3",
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
                Text = "Dinamik Normalizasyonlu Netleştirme",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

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

            Button btnUygula = StilButon("Netleştir", RenkMavi, Color.White, 168, 36);
            btnUygula.Location = new Point(18, 90);
            btnUygula.Click += BtnUygula_Click;
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 94, 36);
            btnTemizle.Location = new Point(194, 90);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            Label lblAlg = new Label { Text = "Netleştirme Yöntemi:", ForeColor = RenkMetinGri, Location = new Point(18, 142), AutoSize = true };
            pnlSag.Controls.Add(lblAlg);

            cmbAlgoritma = new ComboBox
            {
                Location = new Point(18, 164),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbAlgoritma.Items.AddRange(new object[]
            {
                "Çekirdek Matris (Konvolüsyon)",
                "Mean Filtresi + Kenar Ekleme",
                "Median Filtresi + Kenar Ekleme",
                "Gauss Filtresi + Kenar Ekleme"
            });
            cmbAlgoritma.SelectedIndex = 3;
            pnlSag.Controls.Add(cmbAlgoritma);

            Label lblMatris = new Label { Text = "Bulanıklaştırma Matris Boyutu:", ForeColor = RenkMetinGri, Location = new Point(18, 204), AutoSize = true };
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

            lblKatsayiDeger = new Label { Text = "Ölçekleme Katsayısı (k): 1.0", ForeColor = RenkMetinKoyu, Location = new Point(18, 268), AutoSize = true };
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

            bool matrisModuBaslangic = cmbAlgoritma.SelectedIndex == 0;
            cmbMatrisBoyut.Enabled = !matrisModuBaslangic;

            cmbAlgoritma.SelectedIndexChanged += (s, e) =>
            {
                bool matrisModu = cmbAlgoritma.SelectedIndex == 0;
                cmbMatrisBoyut.Enabled = !matrisModu;
                trkKatsayi.Enabled = true;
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
                lblKatsayiDeger.Text = $"Ölçekleme Katsayısı (k): {trkKatsayi.Value / 10.0:F1}";
                if (_arayuzHazir && _orijinalBitmap != null)
                    BtnUygula_Click(this, EventArgs.Empty);
            };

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
                Text = "NORMALİZASYON ANALİZİ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "• Ham Min Değeri (a) : -\n" +
                       "• Ham Max Değeri (b) : -\n" +
                       "• Hedef Alt Sınır (c) : -\n" +
                       "• Hedef Üst Sınır (d) : -\n\n" +
                       "Fotoğraf seçip 'Netleştir' butonuna basın.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 42),
                Size = new Size(246, 235)
            };
            pnlOzet.Controls.Add(lblOzet);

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

            tblKartlar.Controls.Add(KartOlustur("Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("Ara Katman (Bulanık / Kenar)", "Hazır", out pbAra, out lblAraDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("Kırpılmış Sonuç (0–255)", "Clamp", out pbKirpilmis, out lblKirpilmisDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("Normalize Edilmiş Sonuç", "Dinamik", out pbNormalize, out lblNormalizeDurum), 1, 1);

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
            GorselAtaVeTemizle(pbAra, null);
            GorselAtaVeTemizle(pbKirpilmis, null);
            GorselAtaVeTemizle(pbNormalize, null);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblAraDurum.Text = "Hazır";
            lblKirpilmisDurum.Text = "Clamp";
            lblNormalizeDurum.Text = "Dinamik";
            lblOzet.Text = "• Ham Min Değeri (a) : -\n" +
                          "• Ham Max Değeri (b) : -\n" +
                          "• Hedef Alt Sınır (c) : -\n" +
                          "• Hedef Üst Sınır (d) : -\n\n" +
                          "Fotoğraf seçip 'Netleştir' butonuna basın.";
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            int matrisBoyut = cmbMatrisBoyut.SelectedIndex == 0 ? 3 : (cmbMatrisBoyut.SelectedIndex == 1 ? 5 : 7);
            double k = trkKatsayi.Value / 10.0;
            string seciliAlgoritmaAdi = cmbAlgoritma.SelectedItem?.ToString() ?? "Çekirdek Matris";

            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);

            int origMin = 255, origMax = 0;
            for (int i = 0; i < origBuf.Length; i += 3)
            {
                byte b = origBuf[i];
                byte g = origBuf[i + 1];
                byte r = origBuf[i + 2];
                int minP = Math.Min(r, Math.Min(g, b));
                int maxP = Math.Max(r, Math.Max(g, b));
                if (minP < origMin) origMin = minP;
                if (maxP > origMax) origMax = maxP;
            }

            int[] hamSonuc = new int[w * h * 3];
            byte[] araBuf = new byte[h * stride];

            int secim = cmbAlgoritma.SelectedIndex;
            if (secim == 0)
            {
                int[] matris = { 0, -2, 0, -2, 11, -2, 0, -2, 0 };
                int matrisToplami = 3;
                lblAraDurum.Text = $"3x3 Çekirdek (k={k:F1})";

                for (int y = 0; y < h; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idxOut = (y * w + x) * 3;
                        int idxPix = rowOffset + x * 3;

                        byte origB = origBuf[idxPix];
                        byte origG = origBuf[idxPix + 1];
                        byte origR = origBuf[idxPix + 2];

                        if (x == 0 || y == 0 || x == w - 1 || y == h - 1)
                        {
                            hamSonuc[idxOut] = origR;
                            hamSonuc[idxOut + 1] = origG;
                            hamSonuc[idxOut + 2] = origB;
                            araBuf[idxPix] = origB;
                            araBuf[idxPix + 1] = origG;
                            araBuf[idxPix + 2] = origR;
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

                        double hamR = tR / (double)matrisToplami;
                        double hamG = tG / (double)matrisToplami;
                        double hamB = tB / (double)matrisToplami;

                        int rVal = (int)Math.Round(origR + k * (hamR - origR));
                        int gVal = (int)Math.Round(origG + k * (hamG - origG));
                        int bVal = (int)Math.Round(origB + k * (hamB - origB));

                        hamSonuc[idxOut] = rVal;
                        hamSonuc[idxOut + 1] = gVal;
                        hamSonuc[idxOut + 2] = bVal;

                        araBuf[idxPix] = Clamp((int)Math.Round(hamB));
                        araBuf[idxPix + 1] = Clamp((int)Math.Round(hamG));
                        araBuf[idxPix + 2] = Clamp((int)Math.Round(hamR));
                    }
                }
            }
            else
            {
                byte[] bulanikBuf = BulaniklastirBuf(origBuf, w, h, stride, secim, matrisBoyut);
                araBuf = bulanikBuf;
                lblAraDurum.Text = $"{seciliAlgoritmaAdi.Split('+')[0].Trim()} ({matrisBoyut}x{matrisBoyut})";

                for (int y = 0; y < h; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idxOut = (y * w + x) * 3;
                        int idxPix = rowOffset + x * 3;

                        int origB = origBuf[idxPix];
                        int origG = origBuf[idxPix + 1];
                        int origR = origBuf[idxPix + 2];

                        int blurB = bulanikBuf[idxPix];
                        int blurG = bulanikBuf[idxPix + 1];
                        int blurR = bulanikBuf[idxPix + 2];

                        hamSonuc[idxOut] = (int)Math.Round(origR + k * (origR - blurR));
                        hamSonuc[idxOut + 1] = (int)Math.Round(origG + k * (origG - blurG));
                        hamSonuc[idxOut + 2] = (int)Math.Round(origB + k * (origB - blurB));
                    }
                }
            }

            Bitmap araBitmap = BitmapYaz24(araBuf, w, h, stride);

            byte[] kirpilmisBuf = new byte[h * stride];
            int minDeger = int.MaxValue;
            int maxDeger = int.MinValue;

            for (int y = 0; y < h; y++)
            {
                int rowOffset = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idxOut = (y * w + x) * 3;
                    int idxPix = rowOffset + x * 3;

                    int r = hamSonuc[idxOut];
                    int g = hamSonuc[idxOut + 1];
                    int b = hamSonuc[idxOut + 2];

                    if (r < minDeger) minDeger = r;
                    if (g < minDeger) minDeger = g;
                    if (b < minDeger) minDeger = b;

                    if (r > maxDeger) maxDeger = r;
                    if (g > maxDeger) maxDeger = g;
                    if (b > maxDeger) maxDeger = b;

                    kirpilmisBuf[idxPix] = Clamp(b);
                    kirpilmisBuf[idxPix + 1] = Clamp(g);
                    kirpilmisBuf[idxPix + 2] = Clamp(r);
                }
            }

            Bitmap kirpilmisBmp = BitmapYaz24(kirpilmisBuf, w, h, stride);

            int a = minDeger;
            int bMax = maxDeger;

            bool asagiTasma = a < 0;
            bool yukariTasma = bMax > 255;
            bool normalizasyonGerekli = (asagiTasma || yukariTasma) && (bMax > a);

            int cHedef = asagiTasma ? origMin : Math.Max(0, a);
            int dHedef = yukariTasma ? origMax : Math.Min(255, bMax);
            if (dHedef <= cHedef)
            {
                cHedef = 0;
                dHedef = 255;
            }

            byte[] normalizeBuf = new byte[h * stride];
            double spanHam = Math.Max(1.0, bMax - a);
            double spanHedef = dHedef - cHedef;

            for (int y = 0; y < h; y++)
            {
                int rowOffset = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idxOut = (y * w + x) * 3;
                    int idxPix = rowOffset + x * 3;

                    int r = hamSonuc[idxOut];
                    int g = hamSonuc[idxOut + 1];
                    int b = hamSonuc[idxOut + 2];

                    if (normalizasyonGerekli)
                    {
                        r = (int)Math.Round((r - a) * spanHedef / spanHam + cHedef);
                        g = (int)Math.Round((g - a) * spanHedef / spanHam + cHedef);
                        b = (int)Math.Round((b - a) * spanHedef / spanHam + cHedef);
                    }

                    normalizeBuf[idxPix] = Clamp(b);
                    normalizeBuf[idxPix + 1] = Clamp(g);
                    normalizeBuf[idxPix + 2] = Clamp(r);
                }
            }

            Bitmap normalizeBmp = BitmapYaz24(normalizeBuf, w, h, stride);

            GorselAtaVeTemizle(pbAra, araBitmap);
            GorselAtaVeTemizle(pbKirpilmis, kirpilmisBmp);
            GorselAtaVeTemizle(pbNormalize, normalizeBmp);

            lblNormalizeDurum.Text = $"[{cHedef} – {dHedef}]";

            string durumNotu = normalizasyonGerekli
                ? $"Sınır aşımı tespit edildi.\n[{a}, {bMax}] aralığı\n[{cHedef}, {dHedef}] (orig [{origMin},{origMax}]) aralığına ölçeklendi."
                : "Değerler [0–255] içinde kaldığı için normalizasyon uygulanmadı.";

            lblOzet.Text = $"• Ham Min Değeri (a) : {a}\n" +
                           $"• Ham Max Değeri (b) : {bMax}\n" +
                           $"• Hedef Alt Sınır (c) : {cHedef}\n" +
                           $"• Hedef Üst Sınır (d) : {dHedef}\n\n" +
                           durumNotu;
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