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
    public class Hafta7Odev6 : Form
    {
        private PictureBox pbOrijinal, pbListeYontemi, pbDiziYontemi;
        private Label lblBoyut, lblListeDurum, lblDiziDurum, lblEsikDeger;
        private ComboBox cmbMatrisTuru;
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

        public Hafta7Odev6()
        {
            Text = "Hafta 7 - Ödev 6 | List<int[,]> Şablon Yapısı ile Yönlü Kenar Bulma";
            Size = new Size(1380, 820);
            MinimumSize = new Size(1180, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekGorseliYukle();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 335,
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

            Button btnOdev7 = FormGezintiYardimcisi.OvalNavButonOlustur("Ödev 7 →", true, 120, 36);
            btnOdev7.Margin = new Padding(8, 0, 0, 0);
            btnOdev7.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev7());
            pnlNavButonlar.Controls.Add(btnOdev7);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 120, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.FlatAppearance.BorderSize = 1;
            btnAnaMenu.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.AnaFormaDon(this);
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 5", Color.White, RenkMavi, 110, 36);
            btnOnceki.FlatAppearance.BorderSize = 1;
            btnOnceki.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev5());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 7 • Ödev 6",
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
                Text = "List<int[,]> Şablon Yapısı ile Sınır Bulma (Kirsch / Compass / Robinson / Sobel)",
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(195, 20)
            };
            pnlUst.Controls.Add(lblBaslik);

            int icGen = 300;

            Label lblPanelBaslik = new Label
            {
                Text = "MATRİS VE YAPI KONTROLLERİ",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 146, 36);
            btnFotoSec.Location = new Point(16, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnOrnek = StilButon("Örnek Görsel", Color.FromArgb(51, 65, 85), Color.White, 146, 36);
            btnOrnek.Location = new Point(170, 42);
            btnOrnek.Click += async (s, e) =>
            {
                if (_islemSuruyor) return;
                OrnekGorseliYukle();
                await SinirBulUygulaAsync();
            };
            pnlSag.Controls.Add(btnOrnek);

            btnUygula = StilButon("Sınır Bul", RenkMavi, Color.White, 192, 36);
            btnUygula.Location = new Point(16, 86);
            btnUygula.Click += async (s, e) => await SinirBulUygulaAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 100, 36);
            btnTemizle.Location = new Point(216, 86);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            Label lblMatris = new Label
            {
                Text = "List<int[,]> Matris Seti Seçimi:",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 134),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblMatris);

            cmbMatrisTuru = new ComboBox
            {
                Location = new Point(16, 156),
                Width = icGen,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMatrisTuru.Items.AddRange(new object[]
            {
                "1. Kirsch Şablon Listesi (8 × 3×3)",
                "2. Compass Şablon Listesi (8 × 3×3)",
                "3. Robinson Şablon Listesi (8 × 3×3)",
                "4. Sobel Şablon Listesi (8 × 3×3)"
            });
            cmbMatrisTuru.SelectedIndex = 0;
            cmbMatrisTuru.SelectedIndexChanged += async (s, e) =>
            {
                if (_orijinalBitmap != null) await SinirBulUygulaAsync();
            };
            pnlSag.Controls.Add(cmbMatrisTuru);

            lblEsikDeger = new Label
            {
                Text = "Kenar Eşik Değeri: 50",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 192),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblEsikDeger);

            trkEsik = new TrackBar
            {
                Location = new Point(16, 214),
                Width = icGen,
                Height = 36,
                AutoSize = false,
                Minimum = 15,
                Maximum = 200,
                Value = 50,
                TickFrequency = 25
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Kenar Eşik Değeri: {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            Panel pnlBilgi = new Panel
            {
                Location = new Point(16, 258),
                Size = new Size(icGen, 455),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlBilgi);

            Label lblBilgiBaslik = new Label
            {
                Text = "KOD MANTIĞI VE LİSTE YAPISI",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlBilgi.Controls.Add(lblBilgiBaslik);

            Label lblAciklama = new Label
            {
                Text = string.Join(Environment.NewLine, new[]
                {
                    "• Anlaşılır Değişken Adları:",
                    "  cr→sagKomsu, cl→solKomsu, cu→ustKomsu, cd→altKomsu, clu→solUst, cru→sagUst, cld→solAlt, crd→sagAlt olarak yeniden adlandırıldı.",
                    "",
                    "• List<int[,]> Nasıl Çalışır?",
                    "  Her eleman 3×3 boyutunda bir yön çekirdeği tutar. sablonListesi[i] ile 8 yön tek döngüde gezilir ve en büyük tepki seçilir.",
                    "",
                    "• Diğer Ödevlerde Kullanımı:",
                    "  Algoritma sabit kalır; yalnızca listedeki matris değerleri (Kirsch, Compass, Robinson, Sobel) değiştirilerek sonuç üretilir."
                }),
                Font = new Font("Segoe UI", 8.4f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(icGen - 24, 405)
            };
            pnlBilgi.Controls.Add(lblAciklama);

            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(14, 4, 14, 14)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            Controls.Add(tblKartlar);
            tblKartlar.BringToFront();

            tblKartlar.Controls.Add(KartOlustur("Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("1. List<int[,]> Yapısı (Sarı Sınır)", "Hazır", out pbListeYontemi, out lblListeDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Dönüştürülen 8×9 Matris Yöntemi", "Hazır", out pbDiziYontemi, out lblDiziDurum), 2, 0);
        }

        private void OrnekGorseliYukle()
        {
            int w = 520, h = 420;
            Bitmap yeni = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(yeni))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(42, 115, 210));

                using (SolidBrush yesilSap = new SolidBrush(Color.FromArgb(45, 135, 65)))
                using (SolidBrush sariTac = new SolidBrush(Color.FromArgb(250, 204, 21)))
                using (SolidBrush turuncuGolge = new SolidBrush(Color.FromArgb(234, 138, 12)))
                {
                    int[] merkezX = { 120, 215, 315, 405 };
                    int[] tepeY = { 130, 85, 110, 145 };
                    for (int i = 0; i < merkezX.Length; i++)
                    {
                        int x = merkezX[i], y = tepeY[i];
                        g.FillRectangle(yesilSap, x - 6, y + 85, 12, h - (y + 85));
                        g.FillPolygon(yesilSap, new[] { new Point(x, y + 170), new Point(x - 45, y + 115), new Point(x - 10, y + 195) });
                        g.FillPolygon(yesilSap, new[] { new Point(x, y + 190), new Point(x + 48, y + 135), new Point(x + 12, y + 215) });

                        g.FillEllipse(sariTac, x - 36, y, 72, 95);
                        g.FillPolygon(turuncuGolge, new[] { new Point(x - 32, y + 18), new Point(x, y + 92), new Point(x - 6, y + 12) });
                        g.FillPolygon(sariTac, new[] { new Point(x - 34, y + 20), new Point(x - 18, y - 12), new Point(x, y + 24), new Point(x + 18, y - 12), new Point(x + 34, y + 20) });
                    }
                }
            }

            GorseliAta(pbOrijinal, yeni, disposeOld: false);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = yeni;
            lblBoyut.Text = $"{w}×{h}";
        }

        private static List<int[,]> SablonMatrisListesiGetir(int secim)
        {
            switch (secim)
            {
                case 0: // Kirsch
                    return new List<int[,]>
                    {
                        new int[,] { { -3, -3,  5 }, { -3,  0,  5 }, { -3, -3,  5 } },
                        new int[,] { { -3,  5,  5 }, { -3,  0,  5 }, { -3, -3, -3 } },
                        new int[,] { {  5,  5,  5 }, { -3,  0, -3 }, { -3, -3, -3 } },
                        new int[,] { {  5,  5, -3 }, {  5,  0, -3 }, { -3, -3, -3 } },
                        new int[,] { {  5, -3, -3 }, {  5,  0, -3 }, {  5, -3, -3 } },
                        new int[,] { { -3, -3, -3 }, {  5,  0, -3 }, {  5,  5, -3 } },
                        new int[,] { { -3, -3, -3 }, { -3,  0, -3 }, {  5,  5,  5 } },
                        new int[,] { { -3, -3, -3 }, { -3,  0,  5 }, { -3,  5,  5 } }
                    };
                case 1: // Compass
                    return new List<int[,]>
                    {
                        new int[,] { { -1, -1,  1 }, { -1, -2,  1 }, { -1, -1,  1 } },
                        new int[,] { { -1,  1,  1 }, { -1, -2,  1 }, { -1, -1,  1 } },
                        new int[,] { {  1,  1,  1 }, { -1, -2,  1 }, { -1, -1, -1 } },
                        new int[,] { {  1,  1,  1 }, {  1, -2, -1 }, {  1, -1, -1 } },
                        new int[,] { {  1, -1, -1 }, {  1, -2, -1 }, {  1, -1, -1 } },
                        new int[,] { {  1, -1, -1 }, {  1, -2, -1 }, {  1,  1, -1 } },
                        new int[,] { { -1, -1, -1 }, { -1, -2, -1 }, {  1,  1,  1 } },
                        new int[,] { { -1, -1,  1 }, { -1, -2,  1 }, {  1,  1,  1 } }
                    };
                case 2: // Robinson
                    return new List<int[,]>
                    {
                        new int[,] { { -1,  0,  1 }, { -1,  0,  1 }, { -1,  0,  1 } },
                        new int[,] { {  0,  1,  1 }, { -1,  0,  1 }, { -1, -1,  0 } },
                        new int[,] { {  1,  1,  1 }, {  0,  0,  0 }, { -1, -1, -1 } },
                        new int[,] { {  1,  1,  0 }, {  1,  0, -1 }, {  0, -1, -1 } },
                        new int[,] { {  1,  0, -1 }, {  1,  0, -1 }, {  1,  0, -1 } },
                        new int[,] { {  0, -1, -1 }, {  1,  0, -1 }, {  1,  1,  0 } },
                        new int[,] { { -1, -1, -1 }, {  0,  0,  0 }, {  1,  1,  1 } },
                        new int[,] { { -1, -1,  0 }, { -1,  0,  1 }, {  0,  1,  1 } }
                    };
                default: // Sobel 8-Yönlü
                    return new List<int[,]>
                    {
                        new int[,] { { -1,  0,  1 }, { -2,  0,  2 }, { -1,  0,  1 } },
                        new int[,] { {  0,  1,  2 }, { -1,  0,  1 }, { -2, -1,  0 } },
                        new int[,] { {  1,  2,  1 }, {  0,  0,  0 }, { -1, -2, -1 } },
                        new int[,] { {  2,  1,  0 }, {  1,  0, -1 }, {  0, -1, -2 } },
                        new int[,] { {  1,  0, -1 }, {  2,  0, -2 }, {  1,  0, -1 } },
                        new int[,] { {  0, -1, -2 }, {  1,  0, -1 }, {  2,  1,  0 } },
                        new int[,] { { -1, -2, -1 }, {  0,  0,  0 }, {  1,  2,  1 } },
                        new int[,] { { -2, -1,  0 }, { -1,  0,  1 }, {  0,  1,  2 } }
                    };
            }
        }

        private static int KonvolusyonDegeriHesapla(
            int sagKomsu, int solKomsu, int ustKomsu, int altKomsu,
            int solAlt, int solUst, int sagUst, int sagAlt,
            int[,] cekirdekMatris)
        {
            return Math.Abs(
                cekirdekMatris[0, 0] * solUst + cekirdekMatris[0, 1] * ustKomsu + cekirdekMatris[0, 2] * sagUst +
                cekirdekMatris[1, 0] * solKomsu + cekirdekMatris[1, 2] * sagKomsu +
                cekirdekMatris[2, 0] * solAlt + cekirdekMatris[2, 1] * altKomsu + cekirdekMatris[2, 2] * sagAlt);
        }

        private static int EnYuksekYonTepkisiBul(
            int sagKomsu, int solKomsu, int ustKomsu, int altKomsu,
            int solAlt, int solUst, int sagUst, int sagAlt,
            List<int[,]> sablonMatrisListesi)
        {
            int enBuyukDeger = int.MinValue;
            for (int i = 0; i < sablonMatrisListesi.Count; i++)
            {
                int yeniDeger = KonvolusyonDegeriHesapla(
                    sagKomsu, solKomsu, ustKomsu, altKomsu,
                    solAlt, solUst, sagUst, sagAlt,
                    sablonMatrisListesi[i]);

                if (yeniDeger > enBuyukDeger)
                    enBuyukDeger = yeniDeger;
            }
            return enBuyukDeger;
        }

        private async Task SinirBulUygulaAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin veya 'Örnek Görsel' butonuna basın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblListeDurum.Text = "...";
            lblDiziDurum.Text = "...";

            int secim = cmbMatrisTuru.SelectedIndex;
            int esikDegeri = trkEsik.Value;
            Bitmap kopya = (Bitmap)_orijinalBitmap.Clone();

            var sonuc = await Task.Run(() =>
            {
                int genislik = kopya.Width, yukseklik = kopya.Height;
                BitmapData veri = kopya.LockBits(new Rectangle(0, 0, genislik, yukseklik), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                int adim = veri.Stride;
                byte[] kaynak = new byte[adim * yukseklik];
                Marshal.Copy(veri.Scan0, kaynak, 0, kaynak.Length);
                kopya.UnlockBits(veri);

                byte[,] kirmiziKanal = new byte[genislik, yukseklik];
                byte[,] griOrtalama = new byte[genislik, yukseklik];

                for (int y = 0; y < yukseklik; y++)
                {
                    int satir = y * adim;
                    for (int x = 0; x < genislik; x++)
                    {
                        int i = satir + x * 3;
                        kirmiziKanal[x, y] = kaynak[i + 2];
                        griOrtalama[x, y] = (byte)((kaynak[i] + kaynak[i + 1] + kaynak[i + 2]) / 3);
                    }
                }

                List<int[,]> sablonListesi = SablonMatrisListesiGetir(secim);

                int[,] duzMatris = new int[8, 9];
                for (int m = 0; m < 8; m++)
                {
                    int idx = 0;
                    for (int r = 0; r < 3; r++)
                        for (int c = 0; c < 3; c++)
                            duzMatris[m, idx++] = sablonListesi[m][r, c];
                }

                byte[] hedefListe = new byte[adim * yukseklik];
                byte[] hedefDizi = new byte[adim * yukseklik];
                int sayacListe = 0, sayacDizi = 0;

                for (int x = 1; x < genislik - 1; x++)
                {
                    for (int y = 1; y < yukseklik - 1; y++)
                    {
                        int idx = y * adim + x * 3;

                        int gucListe = EnYuksekYonTepkisiBul(
                            kirmiziKanal[x + 1, y], kirmiziKanal[x - 1, y],
                            kirmiziKanal[x, y - 1], kirmiziKanal[x, y + 1],
                            kirmiziKanal[x - 1, y + 1], kirmiziKanal[x - 1, y - 1],
                            kirmiziKanal[x + 1, y - 1], kirmiziKanal[x + 1, y + 1],
                            sablonListesi);

                        if (gucListe > esikDegeri)
                        {
                            sayacListe++;
                            hedefListe[idx] = 0;
                            hedefListe[idx + 1] = 255;
                            hedefListe[idx + 2] = 255;
                        }

                        int p1 = griOrtalama[x - 1, y - 1], p2 = griOrtalama[x, y - 1], p3 = griOrtalama[x + 1, y - 1];
                        int p4 = griOrtalama[x - 1, y], p5 = griOrtalama[x, y], p6 = griOrtalama[x + 1, y];
                        int p7 = griOrtalama[x - 1, y + 1], p8 = griOrtalama[x, y + 1], p9 = griOrtalama[x + 1, y + 1];

                        int gm = 0;
                        for (int i = 0; i < 8; i++)
                        {
                            int g = Math.Abs(
                                p1 * duzMatris[i, 0] + p2 * duzMatris[i, 1] + p3 * duzMatris[i, 2] +
                                p4 * duzMatris[i, 3] + p5 * duzMatris[i, 4] + p6 * duzMatris[i, 5] +
                                p7 * duzMatris[i, 6] + p8 * duzMatris[i, 7] + p9 * duzMatris[i, 8]);
                            if (g > gm) gm = g;
                        }

                        if (gm > esikDegeri)
                        {
                            sayacDizi++;
                            hedefDizi[idx] = 0;
                            hedefDizi[idx + 1] = 255;
                            hedefDizi[idx + 2] = 255;
                        }
                    }
                }

                Bitmap TamponToBmp(byte[] buf)
                {
                    Bitmap b = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
                    BitmapData bd = b.LockBits(new Rectangle(0, 0, genislik, yukseklik), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                    Marshal.Copy(buf, 0, bd.Scan0, buf.Length);
                    b.UnlockBits(bd);
                    return b;
                }

                return (TamponToBmp(hedefListe), TamponToBmp(hedefDizi), sayacListe, sayacDizi);
            });

            kopya.Dispose();
            GorseliAta(pbListeYontemi, sonuc.Item1);
            GorseliAta(pbDiziYontemi, sonuc.Item2);
            lblListeDurum.Text = $"{sonuc.Item3:N0} px";
            lblDiziDurum.Text = $"{sonuc.Item4:N0} px";

            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }

        private static void GorseliAta(PictureBox pb, Bitmap yeni, bool disposeOld = true)
        {
            Image eski = pb.Image;
            pb.Image = yeni;
            if (disposeOld && !ReferenceEquals(eski, yeni))
                eski?.Dispose();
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

            pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Black };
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

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif" })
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
                    GorseliAta(pbOrijinal, yeni, disposeOld: false);
                    _orijinalBitmap?.Dispose();
                    _orijinalBitmap = yeni;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    _ = SinirBulUygulaAsync();
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            GorseliAta(pbOrijinal, null);
            GorseliAta(pbListeYontemi, null);
            GorseliAta(pbDiziYontemi, null);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblListeDurum.Text = "Hazır";
            lblDiziDurum.Text = "Hazır";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbOrijinal?.Image?.Dispose();
                pbListeYontemi?.Image?.Dispose();
                pbDiziYontemi?.Image?.Dispose();
                _orijinalBitmap?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}