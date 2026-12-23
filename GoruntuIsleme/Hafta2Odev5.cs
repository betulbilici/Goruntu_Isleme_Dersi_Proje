using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace GoruntuIsleme
{
    public partial class Hafta2Odev5 : Form
    {
        private Bitmap orijinalBmp = null;
        private int[] histR = new int[256];
        private int[] histG = new int[256];
        private int[] histB = new int[256];

        private ModernHapRozet rozetOrijinal;
        private ModernHapRozet rozetSonuc1;
        private ModernHapRozet rozetSonuc2;
        private ModernHapRozet rozetHistR;
        private ModernHapRozet rozetHistG;
        private ModernHapRozet rozetHistB;
        private Label lblAnaliz;

        public Hafta2Odev5()
        {
            InitializeComponent();
            ModernArayuzuUygula();
            VarsayilanGoruntuyuYukle();
            this.Shown += (s, e) =>
            {
                if (orijinalBmp != null)
                    HistogramlariHesaplaVeCiz();
            };
        }

        private void ModernArayuzuUygula()
        {
            // 1. Form Temel Ayarları (1250x750, Standart Kenarlık ve X ile Ana Menüye Dönüş)
            FormGezintiYardimcisi.FormuHazirla(this);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Text = "Hafta 2 - Ödev 5: RGB Kanal Bazlı Kontrast Germe vs. Ders Notu Formülü";

            // Designer'daki tüm eski kontrolleri gizle
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Visible = false;
            }

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 2 - Ödev 5 | RGB Kanal Bazlı Kontrast Germe ve C Katsayısı Formülü",
                oncekiYazi: "< Ödev 4",
                oncekiTikla: () =>
                {
                    Form odev4 = Application.OpenForms["Hafta2Odev4"];
                    if (odev4 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev4);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta2Odev4());
                },
                sonrakiYazi: "Ödev 6 >",
                sonrakiTikla: () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta2Odev6())
            );

            // 3. Sağ Kontrol Paneli
            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 290);

            Label lblKontrolBaslik = new Label
            {
                Text = "Kontrast Parametreleri",
                Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 16),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKontrolBaslik);

            // Resim Seç Butonu
            ModernHapButon btnModernResimSec = FormGezintiYardimcisi.ModernButonOlustur("📁 Resim Seç", true, 252, 38);
            btnModernResimSec.Location = new Point(18, 46);
            btnModernResimSec.Click += btnResimSec_Click;
            pnlSag.Controls.Add(btnModernResimSec);

            // C Katsayısı (-255 .. +255)
            Label lblCBaslik = new Label
            {
                Text = "C Katsayısı (-255 .. +255):",
                Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 96),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblCBaslik);

            txtC.Parent?.Controls.Remove(txtC);
            txtC.Visible = true;
            txtC.Location = new Point(18, 118);
            txtC.Size = new Size(252, 28);
            txtC.Font = new Font("Segoe UI Semibold", 9.8f, FontStyle.Bold);
            txtC.TextAlign = HorizontalAlignment.Center;
            if (string.IsNullOrWhiteSpace(txtC.Text)) txtC.Text = "50";
            pnlSag.Controls.Add(txtC);

            // R, G, B Kanal Sınırları (Min - Max)
            KanalSinirSatiriEkle(pnlSag, "R Sınırları:", Color.FromArgb(220, 38, 38), 156, txtRMin, txtRMax, 0);
            KanalSinirSatiriEkle(pnlSag, "G Sınırları:", Color.FromArgb(22, 163, 74), 194, txtGMin, txtGMax, 1);
            KanalSinirSatiriEkle(pnlSag, "B Sınırları:", Color.FromArgb(37, 99, 235), 232, txtBMin, txtBMax, 2);

            // Kontrast Uygula Butonu
            ModernHapButon btnModernUygula = FormGezintiYardimcisi.ModernButonOlustur("⚡ Kontrast Uygula", false, 252, 38);
            btnModernUygula.Location = new Point(18, 274);
            btnModernUygula.Click += btnKontrastUygula_Click;
            pnlSag.Controls.Add(btnModernUygula);

            // Kullanım İpucu Kartı
            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, 324),
                boyut: new Size(252, 240),
                icerikEtiketi: out Label lblBilgi
            );
            lblBilgi.Text =
                "Kullanım & Formüller:\n\n" +
                "• Histogram üzerinde Sol Tık: Min sınırını, Sağ Tık: Max sınırını belirler.\n" +
                "• Yöntem (a): R, G, B kanalları ayrı gerilir.\n" +
                "• Yöntem (b): F = 259(C+255) / 255(259-C) katsayısı ile 128 merkezli kontrast uygulanır.";
            pnlSag.Controls.Add(bilgiKarti);

            // 4. Orta Çalışma Alanı (Üst: 3 Görüntü Kartı | Orta: 3 RGB Histogramı | Alt: Akademik Yorum & Analiz)
            Panel pnlOrta = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = FormGezintiYardimcisi.TemaZemin
            };

            TableLayoutPanel anaYerlesim = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 38f));
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 39f));
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 23f));
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));

            // Satır 0: 3 Görüntü Kartı
            TableLayoutPanel goruntuIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            goruntuIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            goruntuIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            goruntuIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            goruntuIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            rozetOrijinal = new ModernHapRozet(); rozetOrijinal.MetinGuncelle("RGB");
            rozetSonuc1 = new ModernHapRozet(); rozetSonuc1.MetinGuncelle("Yöntem A");
            rozetSonuc2 = new ModernHapRozet(); rozetSonuc2.MetinGuncelle("Yöntem B");

            MevcutPictureBoxKartaTasi(goruntuIzgara, 0, 0, "Orijinal Renkli Resim", picOrijinal, FormGezintiYardimcisi.TemaZemin, rozetOrijinal);
            MevcutPictureBoxKartaTasi(goruntuIzgara, 1, 0, "Ayrı Kanal Germe (a)", picSonuc1, FormGezintiYardimcisi.TemaZemin, rozetSonuc1);
            MevcutPictureBoxKartaTasi(goruntuIzgara, 2, 0, "Ders Notu Formülü (b)", picSonuc2, FormGezintiYardimcisi.TemaZemin, rozetSonuc2);

            // Satır 1: 3 RGB Histogram Kartı
            TableLayoutPanel histIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            histIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            histIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            histIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            histIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            rozetHistR = new ModernHapRozet(); rozetHistR.MetinGuncelle("0 - 255");
            rozetHistG = new ModernHapRozet(); rozetHistG.MetinGuncelle("0 - 255");
            rozetHistB = new ModernHapRozet(); rozetHistB.MetinGuncelle("0 - 255");

            MevcutPictureBoxKartaTasi(histIzgara, 0, 0, "Kırmızı (R) Histogram", picHistR, Color.FromArgb(15, 23, 42), rozetHistR);
            MevcutPictureBoxKartaTasi(histIzgara, 1, 0, "Yeşil (G) Histogram", picHistG, Color.FromArgb(15, 23, 42), rozetHistG);
            MevcutPictureBoxKartaTasi(histIzgara, 2, 0, "Mavi (B) Histogram", picHistB, Color.FromArgb(15, 23, 42), rozetHistB);

            PictureBox[] histKutulari = { picHistR, picHistG, picHistB };
            for (int i = 0; i < 3; i++)
            {
                int kanalIdx = i;
                histKutulari[i].Cursor = Cursors.Hand;
                histKutulari[i].SizeMode = PictureBoxSizeMode.StretchImage;
                histKutulari[i].MouseDown += (s, e) =>
                {
                    TextBox tMin = kanalIdx == 0 ? txtRMin : (kanalIdx == 1 ? txtGMin : txtBMin);
                    TextBox tMax = kanalIdx == 0 ? txtRMax : (kanalIdx == 1 ? txtGMax : txtBMax);
                    HistMouseDown(e, tMin, tMax, kanalIdx);
                };
                histKutulari[i].Resize += (s, e) =>
                {
                    if (orijinalBmp != null)
                        KanalHistograminiYenile(kanalIdx);
                };
            }

            // Satır 2: Akademik Yorum Kartı
            ModernKartPanel yorumKart = new ModernKartPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5),
                Padding = new Padding(10)
            };

            Label lblYorumBaslik = new Label
            {
                Text = "Yöntem Karşılaştırması ve Akademik Yorum",
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI Semibold", 9.3f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                BackColor = Color.White
            };

            txtYorum.Parent?.Controls.Remove(txtYorum);
            txtYorum.Visible = true;
            txtYorum.Dock = DockStyle.Fill;
            txtYorum.BorderStyle = BorderStyle.None;
            txtYorum.BackColor = Color.White;
            txtYorum.Font = new Font("Segoe UI", 9.1f);
            txtYorum.ReadOnly = true;
            txtYorum.Multiline = true;
            txtYorum.ScrollBars = ScrollBars.Vertical;

            yorumKart.Controls.Add(txtYorum);
            yorumKart.Controls.Add(lblYorumBaslik);

            // Satır 3: Alt Analiz Şeridi
            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "RGB kanal sınırlarını histogramlara tıklayarak seçin ve 'Kontrast Uygula' butonuna basınız.",
                out lblAnaliz,
                "Hazır"
            );

            anaYerlesim.Controls.Add(goruntuIzgara, 0, 0);
            anaYerlesim.Controls.Add(histIzgara, 0, 1);
            anaYerlesim.Controls.Add(yorumKart, 0, 2);
            anaYerlesim.Controls.Add(altSerit, 0, 3);
            pnlOrta.Controls.Add(anaYerlesim);

            this.Controls.Add(pnlOrta);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, pnlOrta);
        }

        private void KanalSinirSatiriEkle(Panel pnl, string etiket, Color renk, int y, TextBox tMin, TextBox tMax, int kanalIdx)
        {
            Label lbl = new Label
            {
                Text = etiket,
                Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
                ForeColor = renk,
                Location = new Point(18, y + 4),
                AutoSize = true
            };
            pnl.Controls.Add(lbl);

            tMin.Parent?.Controls.Remove(tMin);
            tMin.Visible = true;
            tMin.Location = new Point(108, y);
            tMin.Size = new Size(76, 28);
            tMin.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            tMin.TextAlign = HorizontalAlignment.Center;
            tMin.Text = "0";
            tMin.TextChanged += (s, e) =>
            {
                if (orijinalBmp != null) KanalHistograminiYenile(kanalIdx);
            };
            pnl.Controls.Add(tMin);

            tMax.Parent?.Controls.Remove(tMax);
            tMax.Visible = true;
            tMax.Location = new Point(194, y);
            tMax.Size = new Size(76, 28);
            tMax.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            tMax.TextAlign = HorizontalAlignment.Center;
            tMax.Text = "255";
            tMax.TextChanged += (s, e) =>
            {
                if (orijinalBmp != null) KanalHistograminiYenile(kanalIdx);
            };
            pnl.Controls.Add(tMax);
        }

        private void MevcutPictureBoxKartaTasi(
            TableLayoutPanel tablo,
            int sutun,
            int satir,
            string baslik,
            PictureBox mevcutPb,
            Color zeminRengi,
            ModernHapRozet sagUstRozet = null)
        {
            ModernKartPanel kart = new ModernKartPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5),
                Padding = new Padding(10)
            };

            Panel pnlKartUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 26,
                BackColor = Color.White
            };

            Label lbl = new Label
            {
                Text = baslik,
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(0, 3),
                Font = new Font("Segoe UI Semibold", 9.3f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                BackColor = Color.White
            };
            pnlKartUst.Controls.Add(lbl);

            if (sagUstRozet != null)
            {
                sagUstRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                sagUstRozet.Location = new Point(pnlKartUst.Width - sagUstRozet.Width - 2, 1);
                pnlKartUst.Resize += (s, e) =>
                {
                    sagUstRozet.Location = new Point(pnlKartUst.Width - sagUstRozet.Width - 2, 1);
                };
                pnlKartUst.Controls.Add(sagUstRozet);
                sagUstRozet.BringToFront();
            }

            mevcutPb.Parent?.Controls.Remove(mevcutPb);
            mevcutPb.Visible = true;
            mevcutPb.Dock = DockStyle.Fill;
            mevcutPb.SizeMode = PictureBoxSizeMode.Zoom;
            mevcutPb.BorderStyle = BorderStyle.None;
            mevcutPb.BackColor = zeminRengi;

            kart.Controls.Add(mevcutPb);
            kart.Controls.Add(pnlKartUst);
            tablo.Controls.Add(kart, sutun, satir);
        }

        private void VarsayilanGoruntuyuYukle()
        {
            const string hedefDosya = "hafta2-5.jpg";

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                string kaynakAdi = Array.Find(
                    asm.GetManifestResourceNames(),
                    n => n.EndsWith("." + hedefDosya, StringComparison.OrdinalIgnoreCase)
                      || n.Equals(hedefDosya, StringComparison.OrdinalIgnoreCase));

                if (kaynakAdi == null)
                    return;

                using (Stream stream = asm.GetManifestResourceStream(kaynakAdi))
                using (Bitmap okunan = new Bitmap(stream))
                {
                    if (okunan.Width <= 0 || okunan.Height <= 0)
                        return;

                    orijinalBmp?.Dispose();
                    orijinalBmp = Format24RgbKopya(okunan);

                    GoruntuyuHazirlaVeCiz();
                }
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private static Bitmap Format24RgbKopya(Image kaynak)
        {
            Bitmap kopya = new Bitmap(kaynak.Width, kaynak.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(kopya))
            {
                g.DrawImage(kaynak, 0, 0, kaynak.Width, kaynak.Height);
            }
            return kopya;
        }

        private void GoruntuyuHazirlaVeCiz()
        {
            picOrijinal.Image?.Dispose();
            picOrijinal.Image = (Bitmap)orijinalBmp.Clone();
            rozetOrijinal.MetinGuncelle($"{orijinalBmp.Width}×{orijinalBmp.Height}");

            this.PerformLayout();
            HistogramlariHesaplaVeCiz();
            lblAnaliz.Text = $"Resim yüklendi ({orijinalBmp.Width}×{orijinalBmp.Height} px) • Histogramlar üzerinden Sol/Sağ tıkla sınırları belirleyin.";
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("RGB Kontrast Karşılaştırması İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            try
            {
                using (Image okunan = Image.FromFile(dosyaYolu))
                {
                    orijinalBmp?.Dispose();
                    orijinalBmp = Format24RgbKopya(okunan);
                }
            }
            catch
            {
                MessageBox.Show("Resim yüklenemedi!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GoruntuyuHazirlaVeCiz();
        }

        private void HistMouseDown(MouseEventArgs e, TextBox txtMin, TextBox txtMax, int kanalIdx)
        {
            PictureBox pBox = (kanalIdx == 0) ? picHistR : (kanalIdx == 1 ? picHistG : picHistB);
            if (orijinalBmp == null || pBox.ClientSize.Width <= 1) return;

            int val = Math.Clamp((int)((float)e.X / (pBox.ClientSize.Width - 1) * 255f), 0, 255);

            if (e.Button == MouseButtons.Left)
                txtMin.Text = val.ToString();
            else if (e.Button == MouseButtons.Right)
                txtMax.Text = val.ToString();

            KanalHistograminiYenile(kanalIdx);
        }

        private void KanalHistograminiYenile(int kanalIdx)
        {
            if (kanalIdx == 0)
            {
                TekHistogramCiz(picHistR, histR, Color.FromArgb(248, 113, 113), txtRMin, txtRMax);
                rozetHistR?.MetinGuncelle($"{txtRMin.Text} - {txtRMax.Text}");
            }
            else if (kanalIdx == 1)
            {
                TekHistogramCiz(picHistG, histG, Color.FromArgb(74, 222, 128), txtGMin, txtGMax);
                rozetHistG?.MetinGuncelle($"{txtGMin.Text} - {txtGMax.Text}");
            }
            else
            {
                TekHistogramCiz(picHistB, histB, Color.FromArgb(56, 189, 248), txtBMin, txtBMax);
                rozetHistB?.MetinGuncelle($"{txtBMin.Text} - {txtBMax.Text}");
            }
        }

        private void HistogramlariHesaplaVeCiz()
        {
            if (orijinalBmp == null) return;

            Array.Clear(histR, 0, 256);
            Array.Clear(histG, 0, 256);
            Array.Clear(histB, 0, 256);

            int w = orijinalBmp.Width;
            int h = orijinalBmp.Height;
            BitmapData data = orijinalBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                int stride = Math.Abs(data.Stride);
                byte[] buf = new byte[stride * h];
                Marshal.Copy(data.Scan0, buf, 0, buf.Length);

                for (int y = 0; y < h; y++)
                {
                    int satir = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = satir + x * 3;
                        histB[buf[idx]]++;
                        histG[buf[idx + 1]]++;
                        histR[buf[idx + 2]]++;
                    }
                }
            }
            finally
            {
                orijinalBmp.UnlockBits(data);
            }

            KanalHistograminiYenile(0);
            KanalHistograminiYenile(1);
            KanalHistograminiYenile(2);
        }

        private void TekHistogramCiz(PictureBox pb, int[] hist, Color renk, TextBox tMin, TextBox tMax)
        {
            if (pb == null) return;

            int w = pb.ClientSize.Width > 10 ? pb.ClientSize.Width : 340;
            int h = pb.ClientSize.Height > 10 ? pb.ClientSize.Height : 130;
            Bitmap bmp = new Bitmap(w, h);

            int max = 1;
            for (int i = 0; i < 256; i++)
            {
                if (hist[i] > max) max = hist[i];
            }

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(15, 23, 42));

                using (Pen pRef = new Pen(Color.FromArgb(51, 65, 85), 1))
                {
                    for (int i = 50; i <= 250; i += 50)
                    {
                        float xRef = (float)i / 255f * (w - 1);
                        g.DrawLine(pRef, xRef, 0, xRef, h);
                    }
                }

                if (orijinalBmp != null)
                {
                    using (Pen p = new Pen(renk, 1.5f))
                    {
                        for (int i = 0; i < 256; i++)
                        {
                            float x = (float)i / 255f * (w - 1);
                            float barH = ((float)hist[i] / max) * (h - 6);
                            g.DrawLine(p, x, h - 1, x, h - 1 - barH);
                        }
                    }
                }

                int.TryParse(tMin?.Text, out int minVal);
                int.TryParse(tMax?.Text, out int maxVal);
                using (Pen pLimit = new Pen(Color.White, 1.6f))
                {
                    float xMin = (float)Math.Clamp(minVal, 0, 255) / 255f * (w - 1);
                    float xMax = (float)Math.Clamp(maxVal, 0, 255) / 255f * (w - 1);
                    g.DrawLine(pLimit, xMin, 0, xMin, h);
                    g.DrawLine(pLimit, xMax, 0, xMax, h);
                }
            }

            pb.Image?.Dispose();
            pb.Image = bmp;
            pb.Refresh();
        }

        private void btnKontrastUygula_Click(object sender, EventArgs e)
        {
            if (orijinalBmp == null)
            {
                MessageBox.Show("Lütfen önce bir resim seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int.TryParse(txtRMin?.Text, out int rMin); int.TryParse(txtRMax?.Text, out int rMax);
            int.TryParse(txtGMin?.Text, out int gMin); int.TryParse(txtGMax?.Text, out int gMax);
            int.TryParse(txtBMin?.Text, out int bMin); int.TryParse(txtBMax?.Text, out int bMax);

            if (rMin >= rMax || gMin >= gMax || bMin >= bMax)
            {
                MessageBox.Show("Seçilen minimum değerler maksimum değerlerden küçük olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double C_KontrastSeviyesi = 50;
            if (txtC != null) double.TryParse(txtC.Text, out C_KontrastSeviyesi);
            C_KontrastSeviyesi = Math.Clamp(C_KontrastSeviyesi, -255, 255);
            double F_KontrastFaktoru = (259.0 * (C_KontrastSeviyesi + 255.0)) / (255.0 * (259.0 - C_KontrastSeviyesi));

            int w = orijinalBmp.Width;
            int h = orijinalBmp.Height;
            Rectangle rect = new Rectangle(0, 0, w, h);
            Bitmap sonuc1 = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            Bitmap sonuc2 = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData srcData = orijinalBmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dst1Data = sonuc1.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData dst2Data = sonuc2.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int stride = Math.Abs(srcData.Stride);
                int byteSayisi = stride * h;
                byte[] src = new byte[byteSayisi];
                byte[] dst1 = new byte[byteSayisi];
                byte[] dst2 = new byte[byteSayisi];
                Marshal.Copy(srcData.Scan0, src, 0, byteSayisi);

                for (int y = 0; y < h; y++)
                {
                    int satir = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = satir + x * 3;
                        byte b0 = src[idx];
                        byte g0 = src[idx + 1];
                        byte r0 = src[idx + 2];

                        // YÖNTEM A: 6 Sınır Değeriyle Bağımsız Kanal Germe
                        dst1[idx] = GermeUygula(b0, bMin, bMax);
                        dst1[idx + 1] = GermeUygula(g0, gMin, gMax);
                        dst1[idx + 2] = GermeUygula(r0, rMin, rMax);

                        // YÖNTEM B: Ders Notu Formülü F = (259 * (C + 255)) / (255 * (259 - C))
                        dst2[idx] = (byte)Math.Clamp((int)((F_KontrastFaktoru * (b0 - 128)) + 128), 0, 255);
                        dst2[idx + 1] = (byte)Math.Clamp((int)((F_KontrastFaktoru * (g0 - 128)) + 128), 0, 255);
                        dst2[idx + 2] = (byte)Math.Clamp((int)((F_KontrastFaktoru * (r0 - 128)) + 128), 0, 255);
                    }
                }

                Marshal.Copy(dst1, 0, dst1Data.Scan0, byteSayisi);
                Marshal.Copy(dst2, 0, dst2Data.Scan0, byteSayisi);
            }
            finally
            {
                orijinalBmp.UnlockBits(srcData);
                sonuc1.UnlockBits(dst1Data);
                sonuc2.UnlockBits(dst2Data);
            }

            picSonuc1.Image?.Dispose();
            picSonuc1.Image = sonuc1;
            picSonuc2.Image?.Dispose();
            picSonuc2.Image = sonuc2;

            rozetSonuc1.MetinGuncelle("R/G/B Gerildi");
            rozetSonuc2.MetinGuncelle($"C={C_KontrastSeviyesi:0}, F={F_KontrastFaktoru:0.00}");
            lblAnaliz.Text = $"Uygulandı • R:[{rMin}-{rMax}], G:[{gMin}-{gMax}], B:[{bMin}-{bMax}] • C = {C_KontrastSeviyesi:0} (F = {F_KontrastFaktoru:0.00})";

            if (txtYorum != null)
            {
                txtYorum.Text = "KARŞILAŞTIRMA VE YORUM:\r\n\r\n" +
                    "1. Histogram Sınırları ile Ayrı Kanal Germe (a Şıkkı):\r\n" +
                    "Histogram üzerinden R, G ve B renklerinin yığıldığı gerçek sınırlar seçilerek uygulandığında resim detayları daha iyi korunur. Fakat üç kanal birbirinden bağımsız oranlarda gerdirildiğinde pikseller arasındaki orijinal renk dengesi bozulabilir ve hafif renk sapmaları (renk tonu kayması) gözlemlenebilir.\r\n\r\n" +
                    "2. Hazır Formül Kullanımı (b Şıkkı - Slayt Formülü):\r\n" +
                    "Bu yöntemde temel mantık 128 değerinin üzerindeki renkleri yukarı 255'e, altındaki renkleri 0'a doğru ötelemektir. F katsayısı öteleme miktarını belirler. Pratik bir yöntemdir fakat renk değerleri 0'ın altına veya 255'in üzerine taştığında sınırlarda kırpma (clipping) yapıldığı için aşırı kontrast durumunda siyah ve beyaz alanlar belirgin şekilde artar ve resim doğallığını kaybedebilir.\r\n\r\n" +
                    "Sonuç olarak: Histogram yöntemi hangi sınırların nereye çekileceğini görerek karar vermeyi sağladığı için kontrollü kontrastta daha başarılı sonuç verir; formül yöntemi ise hızlı ve pratik uygulamalar için uygundur.";
            }
        }

        private byte GermeUygula(byte val, int min, int max)
        {
            if (val <= min) return 0;
            if (val >= max) return 255;
            return (byte)(((float)(val - min) / (max - min)) * 255f);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            orijinalBmp?.Dispose();
            base.OnFormClosed(e);
        }
    }
}