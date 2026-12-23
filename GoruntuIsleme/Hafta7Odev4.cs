using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta7Odev4 : Form
    {
        private PictureBox pbOrijinal, pbCompass, pbKirsch, pbRobinson;
        private Label lblBoyut, lblCompassDurum, lblKirschDurum, lblRobinsonDurum, lblEsikDeger;
        private ModernSurgu trkEsik;
        private ComboBox cmbRenkModu, cmbArkaPlanModu;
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

        private readonly Color[] YonRenkleri = new Color[]
        {
            Color.FromArgb(255, 59, 48),   // 0°   - Kırmızı
            Color.FromArgb(255, 149, 0),   // 45°  - Turuncu
            Color.FromArgb(255, 214, 10),  // 90°  - Parlak Sarı
            Color.FromArgb(52, 199, 89),   // 135° - Yeşil
            Color.FromArgb(0, 199, 190),   // 180° - Turkuaz
            Color.FromArgb(0, 122, 255),   // 225° - Mavi
            Color.FromArgb(175, 82, 222),  // 270° - Mor
            Color.FromArgb(255, 45, 85)    // 315° - Pembe
        };

        public Hafta7Odev4()
        {
            Text = "Hafta 7 - Ödev 4 | Compass Algoritması (3 Matris Türü ile Renkli Kenarlar)";
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            VarsayilanKafesiYukle();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 7 - Ödev 4 | Compass Algoritması (3 Matris Türü ile Renkli Kenarlar)",
                "< Ödev 3", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev3()),
                "Ödev 5 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta7Odev5()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 330);

            int icGen = 296;

            Label lblPanelBaslik = new Label
            {
                Text = "COMPASS KONTROLLERİ",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 144, 36);
            btnFotoSec.Location = new Point(16, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnOrnekCiz = StilButon("Örnek Çiz", Color.FromArgb(51, 65, 85), Color.White, 144, 36);
            btnOrnekCiz.Location = new Point(168, 42);
            btnOrnekCiz.Click += async (s, e) =>
            {
                if (_islemSuruyor) return;
                VarsayilanKafesiYukle();
                await CompassMatrisleriUygulaAsync();
            };
            pnlSag.Controls.Add(btnOrnekCiz);

            btnUygula = StilButon("Uygula", RenkMavi, Color.White, 190, 36);
            btnUygula.Location = new Point(16, 86);
            btnUygula.Click += async (s, e) => await CompassMatrisleriUygulaAsync();
            pnlSag.Controls.Add(btnUygula);

            Button btnTemizle = StilButon("Temizle", Color.White, RenkMavi, 98, 36);
            btnTemizle.Location = new Point(214, 86);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            lblEsikDeger = new Label
            {
                Text = "Kenar Eşik Değeri: 60",
                ForeColor = RenkMetinKoyu,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(16, 134),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblEsikDeger);

            trkEsik = new ModernSurgu
            {
                Location = new Point(16, 156),
                Width = icGen,
                Minimum = 20,
                Maximum = 200,
                Value = 60,
                TickFrequency = 20
            };
            trkEsik.Scroll += (s, e) => lblEsikDeger.Text = $"Kenar Eşik Değeri: {trkEsik.Value}";
            pnlSag.Controls.Add(trkEsik);

            Label lblMod = new Label
            {
                Text = "Çizgi Renklendirme Modu:",
                ForeColor = RenkMetinGri,
                Location = new Point(16, 198),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblMod);

            cmbRenkModu = new ComboBox
            {
                Location = new Point(16, 219),
                Width = icGen,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRenkModu.Items.AddRange(new object[]
            {
                "8-Yön Açısına Göre Çok Renkli",
                "Yüksek Kontrastlı Altın Sarısı",
                "Yüksek Kontrastlı Neon Turkuaz"
            });
            cmbRenkModu.SelectedIndex = 0;
            cmbRenkModu.SelectedIndexChanged += async (s, e) =>
            {
                if (_orijinalBitmap != null) await CompassMatrisleriUygulaAsync();
            };
            pnlSag.Controls.Add(cmbRenkModu);

            Label lblArka = new Label
            {
                Text = "Çıktı Zemin Modu:",
                ForeColor = RenkMetinGri,
                Location = new Point(16, 250),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblArka);

            cmbArkaPlanModu = new ComboBox
            {
                Location = new Point(16, 271),
                Width = icGen,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbArkaPlanModu.Items.AddRange(new object[]
            {
                "Siyah Zemin Üzerinde Renkli Kenar",
                "Orijinal Görüntü Üzerinde Bindirme"
            });
            cmbArkaPlanModu.SelectedIndex = 0;
            cmbArkaPlanModu.SelectedIndexChanged += async (s, e) =>
            {
                if (_orijinalBitmap != null) await CompassMatrisleriUygulaAsync();
            };
            pnlSag.Controls.Add(cmbArkaPlanModu);

            ModernKartPanel pnlBilgi = FormGezintiYardimcisi.ModernOzetPaneliOlustur(new Point(16, 312), new Size(icGen, 345));
            pnlSag.Controls.Add(pnlBilgi);

            Label lblBilgiBaslik = new Label
            {
                Text = "3 MATRİS KARŞILAŞTIRMASI",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                BackColor = FormGezintiYardimcisi.AcikMaviZemin,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlBilgi.Controls.Add(lblBilgiBaslik);

            Label lblAciklama = new Label
            {
                Text = "• 1. Klasik Compass Matrisi:\n" +
                       "  Sıfır toplamlı Prewitt Compass (5 adet +1, 3 adet -1, merkez -2) ile 8 yönde dengeli kenar tepkisi üretir; işaretli en büyük pozitif tepki seçilir, düz beyaz alanlarda yanlış kenar çıkmaz.\n\n" +
                       "• 2. Kirsch Matrisi (-3, 0, +5):\n" +
                       "  Kenar yönündeki 3 piksele +5 ağırlık verdiği için en parlak ve en keskin çizgileri çıkarır.\n\n" +
                       "• 3. Robinson Matrisi (-1, 0, +1):\n" +
                       "  0 merkezli simetrik yapısı sayesinde gürültüye karşı daha yumuşak ve temiz hatlar verir.\n\n" +
                       "• Renkler (0°–315°):\n" +
                       "  Kırmızı(0°), Turuncu(45°), Sarı(90°), Yeşil(135°), Turkuaz(180°), Mavi(225°), Mor(270°), Pembe(315°).",
                Font = new Font("Segoe UI", 8.6f),
                ForeColor = RenkMetinKoyu,
                BackColor = FormGezintiYardimcisi.AcikMaviZemin,
                Location = new Point(12, 38),
                Size = new Size(icGen - 24, 295)
            };
            pnlBilgi.Controls.Add(lblAciklama);

            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = FormGezintiYardimcisi.TemaZemin,
                Padding = new Padding(12, 8, 12, 12)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tblKartlar);

            tblKartlar.Controls.Add(KartOlustur("Orijinal Görüntü", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("1. Klasik Compass (8 Matris)", "Hazır", out pbCompass, out lblCompassDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Kirsch Matrisi (8 Matris)", "Hazır", out pbKirsch, out lblKirschDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("3. Robinson Matrisi (8 Matris)", "Hazır", out pbRobinson, out lblRobinsonDurum), 1, 1);
        }

        private void VarsayilanKafesiYukle()
        {
            Bitmap yeni = OrnekKafesOlustur(640, 420);
            GorseliAta(pbOrijinal, yeni, disposeOld: false);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = yeni;
            GorseliAta(pbCompass, null);
            GorseliAta(pbKirsch, null);
            GorseliAta(pbRobinson, null);
            lblBoyut.Text = "640×420";
            lblCompassDurum.Text = "Hazır";
            lblKirschDurum.Text = "Hazır";
            lblRobinsonDurum.Text = "Hazır";
        }

        private static Bitmap OrnekKafesOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(20, 24, 32));

                using (Pen kiris = new Pen(Color.White, 6f))
                using (Pen capraz = new Pen(Color.FromArgb(215, 224, 232), 4f))
                using (Pen kemer = new Pen(Color.FromArgb(148, 163, 184), 5f))
                {
                    g.DrawLine(kiris, 55, 330, 585, 330);
                    g.DrawLine(kiris, 55, 195, 585, 195);
                    g.DrawArc(kemer, 55, 70, 530, 250, 180, 180);

                    int[] direkler = { 55, 161, 267, 373, 479, 585 };
                    foreach (int x in direkler)
                        g.DrawLine(kiris, x, 110, x, 330);

                    for (int i = 0; i < direkler.Length - 1; i++)
                    {
                        int x1 = direkler[i], x2 = direkler[i + 1];
                        g.DrawLine(capraz, x1, 195, x2, 330);
                        g.DrawLine(capraz, x2, 195, x1, 330);
                    }
                }
            }
            return bmp;
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            ModernKartPanel kart = FormGezintiYardimcisi.ModernResimKartiOlustur(baslik, rozetMetin, RenkAcikMavi, RenkMavi, out pb, out _, out lblRozet);
            pb.BackColor = Color.FromArgb(15, 23, 42);
            return kart;
        }

        private Button StilButon(string metin, Color arkaPlan, Color yaziRengi, int genislik, int yukseklik)
        {
            return FormGezintiYardimcisi.YuvarlakButonOlustur(metin, arkaPlan, yaziRengi, genislik, yukseklik);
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
                    GorseliAta(pbOrijinal, yeni, disposeOld: false);
                    _orijinalBitmap?.Dispose();
                    _orijinalBitmap = yeni;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    _ = CompassMatrisleriUygulaAsync();
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            if (_islemSuruyor) return;
            GorseliAta(pbOrijinal, null);
            GorseliAta(pbCompass, null);
            GorseliAta(pbKirsch, null);
            GorseliAta(pbRobinson, null);
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = null;
            lblBoyut.Text = "0×0";
            lblCompassDurum.Text = "Hazır";
            lblKirschDurum.Text = "Hazır";
            lblRobinsonDurum.Text = "Hazır";
        }

        private async Task CompassMatrisleriUygulaAsync()
        {
            if (_islemSuruyor) return;
            if (_orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir fotoğraf seçin veya 'Örnek Çiz' butonuna basın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _islemSuruyor = true;
            btnUygula.Enabled = false;
            lblCompassDurum.Text = "...";
            lblKirschDurum.Text = "...";
            lblRobinsonDurum.Text = "...";

            int esik = trkEsik.Value;
            int renkModu = cmbRenkModu.SelectedIndex;
            bool bindirmeModu = cmbArkaPlanModu.SelectedIndex == 1;
            Bitmap kopya = (Bitmap)_orijinalBitmap.Clone();

            var res = await Task.Run(() =>
            {
                int w = kopya.Width, h = kopya.Height;
                BitmapData data = kopya.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                int stride = data.Stride;
                byte[] src = new byte[stride * h];
                Marshal.Copy(data.Scan0, src, 0, src.Length);
                kopya.UnlockBits(data);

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

                int[,] matrisCompass = {
                    { -1,  1,  1, -1, -2,  1, -1,  1,  1 }, // 0°
                    {  1,  1,  1, -1, -2,  1, -1, -1,  1 }, // 45°
                    {  1,  1,  1,  1, -2,  1, -1, -1, -1 }, // 90°
                    {  1,  1,  1,  1, -2, -1,  1, -1, -1 }, // 135°
                    {  1,  1, -1,  1, -2, -1,  1,  1, -1 }, // 180°
                    {  1, -1, -1,  1, -2, -1,  1,  1,  1 }, // 225°
                    { -1, -1, -1,  1, -2,  1,  1,  1,  1 }, // 270°
                    { -1, -1,  1, -1, -2,  1,  1,  1,  1 }  // 315°
                };

                int[,] matrisKirsch = {
                    { -3, -3,  5, -3,  0,  5, -3, -3,  5 },
                    { -3,  5,  5, -3,  0,  5, -3, -3, -3 },
                    {  5,  5,  5, -3,  0, -3, -3, -3, -3 },
                    {  5,  5, -3,  5,  0, -3, -3, -3, -3 },
                    {  5, -3, -3,  5,  0, -3,  5, -3, -3 },
                    { -3, -3, -3,  5,  0, -3,  5,  5, -3 },
                    { -3, -3, -3, -3,  0, -3,  5,  5,  5 },
                    { -3, -3, -3, -3,  0,  5, -3,  5,  5 }
                };

                int[,] matrisRobinson = {
                    { -1,  0,  1, -1,  0,  1, -1,  0,  1 },
                    {  0,  1,  1, -1,  0,  1, -1, -1,  0 },
                    {  1,  1,  1,  0,  0,  0, -1, -1, -1 },
                    {  1,  1,  0,  1,  0, -1,  0, -1, -1 },
                    {  1,  0, -1,  1,  0, -1,  1,  0, -1 },
                    {  0, -1, -1,  1,  0, -1,  1,  1,  0 },
                    { -1, -1, -1,  0,  0,  0,  1,  1,  1 },
                    { -1, -1,  0, -1,  0,  1,  0,  1,  1 }
                };

                Bitmap bmpCompass = MatrisSetiUygula(src, gri, w, h, stride, matrisCompass, esik * 2, 220, renkModu, bindirmeModu, out int c1);
                Bitmap bmpKirsch = MatrisSetiUygula(src, gri, w, h, stride, matrisKirsch, esik * 5, 650, renkModu, bindirmeModu, out int c2);
                Bitmap bmpRobinson = MatrisSetiUygula(src, gri, w, h, stride, matrisRobinson, (int)(esik * 1.5), 180, renkModu, bindirmeModu, out int c3);

                return (bmpCompass, bmpKirsch, bmpRobinson, c1, c2, c3);
            });

            kopya.Dispose();
            GorseliAta(pbCompass, res.bmpCompass);
            GorseliAta(pbKirsch, res.bmpKirsch);
            GorseliAta(pbRobinson, res.bmpRobinson);

            lblCompassDurum.Text = $"{res.c1:N0} px";
            lblKirschDurum.Text = $"{res.c2:N0} px";
            lblRobinsonDurum.Text = $"{res.c3:N0} px";

            btnUygula.Enabled = true;
            _islemSuruyor = false;
        }

        private Bitmap MatrisSetiUygula(byte[] src, byte[,] gri, int w, int h, int stride, int[,] matris, int minEsik, int normOlcek, int renkModu, bool bindirmeModu, out int sayac)
        {
            byte[] dst = new byte[stride * h];
            if (bindirmeModu)
            {
                for (int i = 0; i < src.Length; i++)
                    dst[i] = (byte)(src[i] * 0.35);
            }

            sayac = 0;

            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    int p1 = gri[x - 1, y - 1], p2 = gri[x, y - 1], p3 = gri[x + 1, y - 1];
                    int p4 = gri[x - 1, y], p5 = gri[x, y], p6 = gri[x + 1, y];
                    int p7 = gri[x - 1, y + 1], p8 = gri[x, y + 1], p9 = gri[x + 1, y + 1];

                    int gm = 0;
                    int enIyiYon = 0;

                    for (int i = 0; i < 8; i++)
                    {
                        int g =
                            p1 * matris[i, 0] + p2 * matris[i, 1] + p3 * matris[i, 2] +
                            p4 * matris[i, 3] + p5 * matris[i, 4] + p6 * matris[i, 5] +
                            p7 * matris[i, 6] + p8 * matris[i, 7] + p9 * matris[i, 8];

                        if (g > gm)
                        {
                            gm = g;
                            enIyiYon = i;
                        }
                    }

                    if (gm >= minEsik)
                    {
                        sayac++;
                        double parlaklik = Math.Min(1.0, Math.Max(0.45, (double)gm / normOlcek));

                        Color temelRenk;
                        if (renkModu == 0) temelRenk = YonRenkleri[enIyiYon];
                        else if (renkModu == 1) temelRenk = Color.FromArgb(255, 230, 0);
                        else temelRenk = Color.FromArgb(0, 240, 255);

                        int idx = y * stride + x * 3;
                        byte b = (byte)Math.Min(255, temelRenk.B * parlaklik);
                        byte gVal = (byte)Math.Min(255, temelRenk.G * parlaklik);
                        byte r = (byte)Math.Min(255, temelRenk.R * parlaklik);

                        if (bindirmeModu)
                        {
                            dst[idx] = (byte)Math.Min(255, dst[idx] + (int)(b * 0.75));
                            dst[idx + 1] = (byte)Math.Min(255, dst[idx + 1] + (int)(gVal * 0.75));
                            dst[idx + 2] = (byte)Math.Min(255, dst[idx + 2] + (int)(r * 0.75));
                        }
                        else
                        {
                            dst[idx] = b;
                            dst[idx + 1] = gVal;
                            dst[idx + 2] = r;
                        }
                    }
                }
            }

            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            Marshal.Copy(dst, 0, data.Scan0, dst.Length);
            bmp.UnlockBits(data);
            return bmp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pbOrijinal?.Image?.Dispose();
                pbCompass?.Image?.Dispose();
                pbKirsch?.Image?.Dispose();
                pbRobinson?.Image?.Dispose();
                _orijinalBitmap?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}