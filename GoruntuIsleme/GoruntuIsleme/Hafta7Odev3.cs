using System;
using System.Drawing;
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
            Size = new Size(1340, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            // 1. SAĞ KONTROL PANELİ
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 330,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Controls.Add(pnlSag);

            // 2. ÜST BAŞLIK BARI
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
                Width = 385,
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
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Form1());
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
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // SAĞ KONTROL PANELİ İÇERİĞİ
            Label lblPanelBaslik = new Label
            {
                Text = "ALGORİTMA SEÇİMİ VE TEST",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 295, 36);
            btnFotoSec.Location = new Point(16, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Label lblAlgSec = new Label
            {
                Text = "Uygulanacak Algoritma (Hafta 6 ve 7):",
                ForeColor = RenkMetinGri,
                Location = new Point(16, 88),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblAlgSec);

            cmbAlgoritma = new ComboBox
            {
                Location = new Point(16, 110),
                Width = 295,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbAlgoritma.Items.AddRange(new object[]
            {
                "1. Mean (Ortalama) Yumuşatma [Hafta 6]",
                "2. Median (Ortanca) Filtresi [Hafta 6]",
                "3. Gauss (Gaussian) Yumuşatma [Hafta 6]",
                "4. Laplacian / Kenar Netleştirme [Hafta 6]",
                "5. Sobel Kenar Bulma (3×3) [Hafta 7]",
                "6. Prewitt Kenar Bulma (3×3) [Hafta 7]",
                "7. Roberts Cross Kenar Bulma (2×2) [Hafta 7]"
            });
            cmbAlgoritma.SelectedIndex = 4;
            cmbAlgoritma.SelectedIndexChanged += async (s, e) =>
            {
                AciklamayiGuncelle();
                if (_orijinalBitmap != null) await AlgoritmayiCalistirAsync();
            };
            pnlSag.Controls.Add(cmbAlgoritma);

            btnUygula = StilButon("Uygula", RenkMavi, Color.White, 185, 36);
            btnUygula.Location = new Point(16, 148);
            btnUygula.Click += async (s, e) => await AlgoritmayiCalistirAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 102, 36);
            btnTemizle.Location = new Point(209, 148);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            lblEsikDeger = new Label
            {
                Text = "Kenar Eşik Değeri: 40",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 196),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblEsikDeger);

            trkEsik = new TrackBar
            {
                Location = new Point(16, 218),
                Width = 295,
                Height = 36,
                AutoSize = false,
                Minimum = 0,
                Maximum = 150,
                Value = 40,
                TickFrequency = 15
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Kenar Eşik Değeri: {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            // Seçili Algoritma İçin Önerilen Görüntü & Tek Cümlelik Yorum Kartı
            Panel pnlYorum = new Panel
            {
                Location = new Point(16, 264),
                Size = new Size(295, 410),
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
                Size = new Size(271, 60)
            };
            pnlYorum.Controls.Add(lblEnIyiResim);

            lblTekCumleAciklama = new Label
            {
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 102),
                Size = new Size(271, 295)
            };
            pnlYorum.Controls.Add(lblTekCumleAciklama);
            AciklamayiGuncelle();

            // SOL ANA ALAN: Üstte 2 PictureBox, Altta Tüm Algoritmaların Özet Tablosu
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

            tblGoruntu.Controls.Add(KartOlustur("Orijinal Örnek Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblGoruntu.Controls.Add(KartOlustur("Uygulanan Algoritma Çıktısı", "Hazır", out pbSonuc, out lblSonucDurum), 1, 0);

            // Alt Kısım: 7 Algoritmanın Özet Karşılaştırma Tablosu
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
                    cmbAlgoritma.SelectedIndex = e.RowIndex;
            };

            pnlTabloKart.Controls.Add(dgvOzet);
            dgvOzet.BringToFront();
        }

        private void AciklamayiGuncelle()
        {
            switch (cmbAlgoritma.SelectedIndex)
            {
                case 0:
                    lblEnIyiResim.Text = "En İyi Örnek:\nHafif Grenli Manzara / Arka Plan";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\n" +
                        "Komşu piksellerin aritmetik ortalamasını alarak ince yüzey pürüzlerini ve hafif rastgele gürültüyü homojen biçimde yumuşatır.\n\n" +
                        "• Not: Keskin kenarlı yazılarda harf sınırlarını bulandırabilir.";
                    break;
                case 1:
                    lblEnIyiResim.Text = "En İyi Örnek:\nTuz-Biber Gürültülü Resim";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\n" +
                        "Sıralamadaki ortanca (median) pikseli seçtiği için uç siyah-beyaz gürültü noktalarını kenarları bulanıklaştırmadan tamamen temizler.\n\n" +
                        "• Not: Doğrusal olmayan yapısı sayesinde kenar keskinliğini korur.";
                    break;
                case 2:
                    lblEnIyiResim.Text = "En İyi Örnek:\nPortre / Cilt Dokusu ve Doğal Sahneler";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\n" +
                        "Merkez piksele daha yüksek ağırlık veren çan eğrisi dağılımı sayesinde doğal geçişleri bozmadan yumuşak bir bulanıklık sağlar.\n\n" +
                        "• Not: Kenar bulma öncesi gürültü bastırma adımı olarak da idealdir.";
                    break;
                case 3:
                    lblEnIyiResim.Text = "En İyi Örnek:\nHafif Bulanık Yazı ve Makro Çekim";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\n" +
                        "İkinci derece türevle ani parlaklık değişimlerini güçlendirerek bulanıklaşmış kenar ve ince detayları tekrar keskinleştirir.\n\n" +
                        "• Not: Gürültülü resimlerde gürültüyü de belirginleştirebilir.";
                    break;
                case 4:
                    lblEnIyiResim.Text = "En İyi Örnek:\nDoğal Manzara ve Nesne Silüetleri";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\n" +
                        "Merkez satır ve sütuna 2 kat ağırlık vererek hem gürültüyü bastırır hem de yatay, dikey ve eğik kenarları güçlü biçimde çıkarır.\n\n" +
                        "• Not: Genel amaçlı kenar tespitinde en dengeli operatördür.";
                    break;
                case 5:
                    lblEnIyiResim.Text = "En İyi Örnek:\nBina, Pencere ve Geometrik Yapılar";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\n" +
                        "Komşu piksellere eşit ağırlık vererek keskin dikey ve yatay mimari hatları hızlı ve net biçimde ayrıştırır.\n\n" +
                        "• Not: Sobel'e göre gürültüye biraz daha duyarlıdır.";
                    break;
                default:
                    lblEnIyiResim.Text = "En İyi Örnek:\nYüksek Kontrastlı Çapraz Hat / Grafik";
                    lblTekCumleAciklama.Text = "Tek Cümlelik Sebep:\n" +
                        "2×2 çapraz piksel farklarını kullandığı için yüksek kontrastlı ve keskin köşeli görüntülerde en ince kenarları en hızlı şekilde bulur.\n\n" +
                        "• Not: Bulanık görüntülerde kenarları yakalamakta zorlanır.";
                    break;
            }
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            Panel kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = RenkKart,
                Margin = new Padding(6),
                Padding = new Padding(10)
            };

            Panel pnlKartUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 26,
                BackColor = Color.Transparent
            };
            kart.Controls.Add(pnlKartUst);

            lblRozet = new Label
            {
                Text = rozetMetin,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(5, 2, 5, 2)
            };
            pnlKartUst.Controls.Add(lblRozet);

            Label lbl = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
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

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap yuklenen = new Bitmap(ofd.FileName))
                    {
                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = new Bitmap(yuklenen.Width, yuklenen.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(_orijinalBitmap))
                            g.DrawImage(yuklenen, 0, 0, yuklenen.Width, yuklenen.Height);
                    }
                    pbOrijinal.Image = _orijinalBitmap;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    _ = AlgoritmayiCalistirAsync();
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            pbOrijinal.Image = null;
            pbSonuc.Image = null;
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblSonucDurum.Text = "Hazır";
        }

        private async Task AlgoritmayiCalistirAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                        gri[x, y] = (byte)((src[i] + src[i + 1] + src[i + 2]) / 3);
                    }
                }

                if (secim == 0) // 1. Mean (3x3)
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
                else if (secim == 1) // 2. Median (3x3)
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
                else if (secim == 2) // 3. Gauss (3x3 ağırlıklı)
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
                else if (secim == 3) // 4. Laplacian Netleştirme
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
                else if (secim == 4) // 5. Sobel (3x3)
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
                            dst[dIdx] = v; dst[dIdx + 1] = v; dst[dIdx + 2] = v;
                        }
                }
                else if (secim == 5) // 6. Prewitt (3x3)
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
                            dst[dIdx] = v; dst[dIdx + 1] = v; dst[dIdx + 2] = v;
                        }
                }
                else // 7. Roberts Cross (2x2)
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
                            dst[dIdx] = v; dst[dIdx + 1] = v; dst[dIdx + 2] = v;
                        }
                }

                Bitmap outBmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                BitmapData outData = outBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                Marshal.Copy(dst, 0, outData.Scan0, dst.Length);
                outBmp.UnlockBits(outData);
                return outBmp;
            });

            kopya.Dispose();
            pbSonuc.Image = sonuc;
            lblSonucDurum.Text = "Tamamlandı";
            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }
    }
}