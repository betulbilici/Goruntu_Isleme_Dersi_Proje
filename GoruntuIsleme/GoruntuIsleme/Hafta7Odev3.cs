using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta7Odev3 : Form
    {
        private PictureBox pbOrijinal, pbSonuc;
        private Label lblBoyut, lblSonucDurum, lblEnIyiResim, lblTekCumleAciklama, lblEsikDeger;
        private ComboBox cmbAlgoritma;
        private TrackBar trkEsik;
        private Button btnUygula;

        private Bitmap _orijinalBitmap;
        private bool _islemSuruyor = false;
        private bool _ozelFotoYuklendi = false;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta7Odev3()
        {
            Text = "Hafta 7 - Ödev 3 | Hafta 6 ve 7 Algoritmaları ve En İyi Kullanım Analizi";
            Size = new Size(1410, 820);
            MinimumSize = new Size(1200, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekResmiYukleVeCalistir();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 376,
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

            Button btnSonraki = StilButon("Ödev 4 →", RenkMavi, Color.White, 110, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev4());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 2", Color.White, RenkMavi, 110, 36);
            btnOnceki.FlatAppearance.BorderSize = 1;
            btnOnceki.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev2());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 7 • Ödev 3",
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
                Text = "Hafta 6 ve 7 Algoritmaları Test ve Yorum Platformu",
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            int icGen = 340;

            Label lblPanelBaslik = new Label
            {
                Text = "ALGORİTMA SEÇİMİ VE TEST",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(18, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, icGen, 36);
            btnFotoSec.Location = new Point(18, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Label lblAlgSec = new Label
            {
                Text = "Uygulanacak Algoritma (Hafta 6 ve 7):",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 88),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblAlgSec);

            cmbAlgoritma = new ComboBox
            {
                Location = new Point(18, 110),
                Width = icGen,
                DropDownWidth = 420,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbAlgoritma.Items.AddRange(new object[]
            {
                "1. Mean (Ortalama) Yumuşatma",
                "2. Median (Ortanca) Filtresi",
                "3. Gauss (Gaussian) Yumuşatma",
                "4. Laplacian / Kenar Netleştirme",
                "5. Sobel Kenar Bulma (3×3)",
                "6. Prewitt Kenar Bulma (3×3)",
                "7. Roberts Cross Kenar Bulma (2×2)"
            });
            cmbAlgoritma.SelectedIndex = 4;
            cmbAlgoritma.SelectedIndexChanged += async (s, e) =>
            {
                AciklamayiGuncelle();
                if (!_ozelFotoYuklendi)
                    OrnekResmiYukle();
                if (_orijinalBitmap != null)
                    await AlgoritmayiCalistirAsync();
            };
            pnlSag.Controls.Add(cmbAlgoritma);

            btnUygula = StilButon("Uygula", RenkMavi, Color.White, 224, 36);
            btnUygula.Location = new Point(18, 148);
            btnUygula.Click += async (s, e) => await AlgoritmayiCalistirAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Örneğe Dön", Color.White, RenkMavi, 108, 36);
            btnTemizle.Location = new Point(250, 148);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            lblEsikDeger = new Label
            {
                Text = "Kenar Eşik Değeri: 40",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(18, 196),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblEsikDeger);

            trkEsik = new TrackBar
            {
                Location = new Point(18, 218),
                Width = icGen,
                Height = 36,
                AutoSize = false,
                Minimum = 0,
                Maximum = 150,
                Value = 40,
                TickFrequency = 15
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Kenar Eşik Değeri: {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            Panel pnlYorum = new Panel
            {
                Location = new Point(18, 264),
                Size = new Size(icGen, 445),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlYorum);

            Label lblKartBaslik = new Label
            {
                Text = "SONUÇ VE SEBEP ANALİZİ",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlYorum.Controls.Add(lblKartBaslik);

            lblEnIyiResim = new Label
            {
                Font = new Font("Segoe UI", 8.9f, FontStyle.Bold),
                ForeColor = RenkMavi,
                Location = new Point(12, 38),
                Size = new Size(icGen - 24, 62)
            };
            pnlYorum.Controls.Add(lblEnIyiResim);

            lblTekCumleAciklama = new Label
            {
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 104),
                Size = new Size(icGen - 24, 330)
            };
            pnlYorum.Controls.Add(lblTekCumleAciklama);
            AciklamayiGuncelle();

            TableLayoutPanel tblAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(14, 4, 14, 14)
            };
            tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));
            tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));
            Controls.Add(tblAna);
            tblAna.BringToFront();

            TableLayoutPanel tblGoruntu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            tblGoruntu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblGoruntu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblAna.Controls.Add(tblGoruntu, 0, 0);

            tblGoruntu.Controls.Add(KartOlustur("En İyi Örnek Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblGoruntu.Controls.Add(KartOlustur("Uygulanan Algoritma Çıktısı", "Hazır", out pbSonuc, out lblSonucDurum), 1, 0);

            Panel pnlTabloKart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = RenkKart,
                Margin = new Padding(6, 6, 6, 0),
                Padding = new Padding(10)
            };
            tblAna.Controls.Add(pnlTabloKart, 0, 1);

            Label lblTabloBaslik = new Label
            {
                Text = "Hafta 6 ve 7 Algoritmaları – En İyi Görüntü Türü ve Tek Cümlelik Sebep Özeti",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Dock = DockStyle.Top,
                Height = 24
            };
            pnlTabloKart.Controls.Add(lblTabloBaslik);

            DataGridView dgvOzet = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 8.5f)
            };
            dgvOzet.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvOzet.DefaultCellStyle.Padding = new Padding(4);
            dgvOzet.DefaultCellStyle.BackColor = Color.White;
            dgvOzet.DefaultCellStyle.ForeColor = RenkMetinKoyu;
            dgvOzet.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 248, 255);
            dgvOzet.DefaultCellStyle.SelectionForeColor = RenkLacivert;
            dgvOzet.ColumnHeadersDefaultCellStyle.BackColor = RenkAcikMavi;
            dgvOzet.ColumnHeadersDefaultCellStyle.ForeColor = RenkLacivert;
            dgvOzet.ColumnHeadersDefaultCellStyle.SelectionBackColor = RenkAcikMavi;
            dgvOzet.ColumnHeadersDefaultCellStyle.SelectionForeColor = RenkLacivert;
            dgvOzet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
            dgvOzet.EnableHeadersVisualStyles = false;

            dgvOzet.Columns.Add("Algoritma", "Algoritma");
            dgvOzet.Columns.Add("EnIyiResim", "En İyi Sonuç Verdiği Görüntü");
            dgvOzet.Columns.Add("Sebep", "Neden Daha İyi Sonuç Verir? (1 Cümlelik Açıklama)");
            dgvOzet.Columns[0].FillWeight = 20;
            dgvOzet.Columns[1].FillWeight = 24;
            dgvOzet.Columns[2].FillWeight = 56;

            dgvOzet.Rows.Add("1. Mean (Ortalama)", "Hafif grenli manzara / arka plan", "Komşu piksellerin aritmetik ortalamasını alarak ince yüzey pürüzlerini ve hafif rastgele gürültüyü homojen biçimde yumuşatır.");
            dgvOzet.Rows.Add("2. Median (Ortanca)", "Tuz-biber (Salt-Pepper) gürültülü resim", "Sıralamadaki ortanca pikseli seçtiği için uç siyah-beyaz gürültü noktalarını kenarları bulanıklaştırmadan tamamen temizler.");
            dgvOzet.Rows.Add("3. Gauss Yumuşatma", "Portre / cilt dokusu ve doğal sahneler", "Merkez piksele daha yüksek ağırlık veren çan eğrisi dağılımı sayesinde doğal geçişleri bozmadan yumuşak bir bulanıklık sağlar.");
            dgvOzet.Rows.Add("4. Laplacian Netleştirme", "Hafif bulanık yazı, doku ve makro çekim", "İkinci derece türevle ani parlaklık değişimlerini güçlendirerek bulanıklaşmış kenar ve ince detayları tekrar keskinleştirir.");
            dgvOzet.Rows.Add("5. Sobel (3×3)", "Doğal manzara ve nesne silüetleri", "Merkez satır ve sütuna 2 kat ağırlık vererek hem gürültüyü bastırır hem de yatay-dikey-eğik kenarları güçlü biçimde çıkarır.");
            dgvOzet.Rows.Add("6. Prewitt (3×3)", "Bina, pencere ve geometrik yapılar", "Komşu piksellere eşit ağırlık vererek keskin dikey ve yatay mimari hatları hızlı ve net biçimde ayrıştırır.");
            dgvOzet.Rows.Add("7. Roberts Cross (2×2)", "Yüksek kontrastlı çapraz hat / grafik", "2×2 çapraz piksel farklarını kullandığı için yüksek kontrastlı ve keskin köşeli görüntülerde en ince kenarları en hızlı şekilde bulur.");

            dgvOzet.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < cmbAlgoritma.Items.Count)
                {
                    _ozelFotoYuklendi = false;
                    cmbAlgoritma.SelectedIndex = e.RowIndex;
                }
            };

            pnlTabloKart.Controls.Add(dgvOzet);
            dgvOzet.BringToFront();
        }

        private void OrnekResmiYukle()
        {
            Bitmap yeni = OrnekResimUret(cmbAlgoritma.SelectedIndex, 520, 320);
            GorseliAta(pbOrijinal, yeni, disposeOld: false);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = yeni;
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
        }

        private async void OrnekResmiYukleVeCalistir()
        {
            OrnekResmiYukle();
            await AlgoritmayiCalistirAsync();
        }

        private static Bitmap OrnekResimUret(int idx, int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            Random rnd = new Random(100 + idx);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                switch (idx)
                {
                    case 0:
                        using (LinearGradientBrush sky = new LinearGradientBrush(new Rectangle(0, 0, w, h), Color.FromArgb(125, 211, 252), Color.FromArgb(209, 250, 229), LinearGradientMode.Vertical))
                            g.FillRectangle(sky, 0, 0, w, h);
                        for (int i = 0; i < 3500; i++)
                            g.FillRectangle(new SolidBrush(Color.FromArgb(35, rnd.Next(256), rnd.Next(256), rnd.Next(256))), rnd.Next(w), rnd.Next(h), 3, 3);
                        break;
                    case 1:
                        g.Clear(Color.FromArgb(226, 232, 240));
                        g.FillRectangle(Brushes.SlateGray, 90, 65, 340, 190);
                        for (int i = 0; i < 4500; i++)
                        {
                            Brush b = (i % 2 == 0) ? Brushes.White : Brushes.Black;
                            g.FillRectangle(b, rnd.Next(w), rnd.Next(h), 3, 3);
                        }
                        break;
                    case 2:
                        g.Clear(Color.FromArgb(241, 245, 249));
                        g.FillEllipse(new SolidBrush(Color.FromArgb(253, 214, 186)), w / 2 - 80, 48, 160, 210);
                        g.FillEllipse(Brushes.DarkSlateGray, w / 2 - 38, 118, 22, 14);
                        g.FillEllipse(Brushes.DarkSlateGray, w / 2 + 16, 118, 22, 14);
                        break;
                    case 3:
                        g.Clear(Color.White);
                        using (Font f = new Font("Segoe UI", 30f, FontStyle.Bold))
                            g.DrawString("SHARPEN 2026", f, Brushes.DimGray, 82, 118);
                        break;
                    case 4:
                        g.Clear(Color.FromArgb(186, 230, 253));
                        g.FillPolygon(Brushes.SlateGray, new[] { new Point(0, 240), new Point(140, 95), new Point(290, 200), new Point(410, 80), new Point(w, 240) });
                        g.FillRectangle(Brushes.ForestGreen, 0, 225, w, h - 225);
                        break;
                    case 5:
                        g.Clear(Color.FromArgb(226, 232, 240));
                        g.FillRectangle(Brushes.DarkSlateGray, 80, 36, 360, 248);
                        using (Pen p = new Pen(Color.White, 3f))
                            for (int y = 60; y < 250; y += 46)
                                for (int x = 105; x < 400; x += 64)
                                    g.DrawRectangle(p, x, y, 42, 28);
                        break;
                    default:
                        g.Clear(Color.Black);
                        using (Pen p = new Pen(Color.White, 5f))
                        {
                            g.DrawLine(p, 40, 30, w - 40, h - 30);
                            g.DrawLine(p, w - 40, 30, 40, h - 30);
                            g.DrawRectangle(p, 150, 70, 220, 180);
                        }
                        break;
                }
            }
            return bmp;
        }

        private void AciklamayiGuncelle()
        {
            switch (cmbAlgoritma.SelectedIndex)
            {
                case 0:
                    lblEnIyiResim.Text = "En İyi Örnek:\nHafif Grenli Manzara / Arka Plan";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\nKomşu piksellerin aritmetik ortalamasını alarak ince yüzey pürüzlerini ve hafif rastgele gürültüyü homojen biçimde yumuşatır.\n\n• Not: Keskin kenarlı yazılarda harf sınırlarını bulandırabilir.";
                    break;
                case 1:
                    lblEnIyiResim.Text = "En İyi Örnek:\nTuz-Biber Gürültülü Resim";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\nSıralamadaki ortanca (median) pikseli seçtiği için uç siyah-beyaz gürültü noktalarını kenarları bulanıklaştırmadan tamamen temizler.\n\n• Not: Doğrusal olmayan yapısı sayesinde kenar keskinliğini korur.";
                    break;
                case 2:
                    lblEnIyiResim.Text = "En İyi Örnek:\nPortre / Cilt Dokusu ve Doğal Sahneler";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\nMerkez piksele daha yüksek ağırlık veren çan eğrisi dağılımı sayesinde doğal geçişleri bozmadan yumuşak bir bulanıklık sağlar.\n\n• Not: Kenar bulma öncesi gürültü bastırma adımı olarak da idealdir.";
                    break;
                case 3:
                    lblEnIyiResim.Text = "En İyi Örnek:\nHafif Bulanık Yazı ve Makro Çekim";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\nİkinci derece türevle ani parlaklık değişimlerini güçlendirerek bulanıklaşmış kenar ve ince detayları tekrar keskinleştirir.\n\n• Not: Gürültülü resimlerde gürültüyü de belirginleştirebilir.";
                    break;
                case 4:
                    lblEnIyiResim.Text = "En İyi Örnek:\nDoğal Manzara ve Nesne Silüetleri";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\nMerkez satır ve sütuna 2 kat ağırlık vererek hem gürültüyü bastırır hem de yatay, dikey ve eğik kenarları güçlü biçimde çıkarır.\n\n• Not: Genel amaçlı kenar tespitinde en dengeli operatördür.";
                    break;
                case 5:
                    lblEnIyiResim.Text = "En İyi Örnek:\nBina, Pencere ve Geometrik Yapılar";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\nKomşu piksellere eşit ağırlık vererek keskin dikey ve yatay mimari hatları hızlı ve net biçimde ayrıştırır.\n\n• Not: Sobel'e göre gürültüye biraz daha duyarlıdır.";
                    break;
                default:
                    lblEnIyiResim.Text = "En İyi Örnek:\nYüksek Kontrastlı Çapraz Hat / Grafik";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\n2×2 çapraz piksel farklarını kullandığı için yüksek kontrastlı ve keskin köşeli görüntülerde en ince kenarları en hızlı şekilde bulur.\n\n• Not: Bulanık görüntülerde kenarları yakalamakta zorlanır.";
                    break;
            }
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

            pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(248, 250, 252) };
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

        private static void GorseliAta(PictureBox pb, Bitmap yeni, bool disposeOld = true)
        {
            Image eski = pb.Image;
            pb.Image = yeni;
            if (disposeOld && !ReferenceEquals(eski, yeni))
                eski?.Dispose();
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
                    _ozelFotoYuklendi = true;
                    GorseliAta(pbOrijinal, yeni, disposeOld: false);
                    _orijinalBitmap?.Dispose();
                    _orijinalBitmap = yeni;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    _ = AlgoritmayiCalistirAsync();
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            _ozelFotoYuklendi = false;
            OrnekResmiYukleVeCalistir();
        }

        private async Task AlgoritmayiCalistirAsync()
        {
            if (_islemSuruyor || _orijinalBitmap == null) return;

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblSonucDurum.Text = "İşleniyor...";

            int secim = cmbAlgoritma.SelectedIndex;
            int esik = trkEsik.Value;
            Bitmap kopya = (Bitmap)_orijinalBitmap.Clone();

            Bitmap sonuc = await Task.Run(() =>
            {
                int w = kopya.Width, h = kopya.Height;
                BitmapData data = kopya.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                int stride = data.Stride;
                byte[] src = new byte[stride * h];
                Marshal.Copy(data.Scan0, src, 0, src.Length);
                kopya.UnlockBits(data);

                byte[] dst = new byte[stride * h];
                Array.Copy(src, dst, src.Length);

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

                if (secim == 0)
                {
                    for (int y = 1; y < h - 1; y++)
                        for (int x = 1; x < w - 1; x++)
                        {
                            int sB = 0, sG = 0, sR = 0;
                            for (int j = -1; j <= 1; j++)
                                for (int i = -1; i <= 1; i++)
                                {
                                    int idx = (y + j) * stride + (x + i) * 3;
                                    sB += src[idx]; sG += src[idx + 1]; sR += src[idx + 2];
                                }
                            int dIdx = y * stride + x * 3;
                            dst[dIdx] = (byte)(sB / 9); dst[dIdx + 1] = (byte)(sG / 9); dst[dIdx + 2] = (byte)(sR / 9);
                        }
                }
                else if (secim == 1)
                {
                    int[] bArr = new int[9], gArr = new int[9], rArr = new int[9];
                    for (int y = 1; y < h - 1; y++)
                        for (int x = 1; x < w - 1; x++)
                        {
                            int k = 0;
                            for (int j = -1; j <= 1; j++)
                                for (int i = -1; i <= 1; i++)
                                {
                                    int idx = (y + j) * stride + (x + i) * 3;
                                    bArr[k] = src[idx]; gArr[k] = src[idx + 1]; rArr[k] = src[idx + 2];
                                    k++;
                                }
                            Array.Sort(bArr); Array.Sort(gArr); Array.Sort(rArr);
                            int dIdx = y * stride + x * 3;
                            dst[dIdx] = (byte)bArr[4]; dst[dIdx + 1] = (byte)gArr[4]; dst[dIdx + 2] = (byte)rArr[4];
                        }
                }
                else if (secim == 2)
                {
                    int[,] gK = { { 1, 2, 1 }, { 2, 4, 2 }, { 1, 2, 1 } };
                    for (int y = 1; y < h - 1; y++)
                        for (int x = 1; x < w - 1; x++)
                        {
                            int sB = 0, sG = 0, sR = 0;
                            for (int j = -1; j <= 1; j++)
                                for (int i = -1; i <= 1; i++)
                                {
                                    int wgt = gK[j + 1, i + 1];
                                    int idx = (y + j) * stride + (x + i) * 3;
                                    sB += src[idx] * wgt; sG += src[idx + 1] * wgt; sR += src[idx + 2] * wgt;
                                }
                            int dIdx = y * stride + x * 3;
                            dst[dIdx] = (byte)(sB / 16); dst[dIdx + 1] = (byte)(sG / 16); dst[dIdx + 2] = (byte)(sR / 16);
                        }
                }
                else if (secim == 3)
                {
                    int[,] lapK = { { 0, -1, 0 }, { -1, 5, -1 }, { 0, -1, 0 } };
                    for (int y = 1; y < h - 1; y++)
                        for (int x = 1; x < w - 1; x++)
                        {
                            int sB = 0, sG = 0, sR = 0;
                            for (int j = -1; j <= 1; j++)
                                for (int i = -1; i <= 1; i++)
                                {
                                    int wgt = lapK[j + 1, i + 1];
                                    int idx = (y + j) * stride + (x + i) * 3;
                                    sB += src[idx] * wgt; sG += src[idx + 1] * wgt; sR += src[idx + 2] * wgt;
                                }
                            int dIdx = y * stride + x * 3;
                            dst[dIdx] = (byte)Math.Min(255, Math.Max(0, sB));
                            dst[dIdx + 1] = (byte)Math.Min(255, Math.Max(0, sG));
                            dst[dIdx + 2] = (byte)Math.Min(255, Math.Max(0, sR));
                        }
                }
                else if (secim == 4)
                {
                    Array.Clear(dst, 0, dst.Length);
                    for (int y = 1; y < h - 1; y++)
                        for (int x = 1; x < w - 1; x++)
                        {
                            int gx = Math.Abs(-gri[x - 1, y - 1] + gri[x + 1, y - 1] - 2 * gri[x - 1, y] + 2 * gri[x + 1, y] - gri[x - 1, y + 1] + gri[x + 1, y + 1]);
                            int gy = Math.Abs(gri[x - 1, y - 1] + 2 * gri[x, y - 1] + gri[x + 1, y - 1] - gri[x - 1, y + 1] - 2 * gri[x, y + 1] - gri[x + 1, y + 1]);
                            int gVal = Math.Min(255, gx + gy);
                            byte v = (byte)(gVal >= esik ? gVal : 0);
                            int dIdx = y * stride + x * 3;
                            dst[dIdx] = dst[dIdx + 1] = dst[dIdx + 2] = v;
                        }
                }
                else if (secim == 5)
                {
                    Array.Clear(dst, 0, dst.Length);
                    for (int y = 1; y < h - 1; y++)
                        for (int x = 1; x < w - 1; x++)
                        {
                            int gx = Math.Abs(-gri[x - 1, y - 1] + gri[x + 1, y - 1] - gri[x - 1, y] + gri[x + 1, y] - gri[x - 1, y + 1] + gri[x + 1, y + 1]);
                            int gy = Math.Abs(gri[x - 1, y - 1] + gri[x, y - 1] + gri[x + 1, y - 1] - gri[x - 1, y + 1] - gri[x, y + 1] - gri[x + 1, y + 1]);
                            int gVal = Math.Min(255, gx + gy);
                            byte v = (byte)(gVal >= esik ? gVal : 0);
                            int dIdx = y * stride + x * 3;
                            dst[dIdx] = dst[dIdx + 1] = dst[dIdx + 2] = v;
                        }
                }
                else
                {
                    Array.Clear(dst, 0, dst.Length);
                    for (int y = 0; y < h - 1; y++)
                        for (int x = 0; x < w - 1; x++)
                        {
                            int gx = Math.Abs(gri[x, y] - gri[x + 1, y + 1]);
                            int gy = Math.Abs(gri[x + 1, y] - gri[x, y + 1]);
                            int gVal = Math.Min(255, gx + gy);
                            byte v = (byte)(gVal >= esik ? gVal : 0);
                            int dIdx = y * stride + x * 3;
                            dst[dIdx] = dst[dIdx + 1] = dst[dIdx + 2] = v;
                        }
                }

                Bitmap outBmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                BitmapData outData = outBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                Marshal.Copy(dst, 0, outData.Scan0, dst.Length);
                outBmp.UnlockBits(outData);
                return outBmp;
            });

            kopya.Dispose();
            GorseliAta(pbSonuc, sonuc);
            lblSonucDurum.Text = "Tamamlandı";
            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbOrijinal?.Image?.Dispose();
                pbSonuc?.Image?.Dispose();
                _orijinalBitmap?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}