using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta5Odev7 : Form
    {
        private PictureBox pbOrijinal, pbMod, pbMean, pbMedian;
        private Label lblBoyut, lblModDurum, lblMeanDurum, lblMedianDurum;
        private Label lblOzet;
        private Label lblDurum;
        private ComboBox cmbBoyut;
        private CheckBox chkGriKilavuz;
        private Bitmap _orijinalBitmap;
        private bool _arayuzHazir;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkKart = Color.White;
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta5Odev7()
        {
            Text = "Hafta 5 - Ödev 7 | Mod (Tepe Değer) Filtresi";
            Font = new Font("Segoe UI", 9.5f);

            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            VarsayilanGorseliYukleVeCalistir();
        }

        private void ArayuzuOlustur()
        {
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                this,
                "Hafta 5 - Ödev 7 | Mod (Tepe Değer) Filtresi ve Mean / Median Karşılaştırması",
                "< Ödev 6", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev6()),
                "Ödev 8 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta5Odev8()));

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 310);
            FormGezintiYardimcisi.ModernAltDurumCubuguOlustur(this, "Tepe Değer", out lblDurum, out _);

            // Sağ panel kontrolleri
            Label lblPanelBaslik = new Label
            {
                Text = "MOD FİLTRESİ AYARLARI",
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

            Button btnCalistir = StilButon("Filtreleri Çalıştır", RenkMavi, Color.White, 168, 36);
            btnCalistir.Location = new Point(18, 90);
            btnCalistir.Click += (s, e) => FiltreleriCalistir();
            pnlSag.Controls.Add(btnCalistir);

            Button btnSifirla = StilButon("Sıfırla", Color.White, RenkMavi, 94, 36);
            btnSifirla.Location = new Point(194, 90);
            btnSifirla.Click += BtnSifirla_Click;
            pnlSag.Controls.Add(btnSifirla);

            Label lblBoyutBaslik = new Label
            {
                Text = "Şablon Boyutu (3x3 - 9x9):",
                ForeColor = RenkMetinGri,
                Location = new Point(18, 144),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblBoyutBaslik);

            cmbBoyut = new ComboBox
            {
                Location = new Point(18, 166),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBoyut.Items.AddRange(new object[]
            {
                "3x3 Şablon (9 Komşu)",
                "5x5 Şablon (25 Komşu)",
                "7x7 Şablon (49 Komşu)",
                "9x9 Şablon (81 Komşu)"
            });
            cmbBoyut.SelectedIndex = 0;
            cmbBoyut.SelectedIndexChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(cmbBoyut);

            chkGriKilavuz = new CheckBox
            {
                Text = "Gri Kılavuzlu RGB Modu (Sahte Renk Önler)",
                Checked = true,
                Location = new Point(18, 200),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.6f),
                ForeColor = RenkMetinKoyu
            };
            chkGriKilavuz.CheckedChanged += (s, e) =>
            {
                if (_arayuzHazir && _orijinalBitmap != null)
                    FiltreleriCalistir();
            };
            pnlSag.Controls.Add(chkGriKilavuz);

            // Sağ panel karşılaştırma ve özet kartı
            ModernKartPanel pnlOzet = FormGezintiYardimcisi.ModernOzetPaneliOlustur(new Point(18, 232), new Size(270, 385));
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "KARŞILAŞTIRMA VE ÖZET",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                BackColor = FormGezintiYardimcisi.AcikMaviZemin,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblOzet = new Label
            {
                Text = "Hazır.",
                Font = new Font("Segoe UI", 8.7f),
                ForeColor = RenkMetinKoyu,
                BackColor = FormGezintiYardimcisi.AcikMaviZemin,
                Location = new Point(12, 38),
                Size = new Size(246, 336)
            };
            pnlOzet.Controls.Add(lblOzet);

            // Ortadaki 2x2 esnek kart ızgarası
            TableLayoutPanel tblKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = FormGezintiYardimcisi.TemaZemin,
                Padding = new Padding(12, 8, 12, 8)
            };
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            Controls.Add(tblKartlar);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, tblKartlar);

            tblKartlar.Controls.Add(KartOlustur("1. Orijinal (Gürültülü Keskin Bölgeli)", "0×0", out pbOrijinal, out lblBoyut), 0, 0);
            tblKartlar.Controls.Add(KartOlustur("2. Mod (Tepe Değer) Filtresi", "3x3", out pbMod, out lblModDurum), 1, 0);
            tblKartlar.Controls.Add(KartOlustur("3. Mean (Ortalama) Karşılaştırma", "3x3", out pbMean, out lblMeanDurum), 0, 1);
            tblKartlar.Controls.Add(KartOlustur("4. Median (Ortanca) Karşılaştırma", "3x3", out pbMedian, out lblMedianDurum), 1, 1);

            _arayuzHazir = true;
        }

        private Panel KartOlustur(string baslik, string rozetMetin, out PictureBox pb, out Label lblRozet)
        {
            return FormGezintiYardimcisi.ModernResimKartiOlustur(baslik, rozetMetin, RenkAcikMavi, RenkMavi, out pb, out _, out lblRozet);
        }

        private Button StilButon(string metin, Color arkaPlan, Color yaziRengi, int genislik, int yukseklik)
        {
            return FormGezintiYardimcisi.YuvarlakButonOlustur(metin, arkaPlan, yaziRengi, genislik, yukseklik);
        }

        private int SeciliBoyut()
        {
            switch (cmbBoyut.SelectedIndex)
            {
                case 1: return 5;
                case 2: return 7;
                case 3: return 9;
                default: return 3;
            }
        }

        private void VarsayilanGorseliYukleVeCalistir()
        {
            _orijinalBitmap?.Dispose();
            _orijinalBitmap = VarsayilanTestBitmapOlustur(360, 240);
            GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
            lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
            FiltreleriCalistir();
        }

        private static Bitmap VarsayilanTestBitmapOlustur(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(30, 58, 138));

                using (Brush turuncu = new SolidBrush(Color.FromArgb(245, 158, 11)))
                    g.FillRectangle(turuncu, 32, 34, 128, 172);

                using (Brush yesil = new SolidBrush(Color.FromArgb(16, 185, 129)))
                    g.FillEllipse(yesil, 186, 40, 144, 144);

                using (Font f = new Font("Segoe UI", 26f, FontStyle.Bold))
                using (Brush beyaz = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("MOD", f, beyaz, new RectangleF(32, 34, 128, 172), sf);
                }
            }

            // Deterministik tuz-biber ve hafif renk gürültüsü ekle
            byte[] buf = BitmapOku24(bmp, out int stride);
            Random rnd = new Random(42);
            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    double p = rnd.NextDouble();
                    int idx = row + x * 3;
                    if (p < 0.035)
                    {
                        buf[idx] = 0; buf[idx + 1] = 0; buf[idx + 2] = 0;
                    }
                    else if (p < 0.07)
                    {
                        buf[idx] = 255; buf[idx + 1] = 255; buf[idx + 2] = 255;
                    }
                }
            }
            bmp.Dispose();
            return BitmapYaz24(buf, w, h, stride);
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
                            g.DrawImage(gecici, 0, 0, gecici.Width, gecici.Height);

                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = yeniOrig;
                    }

                    GorselAtaVeTemizle(pbOrijinal, new Bitmap(_orijinalBitmap));
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    FiltreleriCalistir();
                }
            }
        }

        private void BtnSifirla_Click(object sender, EventArgs e)
        {
            _arayuzHazir = false;
            cmbBoyut.SelectedIndex = 0;
            _arayuzHazir = true;
            VarsayilanGorseliYukleVeCalistir();
        }

        private void FiltreleriCalistir()
        {
            if (_orijinalBitmap == null) return;

            int n = SeciliBoyut();
            int w = _orijinalBitmap.Width;
            int h = _orijinalBitmap.Height;
            byte[] origBuf = BitmapOku24(_orijinalBitmap, out int stride);

            Stopwatch swMod = Stopwatch.StartNew();
            byte[] modBuf = ModFiltresiUygula(origBuf, w, h, stride, n, chkGriKilavuz == null || chkGriKilavuz.Checked);
            swMod.Stop();

            Stopwatch swMean = Stopwatch.StartNew();
            byte[] meanBuf = MeanFiltresiUygula(origBuf, w, h, stride, n);
            swMean.Stop();

            Stopwatch swMedian = Stopwatch.StartNew();
            byte[] medianBuf = MedianFiltresiUygula(origBuf, w, h, stride, n);
            swMedian.Stop();

            GorselAtaVeTemizle(pbMod, BitmapYaz24(modBuf, w, h, stride));
            GorselAtaVeTemizle(pbMean, BitmapYaz24(meanBuf, w, h, stride));
            GorselAtaVeTemizle(pbMedian, BitmapYaz24(medianBuf, w, h, stride));

            lblModDurum.Text = $"{n}x{n} • {swMod.ElapsedMilliseconds} ms";
            lblMeanDurum.Text = $"{n}x{n} • {swMean.ElapsedMilliseconds} ms";
            lblMedianDurum.Text = $"{n}x{n} • {swMedian.ElapsedMilliseconds} ms";

            lblDurum.Text = $"Tamamlandı: {n}x{n} şablon için Mod ({swMod.ElapsedMilliseconds} ms), Mean ({swMean.ElapsedMilliseconds} ms) ve Median ({swMedian.ElapsedMilliseconds} ms) hesaplandı.";

            lblOzet.Text =
                $"KARŞILAŞTIRMA ({n}x{n} ŞABLON):\n" +
                $"• Mod (Tepe Değer) : {swMod.ElapsedMilliseconds} ms\n" +
                $"• Mean (Ortalama)  : {swMean.ElapsedMilliseconds} ms\n" +
                $"• Median (Ortanca) : {swMedian.ElapsedMilliseconds} ms\n\n" +
                "MOD FİLTRESİ ÖZELLİKLERİ:\n" +
                $"• Pencere içindeki {n * n} komşu pikselin\n" +
                "  frekans histogramını çıkarır ve en\n" +
                "  sık tekrar eden değeri (tepe değeri)\n" +
                "  seçer.\n" +
                "• Keskin renk sınırlarını Mean ve\n" +
                "  Median'a göre daha dik korur;\n" +
                "  şablon 7x7 ve 9x9'a büyüdüğünde\n" +
                "  'yağlı boya / posterize' benzeri\n" +
                "  homojen bölgeler üretir.\n" +
                "• Fotoğraflarda tüm tonlar farklıysa\n" +
                "  komşu frekanslarını yakalamak için\n" +
                "  8'li kuantizasyon adımıyla tepe\n" +
                "  değer bulunur.";
        }

        private static byte[] ModFiltresiUygula(byte[] kaynak, int w, int h, int stride, int boyut, bool griKilavuzlu = true)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            const int binSayisi = 32; // 256 / 8 kuantizasyon

            int[] histB = new int[binSayisi];
            int[] histG = new int[binSayisi];
            int[] histR = new int[binSayisi];
            int[] histGri = new int[binSayisi];

            int[] sumB = new int[binSayisi];
            int[] sumG = new int[binSayisi];
            int[] sumR = new int[binSayisi];

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idxOut = rowOut + x * 3;
                    byte merkezB = kaynak[idxOut];
                    byte merkezG = kaynak[idxOut + 1];
                    byte merkezR = kaynak[idxOut + 2];

                    if (griKilavuzlu)
                    {
                        Array.Clear(histGri, 0, binSayisi);
                        Array.Clear(sumB, 0, binSayisi);
                        Array.Clear(sumG, 0, binSayisi);
                        Array.Clear(sumR, 0, binSayisi);

                        for (int j = -yari; j <= yari; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int nRow = ny * stride;
                            for (int i = -yari; i <= yari; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = nRow + nx * 3;

                                byte vb = kaynak[nIdx];
                                byte vg = kaynak[nIdx + 1];
                                byte vr = kaynak[nIdx + 2];
                                int bGri = ((vr + vg + vb) / 3) >> 3;

                                histGri[bGri]++;
                                sumB[bGri] += vb;
                                sumG[bGri] += vg;
                                sumR[bGri] += vr;
                            }
                        }

                        // Eşitlik durumunda merkez pikselin kümesini koru (sol-üst kaymayı önler)
                        int merkezBin = ((merkezR + merkezG + merkezB) / 3) >> 3;
                        int bestBin = merkezBin;
                        int maxCount = histGri[merkezBin];

                        for (int k = 0; k < binSayisi; k++)
                        {
                            if (histGri[k] > maxCount)
                            {
                                maxCount = histGri[k];
                                bestBin = k;
                            }
                        }

                        cikis[idxOut] = Clamp((int)Math.Round(sumB[bestBin] / (double)maxCount));
                        cikis[idxOut + 1] = Clamp((int)Math.Round(sumG[bestBin] / (double)maxCount));
                        cikis[idxOut + 2] = Clamp((int)Math.Round(sumR[bestBin] / (double)maxCount));
                    }
                    else
                    {
                        Array.Clear(histB, 0, binSayisi);
                        Array.Clear(histG, 0, binSayisi);
                        Array.Clear(histR, 0, binSayisi);
                        Array.Clear(sumB, 0, binSayisi);
                        Array.Clear(sumG, 0, binSayisi);
                        Array.Clear(sumR, 0, binSayisi);

                        for (int j = -yari; j <= yari; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int nRow = ny * stride;
                            for (int i = -yari; i <= yari; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = nRow + nx * 3;

                                byte vb = kaynak[nIdx];
                                byte vg = kaynak[nIdx + 1];
                                byte vr = kaynak[nIdx + 2];

                                int bb = vb >> 3;
                                int bg = vg >> 3;
                                int br = vr >> 3;

                                histB[bb]++; sumB[bb] += vb;
                                histG[bg]++; sumG[bg] += vg;
                                histR[br]++; sumR[br] += vr;
                            }
                        }

                        // Eşitlik durumunda merkez pikselin kanal kümesini koru
                        int bestBinB = merkezB >> 3, maxCountB = histB[bestBinB];
                        int bestBinG = merkezG >> 3, maxCountG = histG[bestBinG];
                        int bestBinR = merkezR >> 3, maxCountR = histR[bestBinR];

                        for (int k = 0; k < binSayisi; k++)
                        {
                            if (histB[k] > maxCountB) { maxCountB = histB[k]; bestBinB = k; }
                            if (histG[k] > maxCountG) { maxCountG = histG[k]; bestBinG = k; }
                            if (histR[k] > maxCountR) { maxCountR = histR[k]; bestBinR = k; }
                        }

                        cikis[idxOut] = Clamp((int)Math.Round(sumB[bestBinB] / (double)maxCountB));
                        cikis[idxOut + 1] = Clamp((int)Math.Round(sumG[bestBinG] / (double)maxCountG));
                        cikis[idxOut + 2] = Clamp((int)Math.Round(sumR[bestBinR] / (double)maxCountR));
                    }
                }
            }
            return cikis;
        }

        private static byte[] MeanFiltresiUygula(byte[] kaynak, int w, int h, int stride, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            double bolen = boyut * boyut;

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int tB = 0, tG = 0, tR = 0;
                    for (int j = -yari; j <= yari; j++)
                    {
                        int ny = Math.Min(h - 1, Math.Max(0, y + j));
                        int nRow = ny * stride;
                        for (int i = -yari; i <= yari; i++)
                        {
                            int nx = Math.Min(w - 1, Math.Max(0, x + i));
                            int nIdx = nRow + nx * 3;
                            tB += kaynak[nIdx];
                            tG += kaynak[nIdx + 1];
                            tR += kaynak[nIdx + 2];
                        }
                    }

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = Clamp((int)Math.Round(tB / bolen));
                    cikis[idxOut + 1] = Clamp((int)Math.Round(tG / bolen));
                    cikis[idxOut + 2] = Clamp((int)Math.Round(tR / bolen));
                }
            }
            return cikis;
        }

        private static byte[] MedianFiltresiUygula(byte[] kaynak, int w, int h, int stride, int boyut)
        {
            byte[] cikis = new byte[h * stride];
            int yari = boyut / 2;
            int kapasite = boyut * boyut;
            int orta = kapasite / 2;

            byte[] bDizi = new byte[kapasite];
            byte[] gDizi = new byte[kapasite];
            byte[] rDizi = new byte[kapasite];

            for (int y = 0; y < h; y++)
            {
                int rowOut = y * stride;
                for (int x = 0; x < w; x++)
                {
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

                    Array.Sort(bDizi);
                    Array.Sort(gDizi);
                    Array.Sort(rDizi);

                    int idxOut = rowOut + x * 3;
                    cikis[idxOut] = bDizi[orta];
                    cikis[idxOut + 1] = gDizi[orta];
                    cikis[idxOut + 2] = rDizi[orta];
                }
            }
            return cikis;
        }

        private static void GorselAtaVeTemizle(PictureBox pb, Bitmap yeniBmp)
        {
            Image eski = pb.Image;
            pb.Image = yeniBmp;
            if (!ReferenceEquals(eski, yeniBmp))
                eski?.Dispose();
            pb.Refresh();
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