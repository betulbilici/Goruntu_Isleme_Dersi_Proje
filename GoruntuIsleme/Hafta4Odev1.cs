using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta4Odev1 : Form
    {
        private Bitmap orijinalResim;
        private Bitmap cizimliResim;
        private readonly List<PointF> secilenNoktalar = new List<PointF>();

        private PictureBox pbKaynak, pbHam, pbSonuc;
        private ModernHapRozet rozetNokta, rozetHam, rozetYontem;
        private RadioButton rb3x3Ortalama, rbBilineer;
        private Label lblArastirma, lblAltBilgi;

        public Hafta4Odev1()
        {
            Text = "Hafta 4 - Ödev 1 | 8 Nokta Perspektif Düzeltme (Gauss-Jordan)";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekSahneYukle(otomatik8Nokta: true);
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 4 - Ödev 1 | 8 Nokta ile Perspektif Düzeltme ve Gauss-Jordan Matris Çözümü",
                "< Hafta 3", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev13()),
                "Hafta 5 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev1()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 305);

            Label lblSecenekBaslik = new Label
            {
                Text = "GÖRÜNTÜ VE 8 NOKTA SEÇİMİ",
                Location = new Point(18, 14),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            ModernHapButon btnFotoSec = FormGezintiYardimcisi.ModernButonOlustur("Fotoğraf Seç", true, 260, 36);
            btnFotoSec.Location = new Point(18, 38);
            btnFotoSec.Click += (s, e) => FotoSec();

            ModernHapButon btnHizliTest = FormGezintiYardimcisi.ModernButonOlustur("Örnek Tabela (8 Nokta)", false, 168, 36);
            btnHizliTest.Location = new Point(18, 82);
            btnHizliTest.Click += (s, e) => OrnekSahneYukle(otomatik8Nokta: true);

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("Sıfırla", false, 86, 36);
            btnSifirla.Location = new Point(192, 82);
            btnSifirla.Click += (s, e) => NoktalariSifirla();

            ModernHapButon btnUygula = FormGezintiYardimcisi.ModernButonOlustur("Perspektif Düzelt", true, 260, 36);
            btnUygula.NormalArkaPlan = FormGezintiYardimcisi.BirincilMavi;
            btnUygula.HoverArkaPlan = Color.FromArgb(2, 132, 199);
            btnUygula.Location = new Point(18, 126);
            btnUygula.Click += (s, e) =>
            {
                if (secilenNoktalar.Count < 8)
                {
                    MessageBox.Show(
                        "Lütfen kaynak görüntü üzerinde önce 4 kaynak köşeyi (1, 2, 3, 4), ardından 4 hedef köşeyi (a, b, c, d) tıklayarak toplam 8 nokta seçin.",
                        "8 Nokta Gerekli",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
                PerspektifDuzelt();
            };

            Label lblAliasBaslik = new Label
            {
                Text = "SİYAH BOŞLUK (ALIAS) GİDERME",
                Location = new Point(18, 176),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };

            rb3x3Ortalama = new RadioButton
            {
                Text = "3×3 Komşuluk (9 Piksel) Ortalaması",
                Checked = true,
                Location = new Point(18, 200),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            rb3x3Ortalama.CheckedChanged += YontemDegisti;

            rbBilineer = new RadioButton
            {
                Text = "Ters Dönüşüm + Bilineer İnterpolasyon",
                Location = new Point(18, 226),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            rbBilineer.CheckedChanged += YontemDegisti;

            ModernKartPanel kartArastirma = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(18, 262), new Size(260, 395), out lblArastirma);
            lblArastirma.Font = new Font("Segoe UI", 8.7f);
            lblArastirma.Text =
                "KULLANIM SIRASI (8 NOKTA)\n" +
                "• 1..4 (Kırmızı): Eğik tabelanın 4 köşesi\n" +
                "  (Sol-Üst → Sağ-Üst → Sağ-Alt → Sol-Alt)\n" +
                "• a..d (Mavi): Hedef düz dikdörtgenin\n" +
                "  4 köşesi (aynı yön sırasıyla)\n\n" +
                "ARAŞTIRMA: GAUSS-JORDAN & MATRİS\n" +
                "• 4 nokta çifti (x,y)→(u,v), 8 bilinmeyenli\n" +
                "  homografi sistemini (A·h = B) üretir.\n" +
                "• Gauss-Jordan eliminasyonu pivot seçimi\n" +
                "  ile [A|B] matrisini [I|h] birim matrisine\n" +
                "  indirger (O(n³), geri yerine koymasız).\n" +
                "• Alternatifler: LU Ayrıştırma çoklu sağ\n" +
                "  taraf çözümlerinde hızlıdır; SVD (DLT)\n" +
                "  4'ten fazla gürültülü noktada en küçük\n" +
                "  kareler anlamında en kararlı çözümdür.";

            pnlSag.Controls.AddRange(new Control[]
            {
                lblSecenekBaslik, btnFotoSec, btnHizliTest, btnSifirla, btnUygula,
                lblAliasBaslik, rb3x3Ortalama, rbBilineer, kartArastirma
            });

            rozetNokta = new ModernHapRozet();
            rozetNokta.MetinGuncelle("0 / 8 Nokta");

            rozetHam = new ModernHapRozet();
            rozetHam.MetinGuncelle("İleri Eşleme");

            rozetYontem = new ModernHapRozet();
            rozetYontem.MetinGuncelle("3×3 Ortalama");

            TableLayoutPanel tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 3,
                RowCount = 2,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 87f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 13f));

            pbKaynak = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 0, 0, "1. Kaynak ve 8 Nokta Seçimi", null, null, rozetNokta);
            pbKaynak.Cursor = Cursors.Cross;
            pbKaynak.MouseClick += PbKaynak_MouseClick;

            pbHam = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 1, 0, "2. Ham Dönüşüm (Alias Boşluklu)", null, null, rozetHam);

            pbSonuc = FormGezintiYardimcisi.KartliPictureBoxOlustur(
                tbl, 2, 0, "3. Düzeltilmiş Perspektif Sonucu", null, null, rozetYontem);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Sol görüntü üzerinde eğik tabelanın 4 köşesini (1..4) ve hedef düz dikdörtgenin 4 köşesini (a..d) seçin.",
                out lblAltBilgi);
            tbl.Controls.Add(altSerit, 0, 1);
            tbl.SetColumnSpan(altSerit, 3);

            Controls.Add(tbl);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tbl);
        }

        private void YontemDegisti(object sender, EventArgs e)
        {
            if ( sender is RadioButton rb && !rb.Checked) return;
            rozetYontem.MetinGuncelle(rb3x3Ortalama.Checked ? "3×3 Ortalama" : "Ters Bilineer");
            if (secilenNoktalar.Count == 8 && orijinalResim != null)
                PerspektifDuzelt();
        }

        private void FotoSec()
        {
            string yol = FormGezintiYardimcisi.ResimDosyasiSec("Perspektif Düzeltilecek Fotoğrafı Seçin");
            if (yol == null) return;

            using Bitmap ham = new Bitmap(yol);
            orijinalResim?.Dispose();
            orijinalResim = BitmapYardimcisi.BoyutSinirla(ham, 480);
            NoktalariSifirla();
        }

        private void OrnekSahneYukle(bool otomatik8Nokta)
        {
            orijinalResim?.Dispose();
            orijinalResim = PerspektifTabelaSahnesiUret();
            secilenNoktalar.Clear();

            if (otomatik8Nokta)
            {
                // Kaynak eğik tabela köşeleri (1..4)
                secilenNoktalar.Add(new PointF(68, 125));
                secilenNoktalar.Add(new PointF(356, 72));
                secilenNoktalar.Add(new PointF(372, 272));
                secilenNoktalar.Add(new PointF(56, 236));

                // Hedef düz dikdörtgen köşeleri (a..d)
                secilenNoktalar.Add(new PointF(55, 110));
                secilenNoktalar.Add(new PointF(365, 110));
                secilenNoktalar.Add(new PointF(365, 265));
                secilenNoktalar.Add(new PointF(55, 265));

                CizimliResmiYenile();
                rozetNokta.MetinGuncelle("8 / 8 Nokta");
                PerspektifDuzelt();
            }
            else
            {
                NoktalariSifirla();
            }
        }

        private void NoktalariSifirla()
        {
            if (orijinalResim == null) return;
            secilenNoktalar.Clear();
            CizimliResmiYenile();
            pbHam.Image?.Dispose();
            pbHam.Image = null;
            pbSonuc.Image?.Dispose();
            pbSonuc.Image = null;
            rozetNokta.MetinGuncelle("0 / 8 Nokta");
            lblAltBilgi.Text = "1. Adım: Eğik tabelanın 4 köşesine (1, 2, 3, 4) sırayla tıklayın (Sol-Üst → Sağ-Üst → Sağ-Alt → Sol-Alt).";
        }

        private void CizimliResmiYenile()
        {
            cizimliResim?.Dispose();
            cizimliResim = new Bitmap(orijinalResim);

            using (Graphics g = Graphics.FromImage(cizimliResim))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int yaricap = Math.Max(5, orijinalResim.Width / 85);
                using Font f = new Font("Segoe UI", Math.Max(9.5f, orijinalResim.Width / 36f), FontStyle.Bold);
                using Pen kaynakCizgi = new Pen(Color.FromArgb(220, 38, 38), 2f);
                using Pen hedefCizgi = new Pen(Color.FromArgb(2, 132, 199), 2f) { DashStyle = DashStyle.Dash };
                using Pen beyazHalka = new Pen(Color.White, 2f);

                if (secilenNoktalar.Count >= 2)
                {
                    int kSay = Math.Min(4, secilenNoktalar.Count);
                    for (int i = 0; i < kSay - 1; i++)
                        g.DrawLine(kaynakCizgi, secilenNoktalar[i], secilenNoktalar[i + 1]);
                    if (kSay == 4)
                        g.DrawLine(kaynakCizgi, secilenNoktalar[3], secilenNoktalar[0]);
                }

                if (secilenNoktalar.Count >= 6)
                {
                    int hSay = secilenNoktalar.Count - 4;
                    for (int i = 0; i < hSay - 1; i++)
                        g.DrawLine(hedefCizgi, secilenNoktalar[4 + i], secilenNoktalar[5 + i]);
                    if (hSay == 4)
                        g.DrawLine(hedefCizgi, secilenNoktalar[7], secilenNoktalar[4]);
                }

                for (int i = 0; i < secilenNoktalar.Count; i++)
                {
                    PointF pt = secilenNoktalar[i];
                    bool kaynakMi = i < 4;
                    Brush firca = kaynakMi ? Brushes.Crimson : Brushes.DodgerBlue;
                    string etiket = kaynakMi ? (i + 1).ToString() : ((char)('a' + i - 4)).ToString();

                    g.FillEllipse(firca, pt.X - yaricap, pt.Y - yaricap, yaricap * 2, yaricap * 2);
                    g.DrawEllipse(beyazHalka, pt.X - yaricap, pt.Y - yaricap, yaricap * 2, yaricap * 2);
                    g.DrawString(etiket, f, firca, pt.X + yaricap + 2, pt.Y - yaricap - 2);
                }
            }

            pbKaynak.Image = cizimliResim;
        }

        private PointF EkranKoordinatiniPikseleCevir(PictureBox pb, Point mouseKonum)
        {
            if (pb.Image == null) return new PointF(-1, -1);

            float resimW = pb.Image.Width;
            float resimH = pb.Image.Height;
            float kutuW = pb.ClientSize.Width;
            float kutuH = pb.ClientSize.Height;

            float oran = Math.Min(kutuW / resimW, kutuH / resimH);
            float cizilenW = resimW * oran;
            float cizilenH = resimH * oran;
            float boslukX = (kutuW - cizilenW) / 2f;
            float boslukY = (kutuH - cizilenH) / 2f;

            float pikselX = (mouseKonum.X - boslukX) / oran;
            float pikselY = (mouseKonum.Y - boslukY) / oran;

            if (pikselX < 0 || pikselX >= resimW || pikselY < 0 || pikselY >= resimH)
                return new PointF(-1, -1);

            return new PointF(pikselX, pikselY);
        }

        private void PbKaynak_MouseClick(object sender, MouseEventArgs e)
        {
            if (orijinalResim == null) return;
            if (secilenNoktalar.Count >= 8)
            {
                NoktalariSifirla();
            }

            PointF gercekNokta = EkranKoordinatiniPikseleCevir(pbKaynak, e.Location);
            if (gercekNokta.X < 0 || gercekNokta.Y < 0) return;

            secilenNoktalar.Add(gercekNokta);
            rozetNokta.MetinGuncelle($"{secilenNoktalar.Count} / 8 Nokta");
            CizimliResmiYenile();

            if (secilenNoktalar.Count < 4)
                lblAltBilgi.Text = $"Kaynak köşe {secilenNoktalar.Count}/4 seçildi. Sıradaki tabela köşesine tıklayın.";
            else if (secilenNoktalar.Count == 4)
                lblAltBilgi.Text = "2. Adım: Hedef düz dikdörtgenin 4 köşesine (a, b, c, d) aynı yön sırasıyla tıklayın.";
            else if (secilenNoktalar.Count < 8)
                lblAltBilgi.Text = $"Hedef köşe {secilenNoktalar.Count - 4}/4 seçildi. Kalan hedef köşelere tıklayın.";
            else
                PerspektifDuzelt();
        }

        private void PerspektifDuzelt()
        {
            double[,] A = new double[8, 8];
            double[] B = new double[8];

            for (int i = 0; i < 4; i++)
            {
                double x = secilenNoktalar[i].X;
                double y = secilenNoktalar[i].Y;
                double u = secilenNoktalar[i + 4].X;
                double v = secilenNoktalar[i + 4].Y;

                int r1 = 2 * i;
                int r2 = 2 * i + 1;

                A[r1, 0] = x; A[r1, 1] = y; A[r1, 2] = 1;
                A[r1, 3] = 0; A[r1, 4] = 0; A[r1, 5] = 0;
                A[r1, 6] = -x * u; A[r1, 7] = -y * u;
                B[r1] = u;

                A[r2, 0] = 0; A[r2, 1] = 0; A[r2, 2] = 0;
                A[r2, 3] = x; A[r2, 4] = y; A[r2, 5] = 1;
                A[r2, 6] = -x * v; A[r2, 7] = -y * v;
                B[r2] = v;
            }

            if (!GaussJordanCoz(A, B, out double[] h))
            {
                MessageBox.Show(
                    "Seçilen noktalar doğrusal (collinear) veya çakışık olduğu için tekil matris oluştu. Lütfen dörtgen oluşturacak şekilde 8 noktayı yeniden seçin.",
                    "Tekil Matris Uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int genislik = orijinalResim.Width;
            int yukseklik = orijinalResim.Height;
            Bitmap hamSonuc = new Bitmap(genislik, yukseklik);
            bool[,] dolduMu = new bool[genislik, yukseklik];

            // 1. İleri Yönlü Dönüşüm (Alias / Siyah Boşlukların Oluştuğu Ham Çıktı)
            for (int x = 0; x < genislik; x++)
            {
                for (int y = 0; y < yukseklik; y++)
                {
                    double payda = h[6] * x + h[7] * y + 1.0;
                    if (Math.Abs(payda) < 1e-6) continue;

                    int u = (int)Math.Round((h[0] * x + h[1] * y + h[2]) / payda);
                    int v = (int)Math.Round((h[3] * x + h[4] * y + h[5]) / payda);

                    if (u >= 0 && u < genislik && v >= 0 && v < yukseklik)
                    {
                        hamSonuc.SetPixel(u, v, orijinalResim.GetPixel(x, y));
                        dolduMu[u, v] = true;
                    }
                }
            }

            pbHam.Image?.Dispose();
            pbHam.Image = hamSonuc;

            Bitmap iyilestirilmisSonuc;
            int bosPikselSayisi = 0;

            if (rb3x3Ortalama.Checked)
            {
                iyilestirilmisSonuc = new Bitmap(hamSonuc);
                for (int x = 1; x < genislik - 1; x++)
                {
                    for (int y = 1; y < yukseklik - 1; y++)
                    {
                        if (!dolduMu[x, y])
                        {
                            bosPikselSayisi++;
                            int toplamR = 0, toplamG = 0, toplamB = 0, gecerliKomsu = 0;
                            for (int kx = -1; kx <= 1; kx++)
                            {
                                for (int ky = -1; ky <= 1; ky++)
                                {
                                    if (dolduMu[x + kx, y + ky])
                                    {
                                        Color c = hamSonuc.GetPixel(x + kx, y + ky);
                                        toplamR += c.R;
                                        toplamG += c.G;
                                        toplamB += c.B;
                                        gecerliKomsu++;
                                    }
                                }
                            }

                            if (gecerliKomsu > 0)
                            {
                                iyilestirilmisSonuc.SetPixel(x, y, Color.FromArgb(
                                    toplamR / gecerliKomsu,
                                    toplamG / gecerliKomsu,
                                    toplamB / gecerliKomsu));
                            }
                        }
                    }
                }
                rozetHam.MetinGuncelle($"{bosPikselSayisi:N0} Alias");
                lblAltBilgi.Text = $"Gauss-Jordan 8×8 çözüldü: İleri eşlemede oluşan {bosPikselSayisi:N0} siyah boşluk (alias) noktası 3×3 komşuluk ortalaması ile dolduruldu.";
            }
            else
            {
                double[,] H =
                {
                    { h[0], h[1], h[2] },
                    { h[3], h[4], h[5] },
                    { h[6], h[7], 1.0 }
                };

                if (!Matris3x3TersAl(H, out double[,] hTers))
                {
                    MessageBox.Show("3×3 homografi matrisi terslenemedi (det ≈ 0). Lütfen noktaları yeniden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                iyilestirilmisSonuc = new Bitmap(genislik, yukseklik);
                for (int u = 0; u < genislik; u++)
                {
                    for (int v = 0; v < yukseklik; v++)
                    {
                        if (!dolduMu[u, v] && u > 0 && u < genislik - 1 && v > 0 && v < yukseklik - 1)
                            bosPikselSayisi++;

                        double w = hTers[2, 0] * u + hTers[2, 1] * v + hTers[2, 2];
                        if (Math.Abs(w) < 1e-6) continue;

                        double x = (hTers[0, 0] * u + hTers[0, 1] * v + hTers[0, 2]) / w;
                        double y = (hTers[1, 0] * u + hTers[1, 1] * v + hTers[1, 2]) / w;

                        if (x >= 0 && x < genislik - 1 && y >= 0 && y < yukseklik - 1)
                        {
                            int x0 = (int)Math.Floor(x);
                            int y0 = (int)Math.Floor(y);
                            double dx = x - x0;
                            double dy = y - y0;

                            Color c00 = orijinalResim.GetPixel(x0, y0);
                            Color c10 = orijinalResim.GetPixel(x0 + 1, y0);
                            Color c01 = orijinalResim.GetPixel(x0, y0 + 1);
                            Color c11 = orijinalResim.GetPixel(x0 + 1, y0 + 1);

                            int r = (int)((1 - dx) * (1 - dy) * c00.R + dx * (1 - dy) * c10.R + (1 - dx) * dy * c01.R + dx * dy * c11.R);
                            int g = (int)((1 - dx) * (1 - dy) * c00.G + dx * (1 - dy) * c10.G + (1 - dx) * dy * c01.G + dx * dy * c11.G);
                            int b = (int)((1 - dx) * (1 - dy) * c00.B + dx * (1 - dy) * c10.B + (1 - dx) * dy * c01.B + dx * dy * c11.B);

                            iyilestirilmisSonuc.SetPixel(u, v, Color.FromArgb(
                                Math.Clamp(r, 0, 255),
                                Math.Clamp(g, 0, 255),
                                Math.Clamp(b, 0, 255)));
                        }
                    }
                }
                rozetHam.MetinGuncelle($"{bosPikselSayisi:N0} Alias");
                lblAltBilgi.Text = "Gauss-Jordan 8×8 çözüldü: Ters dönüşüm (H⁻¹ Backward Mapping) ve Bilineer interpolasyon ile siyah boşluksuz perspektif düzeltme üretildi.";
            }

            pbSonuc.Image?.Dispose();
            pbSonuc.Image = iyilestirilmisSonuc;
        }

        private static bool GaussJordanCoz(double[,] A, double[] B, out double[] sonuc)
        {
            int n = 8;
            double[,] M = new double[n, n + 1];
            sonuc = new double[n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) M[i, j] = A[i, j];
                M[i, n] = B[i];
            }

            for (int i = 0; i < n; i++)
            {
                int maxSatir = i;
                for (int k = i + 1; k < n; k++)
                {
                    if (Math.Abs(M[k, i]) > Math.Abs(M[maxSatir, i]))
                        maxSatir = k;
                }

                for (int k = i; k <= n; k++)
                {
                    double gecici = M[maxSatir, k];
                    M[maxSatir, k] = M[i, k];
                    M[i, k] = gecici;
                }

                double pivot = M[i, i];
                if (Math.Abs(pivot) < 1e-9)
                    return false;

                for (int k = i; k <= n; k++) M[i, k] /= pivot;

                for (int k = 0; k < n; k++)
                {
                    if (k != i)
                    {
                        double carpan = M[k, i];
                        for (int j = i; j <= n; j++)
                            M[k, j] -= carpan * M[i, j];
                    }
                }
            }

            for (int i = 0; i < n; i++)
            {
                if (double.IsNaN(M[i, n]) || double.IsInfinity(M[i, n]))
                    return false;
                sonuc[i] = M[i, n];
            }
            return true;
        }

        private static bool Matris3x3TersAl(double[,] m, out double[,] ters)
        {
            ters = new double[3, 3];
            double det = m[0, 0] * (m[1, 1] * m[2, 2] - m[2, 1] * m[1, 2]) -
                         m[0, 1] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0]) +
                         m[0, 2] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0]);

            if (Math.Abs(det) < 1e-9)
                return false;

            double invDet = 1.0 / det;
            ters[0, 0] = (m[1, 1] * m[2, 2] - m[2, 1] * m[1, 2]) * invDet;
            ters[0, 1] = (m[0, 2] * m[2, 1] - m[0, 1] * m[2, 2]) * invDet;
            ters[0, 2] = (m[0, 1] * m[1, 2] - m[0, 2] * m[1, 1]) * invDet;
            ters[1, 0] = (m[1, 2] * m[2, 0] - m[1, 0] * m[2, 2]) * invDet;
            ters[1, 1] = (m[0, 0] * m[2, 2] - m[0, 2] * m[2, 0]) * invDet;
            ters[1, 2] = (m[1, 0] * m[0, 2] - m[0, 0] * m[1, 2]) * invDet;
            ters[2, 0] = (m[1, 0] * m[2, 1] - m[2, 0] * m[1, 1]) * invDet;
            ters[2, 1] = (m[2, 0] * m[0, 1] - m[0, 0] * m[2, 1]) * invDet;
            ters[2, 2] = (m[0, 0] * m[1, 1] - m[1, 0] * m[0, 1]) * invDet;
            return true;
        }

        private static Bitmap PerspektifTabelaSahnesiUret()
        {
            int w = 420, h = 380;
            Bitmap duzTabela = new Bitmap(310, 160);
            using (Graphics gt = Graphics.FromImage(duzTabela))
            {
                gt.SmoothingMode = SmoothingMode.AntiAlias;
                gt.Clear(Color.FromArgb(15, 23, 42));
                using Pen icCerceve = new Pen(Color.FromArgb(56, 189, 248), 5f);
                gt.DrawRectangle(icCerceve, 6, 6, 298, 148);
                using Font f1 = new Font("Segoe UI", 21f, FontStyle.Bold);
                using Font f2 = new Font("Segoe UI", 16f, FontStyle.Bold);
                gt.DrawString("GÖRÜNTÜ İŞLEME", f1, Brushes.White, 22, 32);
                gt.DrawString("PERSPEKTİF TEST", f2, Brushes.Gold, 52, 88);
            }

            Bitmap sahne = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(sahne))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush gokyuzu = new LinearGradientBrush(
                    new Rectangle(0, 0, w, h),
                    Color.FromArgb(186, 230, 253),
                    Color.FromArgb(241, 245, 249),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(gokyuzu, 0, 0, w, h);
                }

                // Bina duvarı
                Point[] bina =
                {
                    new Point(28, 80),
                    new Point(392, 28),
                    new Point(398, 355),
                    new Point(24, 355)
                };
                using SolidBrush duvarFirca = new SolidBrush(Color.FromArgb(148, 163, 184));
                g.FillPolygon(duvarFirca, bina);
            }

            // Düz tabelayı gerçek projektif homografi ile eğik dörtgene yerleştir
            double[,] A = new double[8, 8];
            double[] B = new double[8];
            PointF[] hedef =
            {
                new PointF(68, 125),
                new PointF(356, 72),
                new PointF(372, 272),
                new PointF(56, 236)
            };
            PointF[] kaynak =
            {
                new PointF(0, 0),
                new PointF(duzTabela.Width - 1, 0),
                new PointF(duzTabela.Width - 1, duzTabela.Height - 1),
                new PointF(0, duzTabela.Height - 1)
            };

            for (int i = 0; i < 4; i++)
            {
                double x = hedef[i].X, y = hedef[i].Y;
                double u = kaynak[i].X, v = kaynak[i].Y;
                int r1 = 2 * i, r2 = 2 * i + 1;
                A[r1, 0] = x; A[r1, 1] = y; A[r1, 2] = 1; A[r1, 6] = -x * u; A[r1, 7] = -y * u; B[r1] = u;
                A[r2, 3] = x; A[r2, 4] = y; A[r2, 5] = 1; A[r2, 6] = -x * v; A[r2, 7] = -y * v; B[r2] = v;
            }

            if (GaussJordanCoz(A, B, out double[] hMat))
            {
                for (int px = 45; px < 385; px++)
                {
                    for (int py = 65; py < 285; py++)
                    {
                        double payda = hMat[6] * px + hMat[7] * py + 1.0;
                        if (Math.Abs(payda) < 1e-6) continue;
                        double sx = (hMat[0] * px + hMat[1] * py + hMat[2]) / payda;
                        double sy = (hMat[3] * px + hMat[4] * py + hMat[5]) / payda;
                        if (sx >= 0 && sx < duzTabela.Width - 1 && sy >= 0 && sy < duzTabela.Height - 1)
                        {
                            sahne.SetPixel(px, py, duzTabela.GetPixel((int)sx, (int)sy));
                        }
                    }
                }
            }

            duzTabela.Dispose();
            return sahne;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            orijinalResim?.Dispose();
            cizimliResim?.Dispose();
            pbHam?.Image?.Dispose();
            pbSonuc?.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
