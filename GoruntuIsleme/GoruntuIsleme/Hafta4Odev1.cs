using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta4Odev1 : Form
    {
        private Bitmap orijinalResim;
        private Bitmap cizimliResim;
        private List<PointF> secilenNoktalar = new List<PointF>();

        public Hafta4Odev1()
        {
            InitializeComponent();
        }

        private void btnOncekiHafta_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev13());
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.AnaFormaDon(this);
        }

        private void btnSonrakiHafta_Click(object sender, EventArgs e)
        {
            FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev1());
        }

        private void btnResimYukle_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    orijinalResim = new Bitmap(ofd.FileName);
                    cizimliResim = new Bitmap(orijinalResim);
                    pbKaynak.Image = cizimliResim;
                    pbHam.Image = null;
                    pbSonuc.Image = null;
                    secilenNoktalar.Clear();
                    lblNoktaSayac.Text = "0 / 8";
                    lblDurum.Text = "1. Adım: Eğik tabelanın 4 köşesine (1, 2, 3, 4) sırayla tıklayın (Sol-Üst → Sağ-Üst → Sağ-Alt → Sol-Alt).";
                }
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            if (orijinalResim == null) return;
            secilenNoktalar.Clear();
            cizimliResim = new Bitmap(orijinalResim);
            pbKaynak.Image = cizimliResim;
            pbHam.Image = null;
            pbSonuc.Image = null;
            lblNoktaSayac.Text = "0 / 8";
            lblDurum.Text = "Noktalar sıfırlandı. Tabelanın 4 köşesine sırayla tıklayın.";
        }

        private void rbYontem_CheckedChanged(object sender, EventArgs e)
        {
            lblYontemRozet.Text = rb3x3Ortalama.Checked ? "3x3 Ortalama" : "Bilineer İnt.";
            if (secilenNoktalar.Count == 8 && orijinalResim != null)
            {
                PerspektifDuzelt();
            }
        }

        private void btnUygula_Click(object sender, EventArgs e)
        {
            if (secilenNoktalar.Count < 8)
            {
                MessageBox.Show("Lütfen önce resim üzerinde 8 noktayı (4 kaynak + 4 hedef) seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            PerspektifDuzelt();
        }

        private PointF EkranKoordinatiniPikseleCevir(PictureBox pb, Point mouseKonum)
        {
            if (pb.Image == null) return PointF.Empty;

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

        private void pbKaynak_MouseClick(object sender, MouseEventArgs e)
        {
            if (orijinalResim == null || secilenNoktalar.Count >= 8) return;

            PointF gercekNokta = EkranKoordinatiniPikseleCevir(pbKaynak, e.Location);
            if (gercekNokta.X < 0 || gercekNokta.Y < 0) return;

            secilenNoktalar.Add(gercekNokta);
            lblNoktaSayac.Text = $"{secilenNoktalar.Count} / 8";

            int yaricap = Math.Max(4, orijinalResim.Width / 90);
            float fontBoyutu = Math.Max(10f, orijinalResim.Width / 35f);

            using (Graphics g = Graphics.FromImage(cizimliResim))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                bool kaynakMi = secilenNoktalar.Count <= 4;
                Brush firca = kaynakMi ? Brushes.Crimson : Brushes.DodgerBlue;
                Pen cerceve = new Pen(Color.White, 2);
                string etiket = kaynakMi
                    ? secilenNoktalar.Count.ToString()
                    : ((char)('a' + secilenNoktalar.Count - 5)).ToString();

                g.FillEllipse(firca, gercekNokta.X - yaricap, gercekNokta.Y - yaricap, yaricap * 2, yaricap * 2);
                g.DrawEllipse(cerceve, gercekNokta.X - yaricap, gercekNokta.Y - yaricap, yaricap * 2, yaricap * 2);
                g.DrawString(etiket, new Font("Segoe UI", fontBoyutu, FontStyle.Bold), firca, gercekNokta.X + yaricap + 2, gercekNokta.Y - yaricap);
            }
            pbKaynak.Refresh();

            if (secilenNoktalar.Count < 4)
            {
                lblDurum.Text = $"Kaynak nokta {secilenNoktalar.Count}/4 seçildi. Sıradaki tabela köşesine tıklayın.";
            }
            else if (secilenNoktalar.Count == 4)
            {
                lblDurum.Text = "2. Adım: Hedef düz dikdörtgenin 4 köşesine (a, b, c, d) aynı sırayla tıklayın.";
            }
            else if (secilenNoktalar.Count < 8)
            {
                lblDurum.Text = $"Hedef nokta {secilenNoktalar.Count - 4}/4 seçildi. Kalan hedef köşelere tıklayın.";
            }
            else
            {
                lblDurum.Text = "8 nokta tamamlandı. Gauss-Jordan matrisi çözülüyor...";
                PerspektifDuzelt();
            }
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

            double[] h = GaussJordanCoz(A, B);

            int genislik = orijinalResim.Width;
            int yukseklik = orijinalResim.Height;
            Bitmap hamSonuc = new Bitmap(genislik, yukseklik);
            bool[,] dolduMu = new bool[genislik, yukseklik];
            int bosPikselSayisi = 0;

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

            pbHam.Image = hamSonuc;

            // 2. Seçilen Yönteme Göre İyileştirme
            Bitmap iyilestirilmisSonuc;

            if (rb3x3Ortalama.Checked)
            {
                // Yöntem A: Ödevde istenen 3x3 Komşuluk (9 Piksel) Ortalaması
                iyilestirilmisSonuc = new Bitmap(hamSonuc);

                for (int x = 1; x < genislik - 1; x++)
                {
                    for (int y = 1; y < yukseklik - 1; y++)
                    {
                        if (!dolduMu[x, y])
                        {
                            bosPikselSayisi++;
                            int toplamR = 0, toplamG = 0, toplamB = 0;
                            int gecerliKomsu = 0;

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
                lblDurum.Text = $"Tamamlandı: {bosPikselSayisi} siyah boşluk (alias) noktası 3x3 komşuluk ortalaması ile dolduruldu.";
            }
            else
            {
                // Yöntem B: Ters Dönüşüm (Backward Mapping) + Bilineer İnterpolasyon (Gelişmiş Yöntem)
                iyilestirilmisSonuc = new Bitmap(genislik, yukseklik);
                double[,] H = new double[3, 3]
                {
                    { h[0], h[1], h[2] },
                    { h[3], h[4], h[5] },
                    { h[6], h[7], 1.0 }
                };
                double[,] H_ters = Matris3x3TersAl(H);

                for (int u = 0; u < genislik; u++)
                {
                    for (int v = 0; v < yukseklik; v++)
                    {
                        double w = H_ters[2, 0] * u + H_ters[2, 1] * v + H_ters[2, 2];
                        if (Math.Abs(w) < 1e-6) continue;

                        double x = (H_ters[0, 0] * u + H_ters[0, 1] * v + H_ters[0, 2]) / w;
                        double y = (H_ters[1, 0] * u + H_ters[1, 1] * v + H_ters[1, 2]) / w;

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
                                Math.Max(0, Math.Min(255, r)),
                                Math.Max(0, Math.Min(255, g)),
                                Math.Max(0, Math.Min(255, b))));
                        }
                    }
                }
                lblDurum.Text = "Tamamlandı: Ters dönüşüm (Backward Mapping) + Bilineer interpolasyon ile sıfır kayıplı iyileştirme uygulandı.";
            }

            pbSonuc.Image = iyilestirilmisSonuc;
        }

        private double[] GaussJordanCoz(double[,] A, double[] B)
        {
            int n = 8;
            double[,] M = new double[n, n + 1];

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

            double[] sonuc = new double[n];
            for (int i = 0; i < n; i++) sonuc[i] = M[i, n];
            return sonuc;
        }

        private double[,] Matris3x3TersAl(double[,] m)
        {
            double det = m[0, 0] * (m[1, 1] * m[2, 2] - m[2, 1] * m[1, 2]) -
                         m[0, 1] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0]) +
                         m[0, 2] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0]);

            double invDet = 1.0 / det;
            double[,] ters = new double[3, 3];

            ters[0, 0] = (m[1, 1] * m[2, 2] - m[2, 1] * m[1, 2]) * invDet;
            ters[0, 1] = (m[0, 2] * m[2, 1] - m[0, 1] * m[2, 2]) * invDet;
            ters[0, 2] = (m[0, 1] * m[1, 2] - m[0, 2] * m[1, 1]) * invDet;
            ters[1, 0] = (m[1, 2] * m[2, 0] - m[1, 0] * m[2, 2]) * invDet;
            ters[1, 1] = (m[0, 0] * m[2, 2] - m[0, 2] * m[2, 0]) * invDet;
            ters[1, 2] = (m[1, 0] * m[0, 2] - m[0, 0] * m[1, 2]) * invDet;
            ters[2, 0] = (m[1, 0] * m[2, 1] - m[2, 0] * m[1, 1]) * invDet;
            ters[2, 1] = (m[2, 0] * m[0, 1] - m[0, 0] * m[2, 1]) * invDet;
            ters[2, 2] = (m[0, 0] * m[1, 1] - m[1, 0] * m[0, 1]) * invDet;

            return ters;
        }
    }
}