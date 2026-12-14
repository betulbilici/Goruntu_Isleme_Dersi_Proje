using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev6 : Form
    {
        private PictureBox pbOrijinal, pbSobel, pbPrewitt, pbRoberts;
        private Label lblBoyut, lblSobelDurum, lblPrewittDurum, lblRobertsDurum;
        private Label lblEsikDeger, lblOzet;
        private TrackBar trkEsik;
        private RadioButton rbModGri, rbModIkili, rbModVurgu;
        private Button btnUygula;

        private Bitmap _orijinalBitmap;
        private bool _islemSuruyor = false;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);

        public Hafta6Odev6()
        {
            Text = "Hafta 6 - Ödev 6 | Kenar Bulma Operatörleri (Sobel, Prewitt, Roberts)";
            Size = new Size(1280, 780);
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
                Width = 315,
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
                Width = 395,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnHafta7 = StilButon("Hafta 7 →", RenkMavi, Color.White, 120, 36);
            btnHafta7.Margin = new Padding(8, 0, 0, 0);
            btnHafta7.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev1());
            pnlNavButonlar.Controls.Add(btnHafta7);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Form1());
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 5", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev5());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 6",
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
                Text = "Kenar Bulma Operatörleri (Sobel, Prewitt, Roberts)",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // SAĞ KONTROL PANELİ İÇERİĞİ
            Label lblPanelBaslik = new Label
            {
                Text = "KENAR ALGILAMA AYARLARI",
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

            btnUygula = StilButon("Kenarları Bul", RenkMavi, Color.White, 175, 36);
            btnUygula.Location = new Point(16, 86);
            btnUygula.Click += async (s, e) => await KenarlariHesaplaAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 97, 36);
            btnTemizle.Location = new Point(199, 86);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            // Eşik Değeri TrackBar
            lblEsikDeger = new Label
            {
                Text = "Kenar Eşik Değeri (Threshold): 40",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 138),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblEsikDeger);

            trkEsik = new TrackBar
            {
                Location = new Point(16, 160),
                Width = 280,
                Height = 36,
                AutoSize = false,
                Minimum = 0,
                Maximum = 180,
                Value = 40,
                TickFrequency = 15
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Kenar Eşik Değeri (Threshold): {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            // Çıktı Görünüm Modu
            GroupBox grpMod = new GroupBox
            {
                Text = "Kenar Görselleştirme Modu",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 208),
                Size = new Size(280, 112)
            };
            pnlSag.Controls.Add(grpMod);

            rbModGri = new RadioButton { Text = "Gradyan Büyüklüğü (Gri Tonlama)", Location = new Point(12, 24), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbModIkili = new RadioButton { Text = "İkili Eşiklenmiş (Siyah-Beyaz Kenar)", Location = new Point(12, 50), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbModVurgu = new RadioButton { Text = "Orijinal Üzerine Kenar Vurgusu", Location = new Point(12, 76), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            grpMod.Controls.AddRange(new Control[] { rbModGri, rbModIkili, rbModVurgu });

            // Operatör Özeti Kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(16, 334),
                Size = new Size(280, 310),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "OPERATÖR KARŞILAŞTIRMASI",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "• Sobel (3×3): Merkez ağırlıklı (2x) gradyan hesabı ile gürültüye daha dayanıklıdır.\n\n" +
                       "• Prewitt (3×3): Yatay ve dikey yönde eşit ağırlıklı türev alarak keskin hatları çıkarır.\n\n" +
                       "• Roberts Cross (2×2): Çapraz piksel farklarına dayalı hızlı ve ince kenar tespiti yapar.\n\n" +
                       "Fotoğraf seçip 'Kenarları Bul' butonuna basın.",
                Font = new Font("Segoe UI", 8.7f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(256, 260)
            };
            pnlOzet.Controls.Add(lblOzet);

            // SOL 2x2 KARŞILAŞTIRMA KARTLARI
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
            tblKartlar.Controls.Add(KartOlustur("Sobel Operatörü (3×3)", "Hazır", out pbSobel, out lblSobelDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("Prewitt Operatörü (3×3)", "Hazır", out pbPrewitt, out lblPrewittDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("Roberts Cross Operatörü (2×2)", "Hazır", out pbRoberts, out lblRobertsDurum), 1, 1);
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
                    pbSobel.Image = null;
                    pbPrewitt.Image = null;
                    pbRoberts.Image = null;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            pbOrijinal.Image = null;
            pbSobel.Image = null;
            pbPrewitt.Image = null;
            pbRoberts.Image = null;
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblSobelDurum.Text = "Hazır";
            lblPrewittDurum.Text = "Hazır";
            lblRobertsDurum.Text = "Hazır";
        }

        private async Task KenarlariHesaplaAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblSobelDurum.Text = "Hesaplanıyor...";
            lblPrewittDurum.Text = "Hesaplanıyor...";
            lblRobertsDurum.Text = "Hesaplanıyor...";

            int esik = trkEsik.Value;
            int mod = rbModGri.Checked ? 0 : (rbModIkili.Checked ? 1 : 2);
            Bitmap kopya = (Bitmap)_orijinalBitmap.Clone();

            var sonuclar = await Task.Run(() =>
            {
                int w = kopya.Width, h = kopya.Height;
                BitmapData data = kopya.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                int stride = data.Stride;
                byte[] src = new byte[stride * h];
                Marshal.Copy(data.Scan0, src, 0, src.Length);
                kopya.UnlockBits(data);

                // Gri tonlama matrisi oluştur
                byte[,] gri = new byte[w, h];
                for (int y = 0; y < h; y++)
                {
                    int rowOff = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = rowOff + x * 3;
                        gri[x, y] = (byte)(0.114 * src[idx] + 0.587 * src[idx + 1] + 0.299 * src[idx + 2]);
                    }
                }

                Bitmap sobelBmp = KenarUygula(src, gri, w, h, stride, 0, esik, mod, out int sobelPiksel);
                Bitmap prewittBmp = KenarUygula(src, gri, w, h, stride, 1, esik, mod, out int prewittPiksel);
                Bitmap robertsBmp = KenarUygula(src, gri, w, h, stride, 2, esik, mod, out int robertsPiksel);

                return (sobelBmp, prewittBmp, robertsBmp, sobelPiksel, prewittPiksel, robertsPiksel);
            });

            kopya.Dispose();
            pbSobel.Image = sonuclar.sobelBmp;
            pbPrewitt.Image = sonuclar.prewittBmp;
            pbRoberts.Image = sonuclar.robertsBmp;

            lblSobelDurum.Text = $"{sonuclar.sobelPiksel:N0} px";
            lblPrewittDurum.Text = $"{sonuclar.prewittPiksel:N0} px";
            lblRobertsDurum.Text = $"{sonuclar.robertsPiksel:N0} px";

            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }

        private Bitmap KenarUygula(byte[] src, byte[,] gri, int w, int h, int stride, int operatorTip, int esik, int mod, out int kenarSayisi)
        {
            byte[] dst = new byte[src.Length];
            kenarSayisi = 0;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = y * stride + x * 3;
                    int gx = 0, gy = 0;

                    if (operatorTip == 0 && x > 0 && y > 0 && x < w - 1 && y < h - 1) // Sobel
                    {
                        gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1]
                           - 2 * gri[x - 1, y] + 2 * gri[x + 1, y]
                           - gri[x - 1, y + 1] + gri[x + 1, y + 1];

                        gy = -gri[x - 1, y - 1] - 2 * gri[x, y - 1] - gri[x + 1, y - 1]
                           + gri[x - 1, y + 1] + 2 * gri[x, y + 1] + gri[x + 1, y + 1];
                    }
                    else if (operatorTip == 1 && x > 0 && y > 0 && x < w - 1 && y < h - 1) // Prewitt
                    {
                        gx = -gri[x - 1, y - 1] + gri[x + 1, y - 1]
                           - gri[x - 1, y] + gri[x + 1, y]
                           - gri[x - 1, y + 1] + gri[x + 1, y + 1];

                        gy = -gri[x - 1, y - 1] - gri[x, y - 1] - gri[x + 1, y - 1]
                           + gri[x - 1, y + 1] + gri[x, y + 1] + gri[x + 1, y + 1];
                    }
                    else if (operatorTip == 2 && x < w - 1 && y < h - 1) // Roberts Cross
                    {
                        gx = gri[x, y] - gri[x + 1, y + 1];
                        gy = gri[x + 1, y] - gri[x, y + 1];
                    }

                    int mag = (int)Math.Sqrt(gx * gx + gy * gy);
                    if (mag > 255) mag = 255;

                    bool kenarMi = mag >= esik && esik > 0 ? true : (esik == 0 && mag > 0);
                    if (mag >= Math.Max(1, esik)) kenarSayisi++;

                    if (mod == 0) // Gradyan Büyüklüğü (Gri)
                    {
                        byte val = (byte)(mag < esik ? 0 : mag);
                        dst[idx] = val; dst[idx + 1] = val; dst[idx + 2] = val;
                    }
                    else if (mod == 1) // İkili Eşiklenmiş (Siyah-Beyaz)
                    {
                        byte val = (byte)(mag >= esik ? 255 : 0);
                        dst[idx] = val; dst[idx + 1] = val; dst[idx + 2] = val;
                    }
                    else // Orijinal Üzerine Mavi Kenar Vurgusu
                    {
                        if (mag >= Math.Max(15, esik))
                        {
                            dst[idx] = 233;     // B
                            dst[idx + 1] = 165; // G
                            dst[idx + 2] = 14;  // R
                        }
                        else
                        {
                            dst[idx] = src[idx];
                            dst[idx + 1] = src[idx + 1];
                            dst[idx + 2] = src[idx + 2];
                        }
                    }
                }
            }

            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData outData = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            Marshal.Copy(dst, 0, outData.Scan0, dst.Length);
            bmp.UnlockBits(outData);
            return bmp;
        }
    }
}
