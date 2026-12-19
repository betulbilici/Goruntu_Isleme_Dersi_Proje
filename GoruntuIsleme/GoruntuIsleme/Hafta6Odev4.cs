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
    public class Hafta6Odev4 : Form
    {
        private PictureBox pbOrijinal, pbSonuc;
        private Label lblNoktaBilgi, lblSonucRozet, lblOzet;
        private RadioButton rbNetMatris, rbNetMean, rbNetGauss;
        private RadioButton rbBulMean, rbBulMedian, rbBulGauss;
        private Button btnKapatUygula;
        private Bitmap _orijinalBitmap;
        private List<Point> _noktalar = new List<Point>();
        private bool _bolgeKapali = false;
        private bool _islemSuruyor = false;
        private Point _anlikMouse;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);

        public Hafta6Odev4()
        {
            Text = "Hafta 6 - Ödev 4 | Çokgen Seçimli Bölgesel Netleştirme ve Bulanıklaştırma";
            Size = new Size(1280, 780);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            Shown += async (s, e) => await VarsayilanGorseliYukleVeCalistirAsync();
        }

        private void ArayuzuOlustur()
        {
            // 1. ÖNCE SAĞ KONTROL PANELİ
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 315,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Controls.Add(pnlSag);

            // 2. SONRA ÜST BAŞLIK BARI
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
                Width = 395,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 5 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev5());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 3", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev3());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 4",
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
                Text = "Çokgen Seçimli Netleştirme && Bulanıklaştırma",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // SAĞ KONTROL PANELİ İÇERİĞİ
            Label lblPanelBaslik = new Label
            {
                Text = "BÖLGE VE ALGORİTMA SEÇİMİ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 280, 36);
            btnFotoSec.Location = new Point(16, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            btnKapatUygula = StilButon("Kapat && Uygula", RenkMavi, Color.White, 175, 36);
            btnKapatUygula.Location = new Point(16, 86);
            btnKapatUygula.Click += async (s, e) => await BolgeyiKapatVeUygulaAsync();
            pnlSag.Controls.Add(btnKapatUygula);

            Button btnSifirla = StilButon("Temizle", Color.White, RenkMavi, 97, 36);
            btnSifirla.Location = new Point(199, 86);
            btnSifirla.FlatAppearance.BorderSize = 1;
            btnSifirla.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnSifirla.Click += (s, e) =>
            {
                if (_islemSuruyor) return;
                _noktalar.Clear();
                _bolgeKapali = false;
                GorselAtaVeTemizle(pbSonuc, null);
                lblNoktaBilgi.Text = "0 Köşe";
                lblSonucRozet.Text = "Seçim Bekleniyor";
                pbOrijinal.Invalidate();
            };
            pnlSag.Controls.Add(btnSifirla);

            GroupBox grpNet = new GroupBox
            {
                Text = "İç Bölge: Netleştirme Algoritması",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 134),
                Size = new Size(280, 112)
            };
            pnlSag.Controls.Add(grpNet);

            rbNetMatris = new RadioButton { Text = "Çekirdek Matris (Konvolüsyon)", Location = new Point(12, 24), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbNetMean = new RadioButton { Text = "Mean + Kenar Ekleme", Location = new Point(12, 50), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbNetGauss = new RadioButton { Text = "Gauss + Kenar Ekleme", Location = new Point(12, 76), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            grpNet.Controls.AddRange(new Control[] { rbNetMatris, rbNetMean, rbNetGauss });

            GroupBox grpBul = new GroupBox
            {
                Text = "Dış Bölge: Bulanıklaştırma Algoritması",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 256),
                Size = new Size(280, 112)
            };
            pnlSag.Controls.Add(grpBul);

            rbBulMean = new RadioButton { Text = "Mean (Ortalama) Filtresi 5x5", Location = new Point(12, 24), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbBulMedian = new RadioButton { Text = "Median (Ortanca) Filtresi 5x5", Location = new Point(12, 50), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbBulGauss = new RadioButton { Text = "Gauss Filtresi 5x5", Location = new Point(12, 76), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            grpBul.Controls.AddRange(new Control[] { rbBulMean, rbBulMedian, rbBulGauss });

            Panel pnlOzet = new Panel
            {
                Location = new Point(16, 380),
                Size = new Size(280, 270),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "NASIL KULLANILIR?",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "1. 'Fotoğraf Seç' ile resmi yükleyin.\n" +
                       "2. Sol resim üzerinde mouse ile köşe noktalarına tıklayarak çokgen çizin.\n" +
                       "3. Sağ tıklayarak, ilk noktaya tıklayarak veya 'Kapat & Uygula' butonuna basarak işlemi başlatın.\n\n" +
                       "• Seçili alanın İÇİ netleştirilir.\n" +
                       "• Seçili alanın DIŞI bulanıklaştırılır.",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(256, 220)
            };
            pnlOzet.Controls.Add(lblOzet);

            // SOL 2 KART
            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(16, 4, 16, 16)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            Panel kart1 = KartOlustur("Orijinal Görüntü (Köşeleri Tıklayın)", "0 Köşe", out pbOrijinal, out lblNoktaBilgi);
            pbOrijinal.Cursor = Cursors.Cross;
            pbOrijinal.MouseClick += PbOrijinal_MouseClick;
            pbOrijinal.MouseMove += (s, e) => { _anlikMouse = e.Location; if (_noktalar.Count > 0 && !_bolgeKapali) pbOrijinal.Invalidate(); };
            pbOrijinal.Paint += PbOrijinal_Paint;
            tblKartlar.Controls.Add(kart1, 0, 0);

            Panel kart2 = KartOlustur("İşlenmiş Sonuç", "Bekleniyor", out pbSonuc, out lblSonucRozet);
            tblKartlar.Controls.Add(kart2, 1, 0);
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(8), Padding = new Padding(12) };

            Panel pnlKartUst = new Panel { Dock = DockStyle.Top, Height = 28, BackColor = Color.Transparent };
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

        private async Task VarsayilanGorseliYukleVeCalistirAsync()
        {
            if (_orijinalBitmap != null || IsDisposed) return;

            _orijinalBitmap = VarsayilanTestBitmapOlustur(480, 320);
            pbOrijinal.Image = _orijinalBitmap;

            int w = pbOrijinal.ClientSize.Width;
            int h = pbOrijinal.ClientSize.Height;
            if (w > 40 && h > 40)
            {
                _noktalar = new List<Point>
                {
                    new Point((int)(w * 0.22), (int)(h * 0.22)),
                    new Point((int)(w * 0.78), (int)(h * 0.22)),
                    new Point((int)(w * 0.78), (int)(h * 0.78)),
                    new Point((int)(w * 0.22), (int)(h * 0.78))
                };
                lblNoktaBilgi.Text = $"{_noktalar.Count} Köşe";
                await BolgeyiKapatVeUygulaAsync();
            }
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(228, 236, 245));

                using (Pen izgara = new Pen(Color.FromArgb(205, 217, 230), 1))
                {
                    for (int x = 0; x < w; x += 32) g.DrawLine(izgara, x, 0, x, h);
                    for (int y = 0; y < h; y += 32) g.DrawLine(izgara, 0, y, w, y);
                }

                using (Brush daire = new SolidBrush(Color.FromArgb(14, 165, 233)))
                    g.FillEllipse(daire, 48, 56, 130, 130);

                using (Brush dikdortgen = new SolidBrush(Color.FromArgb(26, 54, 93)))
                    g.FillRectangle(dikdortgen, 225, 62, 195, 118);

                using (Pen cizgi = new Pen(Color.FromArgb(234, 88, 12), 6))
                {
                    g.DrawLine(cizgi, 56, 255, 425, 225);
                    g.DrawLine(cizgi, 56, 285, 425, 255);
                }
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

                    Image eski = pbOrijinal.Image;
                    pbOrijinal.Image = yeniOrig;
                    if (!ReferenceEquals(eski, _orijinalBitmap))
                        eski?.Dispose();
                    _orijinalBitmap?.Dispose();
                    _orijinalBitmap = yeniOrig;

                    GorselAtaVeTemizle(pbSonuc, null);
                    _noktalar.Clear();
                    _bolgeKapali = false;
                    lblNoktaBilgi.Text = "0 Köşe";
                    lblSonucRozet.Text = "Seçim Bekleniyor";
                    pbOrijinal.Invalidate();
                }
            }
        }

        private async void PbOrijinal_MouseClick(object sender, MouseEventArgs e)
        {
            if (_orijinalBitmap == null || _islemSuruyor) return;

            if (e.Button == MouseButtons.Right)
            {
                if (_noktalar.Count >= 3) await BolgeyiKapatVeUygulaAsync();
                return;
            }

            if (_bolgeKapali)
            {
                _noktalar.Clear();
                _bolgeKapali = false;
            }

            if (_noktalar.Count >= 3)
            {
                double dx = _noktalar[0].X - e.X;
                double dy = _noktalar[0].Y - e.Y;
                if (Math.Sqrt(dx * dx + dy * dy) <= 14)
                {
                    await BolgeyiKapatVeUygulaAsync();
                    return;
                }
            }

            _noktalar.Add(e.Location);
            lblNoktaBilgi.Text = $"{_noktalar.Count} Köşe";
            pbOrijinal.Invalidate();
        }

        private void PbOrijinal_Paint(object sender, PaintEventArgs e)
        {
            if (_noktalar.Count == 0) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen kalem = new Pen(Color.FromArgb(239, 68, 68), 2.5f))
            using (Pen kesikli = new Pen(Color.FromArgb(14, 165, 233), 1.5f) { DashStyle = DashStyle.Dash })
            {
                if (_noktalar.Count > 1)
                    e.Graphics.DrawLines(kalem, _noktalar.ToArray());

                if (_bolgeKapali && _noktalar.Count >= 3)
                {
                    e.Graphics.DrawLine(kalem, _noktalar[_noktalar.Count - 1], _noktalar[0]);
                    using (SolidBrush dolgu = new SolidBrush(Color.FromArgb(45, 14, 165, 233)))
                        e.Graphics.FillPolygon(dolgu, _noktalar.ToArray());
                }
                else
                {
                    e.Graphics.DrawLine(kesikli, _noktalar[_noktalar.Count - 1], _anlikMouse);
                }

                for (int i = 0; i < _noktalar.Count; i++)
                {
                    Brush noktaFirca = (i == 0) ? Brushes.LimeGreen : Brushes.Red;
                    e.Graphics.FillEllipse(noktaFirca, _noktalar[i].X - 4, _noktalar[i].Y - 4, 8, 8);
                }
            }
        }

        private async Task BolgeyiKapatVeUygulaAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null || _noktalar.Count < 3)
            {
                MessageBox.Show("Lütfen önce fotoğraf yükleyin ve en az 3 köşe noktası işaretleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _islemSuruyor = true;
            _bolgeKapali = true;
            btnKapatUygula.Enabled = false;
            pbOrijinal.Invalidate();
            lblSonucRozet.Text = "İşleniyor...";

            int netTip = rbNetMatris.Checked ? 0 : (rbNetMean.Checked ? 1 : 2);
            int bulTip = rbBulMean.Checked ? 1 : (rbBulMedian.Checked ? 2 : 3);
            Point[] resimNoktalari = EkranNoktalariniResmeCevir(_noktalar);
            Bitmap kopyaKaynak = (Bitmap)_orijinalBitmap.Clone();

            Bitmap sonuc = null;
            try
            {
                sonuc = await Task.Run(() => IslenmisGoruntuOlustur(kopyaKaynak, resimNoktalari, netTip, bulTip));
                if (!IsDisposed)
                {
                    GorselAtaVeTemizle(pbSonuc, sonuc);
                    lblSonucRozet.Text = "Tamamlandı";
                }
                else
                {
                    sonuc.Dispose();
                }
            }
            finally
            {
                kopyaKaynak.Dispose();
                if (!IsDisposed)
                {
                    btnKapatUygula.Enabled = true;
                    _islemSuruyor = false;
                }
            }
        }

        private static void GorselAtaVeTemizle(PictureBox pb, Bitmap yeniBmp)
        {
            Image eski = pb.Image;
            pb.Image = yeniBmp;
            if (!ReferenceEquals(eski, yeniBmp))
                eski?.Dispose();
            pb.Refresh();
        }

        private Bitmap IslenmisGoruntuOlustur(Bitmap kaynak, Point[] resimNoktalari, int netTip, int bulTip)
        {
            int w = kaynak.Width, h = kaynak.Height;

            using (Bitmap maskeBmp = new Bitmap(w, h, PixelFormat.Format24bppRgb))
            {
                using (Graphics gMaske = Graphics.FromImage(maskeBmp))
                {
                    gMaske.Clear(Color.Black);
                    using (SolidBrush beyaz = new SolidBrush(Color.White))
                        gMaske.FillPolygon(beyaz, resimNoktalari);
                }

                byte[] srcBytes = BitmapToBytes(kaynak, out int stride);
                byte[] maskBytes = BitmapToBytes(maskeBmp, out _);
                byte[] netBytes = NetlestirHizli(srcBytes, w, h, stride, netTip);
                byte[] bulBytes = FiltreUygulaHizli(srcBytes, w, h, stride, bulTip, 5);
                byte[] outBytes = new byte[srcBytes.Length];

                for (int y = 0; y < h; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = rowOffset + x * 3;
                        bool icerde = maskBytes[idx] > 128;
                        byte[] seciliKaynak = icerde ? netBytes : bulBytes;
                        outBytes[idx] = seciliKaynak[idx];
                        outBytes[idx + 1] = seciliKaynak[idx + 1];
                        outBytes[idx + 2] = seciliKaynak[idx + 2];
                    }
                }

                Bitmap sonuc = BytesToBitmap(outBytes, w, h, stride);
                using (Graphics g = Graphics.FromImage(sonuc))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (Pen sinirKalemi = new Pen(Color.FromArgb(14, 165, 233), 2f))
                        g.DrawPolygon(sinirKalemi, resimNoktalari);
                }
                return sonuc;
            }
        }

        private byte[] NetlestirHizli(byte[] src, int w, int h, int stride, int netTip)
        {
            byte[] dst = new byte[src.Length];
            if (netTip == 0)
            {
                int[] matris = { 0, -2, 0, -2, 11, -2, 0, -2, 0 };
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int idx = y * stride + x * 3;
                        if (x == 0 || y == 0 || x == w - 1 || y == h - 1)
                        {
                            dst[idx] = src[idx]; dst[idx + 1] = src[idx + 1]; dst[idx + 2] = src[idx + 2];
                            continue;
                        }
                        int tB = 0, tG = 0, tR = 0, mIdx = 0;
                        for (int j = -1; j <= 1; j++)
                        {
                            for (int i = -1; i <= 1; i++)
                            {
                                int nIdx = (y + j) * stride + (x + i) * 3;
                                int wVal = matris[mIdx++];
                                tB += src[nIdx] * wVal;
                                tG += src[nIdx + 1] * wVal;
                                tR += src[nIdx + 2] * wVal;
                            }
                        }
                        dst[idx] = ClampByte(tB / 3);
                        dst[idx + 1] = ClampByte(tG / 3);
                        dst[idx + 2] = ClampByte(tR / 3);
                    }
                }
            }
            else
            {
                byte[] bulanik = FiltreUygulaHizli(src, w, h, stride, netTip == 2 ? 3 : 1, 3);
                for (int i = 0; i < src.Length; i++)
                    dst[i] = ClampByte(src[i] + (src[i] - bulanik[i]));
            }
            return dst;
        }

        private byte[] FiltreUygulaHizli(byte[] src, int w, int h, int stride, int tip, int boyut)
        {
            byte[] dst = new byte[src.Length];
            int yari = boyut / 2;
            double[,] gauss = new double[boyut, boyut];
            double gTop = 0;
            for (int j = -yari; j <= yari; j++)
                for (int i = -yari; i <= yari; i++)
                {
                    double v = Math.Exp(-(i * i + j * j) / (2.0 * 1.5 * 1.5));
                    gauss[j + yari, i + yari] = v;
                    gTop += v;
                }

            int kap = boyut * boyut;
            int[] bD = new int[kap], gD = new int[kap], rD = new int[kap];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = y * stride + x * 3;
                    if (tip == 2)
                    {
                        int k = 0;
                        for (int j = -yari; j <= yari; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int rowOff = ny * stride;
                            for (int i = -yari; i <= yari; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = rowOff + nx * 3;
                                bD[k] = src[nIdx]; gD[k] = src[nIdx + 1]; rD[k] = src[nIdx + 2]; k++;
                            }
                        }
                        Array.Sort(bD); Array.Sort(gD); Array.Sort(rD);
                        dst[idx] = (byte)bD[kap / 2];
                        dst[idx + 1] = (byte)gD[kap / 2];
                        dst[idx + 2] = (byte)rD[kap / 2];
                    }
                    else
                    {
                        double tB = 0, tG = 0, tR = 0, bolen = (tip == 3) ? gTop : kap;
                        for (int j = -yari; j <= yari; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int rowOff = ny * stride;
                            for (int i = -yari; i <= yari; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = rowOff + nx * 3;
                                double a = (tip == 3) ? gauss[j + yari, i + yari] : 1.0;
                                tB += src[nIdx] * a; tG += src[nIdx + 1] * a; tR += src[nIdx + 2] * a;
                            }
                        }
                        dst[idx] = ClampByte((int)(tB / bolen));
                        dst[idx + 1] = ClampByte((int)(tG / bolen));
                        dst[idx + 2] = ClampByte((int)(tR / bolen));
                    }
                }
            }
            return dst;
        }

        private byte[] BitmapToBytes(Bitmap bmp, out int stride)
        {
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                stride = data.Stride;
                byte[] bytes = new byte[stride * bmp.Height];
                Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
                return bytes;
            }
            finally
            {
                bmp.UnlockBits(data);
            }
        }

        private Bitmap BytesToBitmap(byte[] bytes, int w, int h, int stride)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                Marshal.Copy(bytes, 0, data.Scan0, bytes.Length);
            }
            finally
            {
                bmp.UnlockBits(data);
            }
            return bmp;
        }

        private Point[] EkranNoktalariniResmeCevir(List<Point> ekranNoktalari)
        {
            int imgW = _orijinalBitmap.Width, imgH = _orijinalBitmap.Height;
            int boxW = pbOrijinal.ClientSize.Width, boxH = pbOrijinal.ClientSize.Height;

            float oran = Math.Min((float)boxW / imgW, (float)boxH / imgH);
            float cizilenW = imgW * oran;
            float cizilenH = imgH * oran;
            float offsetX = (boxW - cizilenW) / 2f;
            float offsetY = (boxH - cizilenH) / 2f;

            Point[] sonuc = new Point[ekranNoktalari.Count];
            for (int i = 0; i < ekranNoktalari.Count; i++)
            {
                int rx = (int)Math.Round((ekranNoktalari[i].X - offsetX) / oran);
                int ry = (int)Math.Round((ekranNoktalari[i].Y - offsetY) / oran);
                rx = Math.Min(imgW - 1, Math.Max(0, rx));
                ry = Math.Min(imgH - 1, Math.Max(0, ry));
                sonuc[i] = new Point(rx, ry);
            }
            return sonuc;
        }

        private byte ClampByte(int v) => (byte)(v < 0 ? 0 : (v > 255 ? 255 : v));

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbOrijinal.Image = null;
                GorselAtaVeTemizle(pbSonuc, null);
                _orijinalBitmap?.Dispose();
                _orijinalBitmap = null;
            }
            base.Dispose(disposing);
        }
    }
}