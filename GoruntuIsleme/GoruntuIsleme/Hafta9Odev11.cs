using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    // Hafta 9 - Ödev 11: İki görüntünün çıkarılmasıyla cam yansımasını kaldırma.
    public class Hafta9Odev11 : Form
    {
        private PictureBox picKapali, picAcik, picFark, picSonuc;
        private Label lblDurum, lblBolge;
        private ModernSurgu trkGuc, trkKenar;
        private Bitmap? kapali, acik;
        private Rectangle camBolgesi = Rectangle.Empty;
        private bool surukleniyor, simulasyon;
        private Point baslangic;

        public Hafta9Odev11()
        {
            Text = "Hafta 9 - Ödev 11 | Cam Yansımasını Kaldırma";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            OrnekYukle();
            FormClosed += (s, e) =>
            {
                kapali?.Dispose();
                acik?.Dispose();
                ResimAta(picKapali, null);
                ResimAta(picAcik, null);
                ResimAta(picFark, null);
                ResimAta(picSonuc, null);
                if (e.CloseReason == CloseReason.UserClosing)
                    Application.Exit();
            };
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Cam Yansımasını Kaldırma",
                "< Ödev 10", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev10()),
                "Ödev 12 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta9Odev12()),
                  haftaRozetMetni: "HAFTA 9 • ÖDEV 11");
            Panel sag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 305);
            int y = 14;
            void Baslik(string metin)
            {
                sag.Controls.Add(new Label
                {
                    Text = metin, Location = new Point(16, y), Size = new Size(260, 19),
                    Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
                });
                y += 23;
            }
            void Buton(string metin, bool birincil, Action eylem)
            {
                var b = FormGezintiYardimcisi.ModernButonOlustur(metin, birincil, 260, 32);
                b.Location = new Point(16, y);
                b.Click += (s, e) => eylem();
                sag.Controls.Add(b);
                y += 38;
            }
            ModernSurgu Surgu(string ad, int min, int max, int deger, string birim)
            {
                var l = new Label
                {
                    Text = $"{ad}: {deger}{birim}", Location = new Point(16, y), Size = new Size(260, 20),
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuYazi
                };
                sag.Controls.Add(l);
                y += 22;
                var t = new ModernSurgu
                {
                    Location = new Point(16, y), Width = 260,
                    Minimum = min, Maximum = max, Value = deger
                };
                t.ValueChanged += (s, e) => l.Text = $"{ad}: {t.Value}{birim}";
                sag.Controls.Add(t);
                y += 30;
                return t;
            }

            Baslik("GÖRÜNTÜ KAYNAKLARI");
            Buton("Işık Kapalı Resmi Seç", true, () => DosyaSec(false));
            Buton("Işık Açık Resmi Seç", false, () => DosyaSec(true));
            Buton("Deney Simülasyonunu Yükle", false, OrnekYukle);
            Buton("Sonucu PNG Olarak Kaydet", false, SonucuKaydet);
            y += 8;

            Baslik("CAM BÖLGESİ");
            lblBolge = new Label
            {
                Text = "2. görüntüde camı fareyle seçin.",
                Location = new Point(16, y), Size = new Size(260, 44),
                Font = new Font("Segoe UI", 9f), ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            sag.Controls.Add(lblBolge);
            y += 47;
            Buton("Cam Seçimini Temizle", false, () =>
            {
                camBolgesi = Rectangle.Empty;
                BolgeEtiketi();
                Hesapla();
            });
            y += 4;
            Baslik("YANSIMA DÜZELTME");
            trkGuc = Surgu("Yansıma giderme gücü", 0, 100, 100, "%");
            trkKenar = Surgu("Kenar yumuşatma", 0, 30, 0, " px");
            Buton("Düzeltmeyi Uygula", true, Hesapla);

            ModernKartPanel bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y + 4), new Size(260, 170), out Label aciklama);
            aciklama.Text = "Kamerayı sabitleyin. Aynı sahneyi ışık kapalı ve açık olarak çekin.\n" +
                            "2. görüntü üzerinde yalnızca cam alanını fareyle seçin.\n\n" +
                            "D = I_açık − I_kapalı\n" +
                            "Q = I_açık − α·M·D\n" +
                            "Cam dışında M = 0, cam içinde M = 1.";
            sag.Controls.Add(bilgi);

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(12),
                ColumnCount = 2, RowCount = 3,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            picKapali = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 0, "1. Işık Kapalı (Yansımasız)");
            picAcik = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Işık Açık (Camı Seçin)");
            picFark = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "3. Mutlak Fark Görüntüsü");
            picSonuc = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "4. Düzeltilmiş Görüntü");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur("İki görüntü yükleyin.", out lblDurum, "ÖDEV 11");
            tablo.Controls.Add(analiz, 0, 2);
            tablo.SetColumnSpan(analiz, 2);
            Controls.Add(tablo);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, ust, sag, tablo);

            picAcik.Cursor = Cursors.Cross;
            picAcik.Paint += CamCiz;
            picAcik.MouseDown += CamSecBasla;
            picAcik.MouseMove += CamSecGuncelle;
            picAcik.MouseUp += CamSecBitir;
        }

        private static void ResimAta(PictureBox kutu, Bitmap? yeni)
        {
            Image? eski = kutu.Image;
            kutu.Image = yeni;
            eski?.Dispose();
        }
        private static void KaynakAta(ref Bitmap? kaynak, Bitmap? yeni)
        {
            kaynak?.Dispose();
            kaynak = yeni;
        }

        // İki eşleşen yapay sahne, deney mantığını görselleştirmek için.
        private static Bitmap DeneySahnesi(bool isikAcik)
        {
            const int w = 640, h = 400;
            var im = new Bitmap(w, h);
            using var g = Graphics.FromImage(im);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(isikAcik ? Color.FromArgb(199, 185, 164) : Color.FromArgb(35, 36, 45));

            using var duvar = new LinearGradientBrush(new Rectangle(0, 0, w, h),
                isikAcik ? Color.FromArgb(225, 215, 199) : Color.FromArgb(43, 47, 57),
                isikAcik ? Color.FromArgb(139, 116, 94) : Color.FromArgb(22, 24, 35), 90f);
            g.FillRectangle(duvar, 0, 0, w, h);
            Rectangle cam = new Rectangle(140, 50, 360, 265);
            using var cerceve = new SolidBrush(isikAcik ? Color.FromArgb(242, 238, 225) : Color.FromArgb(50, 52, 64));
            g.FillRectangle(cerceve, cam.X - 10, cam.Y - 10, cam.Width + 20, cam.Height + 20);
            using var gok = new LinearGradientBrush(cam, Color.FromArgb(11, 25, 61), Color.FromArgb(44, 68, 101), 90f);
            g.FillRectangle(gok, cam);

            // Gece manzarası: her iki görüntüde aynı pikseller.
            g.FillEllipse(Brushes.GhostWhite, 429, 78, 39, 39);
            using var bina1 = new SolidBrush(Color.FromArgb(23, 33, 49));
            using var bina2 = new SolidBrush(Color.FromArgb(32, 41, 57));
            using var pencere = new SolidBrush(Color.FromArgb(241, 192, 94));
            int[] boylar = { 90, 145, 112, 157, 103, 134 };
            for (int i = 0; i < boylar.Length; i++)
            {
                int bx = cam.X + i * 60, by = cam.Bottom - boylar[i];
                g.FillRectangle(i % 2 == 0 ? bina1 : bina2, bx, by, 58, boylar[i]);
                for (int row = by + 12; row < cam.Bottom - 10; row += 20)
                for (int col = bx + 11; col < bx + 49; col += 18)
                    if ((row + col + i) % 3 != 0)
                        g.FillRectangle(pencere, col, row, 7, 10);
            }

            // Işık açıksa cam yüzeyindeki odanın saydam yansıması.
            if (isikAcik)
            {
                GraphicsState state = g.Save();
                g.SetClip(cam);
                using var yansima = new SolidBrush(Color.FromArgb(70, 248, 217, 170));
                g.FillRectangle(yansima, cam);
                using var lamba = new SolidBrush(Color.FromArgb(155, 255, 243, 205));
                g.FillEllipse(lamba, 230, 82, 125, 70);
                using var lambaGovde = new Pen(Color.FromArgb(100, 250, 215, 173), 10);
                g.DrawLine(lambaGovde, 293, 150, 293, 260);
                using var koltuk = new SolidBrush(Color.FromArgb(95, 192, 120, 95));
                g.FillRectangle(koltuk, 185, 222, 235, 75);
                g.Restore(state);
            }

            // Cam çevresindeki gerçek iç mekân, yalnızca ışık açık çekimde aydınlık.
            using var raf = new SolidBrush(isikAcik ? Color.FromArgb(104, 77, 58) : Color.FromArgb(25, 26, 36));
            g.FillRectangle(raf, 0, 349, 640, 51);
            using var saksı = new SolidBrush(isikAcik ? Color.FromArgb(161, 86, 64) : Color.FromArgb(32, 28, 33));
            g.FillRectangle(saksı, 545, 285, 44, 64);
            using var yaprak = new SolidBrush(isikAcik ? Color.FromArgb(57, 122, 71) : Color.FromArgb(20, 35, 31));
            g.FillEllipse(yaprak, 518, 230, 52, 60);
            g.FillEllipse(yaprak, 570, 216, 44, 74);
            return im;
        }

        private void OrnekYukle()
        {
            simulasyon = true;
            KaynakAta(ref kapali, DeneySahnesi(false));
            KaynakAta(ref acik, DeneySahnesi(true));
            camBolgesi = new Rectangle(140, 50, 360, 265);
            trkGuc.Value = 100;
            trkKenar.Value = 0;
            ResimAta(picKapali, (Bitmap)kapali!.Clone());
            ResimAta(picAcik, (Bitmap)acik!.Clone());
            BolgeEtiketi();
            Hesapla();
        }

        private void DosyaSec(bool isikAcik)
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec(isikAcik ? "Işık Açık Fotoğraf" : "Işık Kapalı Fotoğraf");
            if (yol == null) return;
            try
            {
                using Bitmap ham = new Bitmap(yol);
                Bitmap yeni = BitmapYardimcisi.BoyutSinirla(ham, 1000);
                if (simulasyon)
                {
                    KaynakAta(ref kapali, null);
                    KaynakAta(ref acik, null);
                    ResimAta(picKapali, null);
                    ResimAta(picAcik, null);
                }
                simulasyon = false;
                if (isikAcik)
                {
                    KaynakAta(ref acik, yeni);
                    ResimAta(picAcik, (Bitmap)yeni.Clone());
                    camBolgesi = Rectangle.Empty;
                }
                else
                {
                    KaynakAta(ref kapali, yeni);
                    ResimAta(picKapali, (Bitmap)yeni.Clone());
                }
                BolgeEtiketi();
                Hesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi");
            }
        }

        private RectangleF ResminEkranKonumu()
        {
            if (acik == null || picAcik.ClientSize.Width == 0 || picAcik.ClientSize.Height == 0)
                return RectangleF.Empty;
            float oran = Math.Min(picAcik.ClientSize.Width / (float)acik.Width,
                                  picAcik.ClientSize.Height / (float)acik.Height);
            float w = acik.Width * oran, h = acik.Height * oran;
            return new RectangleF((picAcik.ClientSize.Width - w) / 2f,
                                  (picAcik.ClientSize.Height - h) / 2f, w, h);
        }

        private Point PikseleDonustur(Point p)
        {
            RectangleF r = ResminEkranKonumu();
            if (acik == null || r.IsEmpty) return Point.Empty;
            return new Point(
                Math.Clamp((int)Math.Round((p.X - r.X) / r.Width * acik.Width), 0, acik.Width),
                Math.Clamp((int)Math.Round((p.Y - r.Y) / r.Height * acik.Height), 0, acik.Height));
        }

        private void CamSecBasla(object? s, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || acik == null || !ResminEkranKonumu().Contains(e.X, e.Y))
                return;
            baslangic = PikseleDonustur(e.Location);
            surukleniyor = true;
            picAcik.Capture = true;
            camBolgesi = Rectangle.Empty;
            picAcik.Invalidate();
        }

        private void CamSecGuncelle(object? s, MouseEventArgs e)
        {
            if (!surukleniyor) return;
            Point p = PikseleDonustur(e.Location);
            camBolgesi = Rectangle.FromLTRB(Math.Min(baslangic.X, p.X), Math.Min(baslangic.Y, p.Y),
                                           Math.Max(baslangic.X, p.X), Math.Max(baslangic.Y, p.Y));
            picAcik.Invalidate();
        }

        private void CamSecBitir(object? s, MouseEventArgs e)
        {
            if (!surukleniyor) return;
            CamSecGuncelle(s, e);
            surukleniyor = false;
            picAcik.Capture = false;
            if (camBolgesi.Width < 3 || camBolgesi.Height < 3) camBolgesi = Rectangle.Empty;
            BolgeEtiketi();
            Hesapla();
        }

        private void BolgeEtiketi()
        {
            lblBolge.Text = camBolgesi.IsEmpty ? "2. görüntüde camı fareyle seçin." :
                $"Cam: X={camBolgesi.X}, Y={camBolgesi.Y}\n{camBolgesi.Width} × {camBolgesi.Height} piksel";
            picAcik.Invalidate();
        }

        private void CamCiz(object? s, PaintEventArgs e)
        {
            if (acik == null || camBolgesi.IsEmpty) return;
            RectangleF r = ResminEkranKonumu();
            if (r.IsEmpty) return;
            float sx = r.Width / acik.Width, sy = r.Height / acik.Height;
            using var p = new Pen(Color.FromArgb(19, 220, 168), 2);
            e.Graphics.DrawRectangle(p, r.X + camBolgesi.X * sx, r.Y + camBolgesi.Y * sy,
                camBolgesi.Width * sx, camBolgesi.Height * sy);
        }

        private static int KanalDuzelt(int a, int k, double alfa)
        {
            // İşaretli çıkarma korunur; farkı mutlak alıp geri çıkarmak hatalı olur.
            int fark = a - k;
            return Math.Clamp((int)Math.Round(a - alfa * fark), 0, 255);
        }

        private void Hesapla()
        {
            if (kapali == null || acik == null || kapali.Size != acik.Size)
            {
                ResimAta(picFark, null);
                ResimAta(picSonuc, null);
                lblDurum.Text = "Aynı boyut ve hizalamadaki iki sahne fotoğrafını seçin.";
                return;
            }
            var saat = Stopwatch.StartNew();
            int w = acik.Width, h = acik.Height;
            var fark = new Bitmap(w, h);
            var sonuc = new Bitmap(w, h);
            double guc = trkGuc.Value / 100.0;
            int yumusak = trkKenar.Value;

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color A = acik.GetPixel(x, y);
                Color K = kapali.GetPixel(x, y);
                fark.SetPixel(x, y, Color.FromArgb(Math.Abs(A.R - K.R),
                    Math.Abs(A.G - K.G), Math.Abs(A.B - K.B)));

                double alfa = 0;
                if (camBolgesi.Contains(x, y))
                {
                    // İstenirse seçili bölgenin içinde kenara doğru yumuşak geçiş.
                    int uzaklik = Math.Min(Math.Min(x - camBolgesi.Left, camBolgesi.Right - 1 - x),
                                           Math.Min(y - camBolgesi.Top, camBolgesi.Bottom - 1 - y));
                    double M = yumusak == 0 ? 1 : Math.Clamp((uzaklik + 1) / (double)yumusak, 0, 1);
                    alfa = guc * M;
                }
                sonuc.SetPixel(x, y, Color.FromArgb(KanalDuzelt(A.R, K.R, alfa),
                    KanalDuzelt(A.G, K.G, alfa), KanalDuzelt(A.B, K.B, alfa)));
            }
            ResimAta(picFark, fark);
            ResimAta(picSonuc, sonuc);
            lblDurum.Text = camBolgesi.IsEmpty ? "2. görüntüde cam alanını fareyle işaretleyin." :
                $"Giderme: %{trkGuc.Value} | Cam: {camBolgesi.Width}×{camBolgesi.Height} px | {saat.ElapsedMilliseconds} ms";
        }

        private void SonucuKaydet()
        {
            if (picSonuc.Image == null) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "PNG Görüntüsü|*.png", FileName = "hafta9_odev11.png",
                DefaultExt = "png", AddExtension = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                picSonuc.Image.Save(dlg.FileName, ImageFormat.Png);
                lblDurum.Text = "Düzeltilmiş görüntü kaydedildi.";
            }
            catch (Exception ex) { MessageBox.Show("Kayıt hatası: " + ex.Message, "Bilgi"); }
        }
    }
}
