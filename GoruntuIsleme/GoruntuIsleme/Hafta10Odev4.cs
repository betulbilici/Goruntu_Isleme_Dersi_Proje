using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    // Hafta 10 - Ödev 4: Bit kaydırma (Bit Shift).
    // Gerçek 8 bit sola/sağa kaydırma ve doyurma ile karşılaştırma.
    public class Hafta10Odev4 : Form
    {
        private PictureBox picGiris, picSol, picSag, picDoyurma;
        private ModernSurgu trkKaydir;
        private CheckBox chkGri;
        private Label lblDurum, lblAdim, lblPiksel;
        private Bitmap? kaynak;
        private Point secilen;
        private bool hazir;

        public Hafta10Odev4()
        {
            Text = "Hafta 10 - Ödev 4 | Bit Kaydırma (Bit Shift)";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            hazir = true;
            OrnekYukle();
            FormClosed += (s, e) =>
            {
                kaynak?.Dispose();
                foreach (PictureBox p in new[] { picGiris, picSol, picSag, picDoyurma })
                    ResimAta(p, null);
                if (e.CloseReason == CloseReason.UserClosing)
                    Application.Exit();
            };
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Bit Kaydırma (Bit Shift)",
                "< Ödev 3", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta10Odev3()),
                null, null, haftaRozetMetni: "HAFTA 10 • ÖDEV 4");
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

            Baslik("GÖRÜNTÜ KAYNAĞI");
            Buton("Resim Seç", true, ResimSec);
            Buton("Örnek Görüntüyü Yükle", false, OrnekYukle);
            Buton("Sola Kaydırmayı Kaydet", false, () => Kaydet(picSol, "bit_sola_kaydirma.png"));
            Buton("Sağa Kaydırmayı Kaydet", false, () => Kaydet(picSag, "bit_saga_kaydirma.png"));
            y += 8;

            Baslik("KAYDIRMA AYARI");
            lblAdim = new Label
            {
                Text = "Kaydırma miktarı: 1 bit", Location = new Point(16, y), Size = new Size(260, 22),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };
            sag.Controls.Add(lblAdim);
            y += 24;
            trkKaydir = new ModernSurgu
            {
                Location = new Point(16, y), Width = 260, Minimum = 0, Maximum = 7, Value = 1
            };
            trkKaydir.ValueChanged += (s, e) =>
            {
                lblAdim.Text = $"Kaydırma miktarı: {trkKaydir.Value} bit";
                Hesapla();
            };
            sag.Controls.Add(trkKaydir);
            y += 31;
            chkGri = new CheckBox
            {
                Text = "Gri ton üzerinden işle", Checked = true, Location = new Point(16, y),
                Size = new Size(260, 25), Font = new Font("Segoe UI", 9f),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            chkGri.CheckedChanged += (s, e) => Hesapla();
            sag.Controls.Add(chkGri);
            y += 35;

            Baslik("PİKSEL ANALİZİ");
            var kart = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y), new Size(260, 222), out lblPiksel);
            lblPiksel.Text = "Giriş görüntüsünde bir piksele tıklayın.";
            sag.Controls.Add(kart);
            y += 232;

            var bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y), new Size(260, 155), out Label aciklama);
            aciklama.Text = "Sağa: I >> n = floor(I / 2ⁿ).\n" +
                            "Sola 8 bit: (I << n) AND 255.\n" +
                            "Üst bitler atılır, düşük bitlere sıfır eklenir.\n" +
                            "Doyurma: min(255, I × 2ⁿ).\n" +
                            "Doyurma karşılaştırma içindir; gerçek bit kaydırma değildir.";
            sag.Controls.Add(bilgi);

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 3,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            picGiris = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 0, "1. Giriş Görüntüsü");
            picSol = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Sola Kaydırma (8 bit)");
            picSag = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "3. Sağa Kaydırma (8 bit)");
            picDoyurma = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "4. Doyurmalı Ölçekleme (Karşılaştırma)");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur("Resim seçin.", out lblDurum, "ÖDEV 4");
            tablo.Controls.Add(analiz, 0, 2);
            tablo.SetColumnSpan(analiz, 2);
            Controls.Add(tablo);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, ust, sag, tablo);

            picGiris.Cursor = Cursors.Cross;
            picGiris.MouseClick += PikselSec;
        }

        private static void ResimAta(PictureBox kutu, Bitmap? yeni)
        {
            Image? eski = kutu.Image;
            kutu.Image = yeni;
            eski?.Dispose();
        }

        private void KaynakAta(Bitmap yeni)
        {
            kaynak?.Dispose();
            kaynak = yeni;
            secilen = new Point(yeni.Width / 2, yeni.Height / 2);
            Hesapla();
        }

        private void OrnekYukle()
        {
            using Bitmap? im = BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");
            if (im == null)
            {
                lblDurum.Text = "Örnek görüntü yok. Resim Seç düğmesini kullanın.";
                return;
            }
            KaynakAta(BitmapYardimcisi.BoyutSinirla(im, 720));
        }

        private void ResimSec()
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec("Bit Kaydırma için Resim Seç");
            if (yol == null) return;
            try
            {
                using Bitmap im = new Bitmap(yol);
                KaynakAta(BitmapYardimcisi.BoyutSinirla(im, 720));
            }
            catch (Exception ex) { MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi"); }
        }

        private static int Gri(Color c) => (c.R + c.G + c.B) / 3;
        private static string Ikili(int v) => Convert.ToString(v, 2).PadLeft(8, '0');

        // C# int 32 bit olduğundan sola kaydırmada sadece düşük 8 biti koruyoruz.
        private static int Sola(int v, int n) => (v << n) & 255;
        private static int Saga(int v, int n) => v >> n;
        private static int Doyur(int v, int n) => Math.Min(255, v << n);

        private void Hesapla()
        {
            if (!hazir || kaynak == null) return;
            var sure = Stopwatch.StartNew();
            int w = kaynak.Width, h = kaynak.Height, n = trkKaydir.Value;
            var giris = new Bitmap(w, h);
            var sol = new Bitmap(w, h);
            var sag = new Bitmap(w, h);
            var doyurma = new Bitmap(w, h);
            int tasanPiksel = 0;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color c = kaynak.GetPixel(x, y);
                if (chkGri.Checked)
                {
                    int v = Gri(c);
                    c = Color.FromArgb(v, v, v);
                }
                giris.SetPixel(x, y, c);
                sol.SetPixel(x, y, Color.FromArgb(Sola(c.R, n), Sola(c.G, n), Sola(c.B, n)));
                sag.SetPixel(x, y, Color.FromArgb(Saga(c.R, n), Saga(c.G, n), Saga(c.B, n)));
                doyurma.SetPixel(x, y, Color.FromArgb(Doyur(c.R, n), Doyur(c.G, n), Doyur(c.B, n)));
                if ((c.R << n) > 255 || (c.G << n) > 255 || (c.B << n) > 255)
                    tasanPiksel++;
            }
            ResimAta(picGiris, giris);
            ResimAta(picSol, sol);
            ResimAta(picSag, sag);
            ResimAta(picDoyurma, doyurma);
            lblDurum.Text = $"Kaydırma: {n} bit | Çarpan/bölen: {1 << n} | Taşan piksel: %{100.0 * tasanPiksel / (w * h):F1} | {sure.ElapsedMilliseconds} ms";
            PikselBilgisi();
        }

        private void PikselSec(object? s, MouseEventArgs e)
        {
            if (kaynak == null) return;
            float oran = Math.Min(picGiris.ClientSize.Width / (float)kaynak.Width,
                                  picGiris.ClientSize.Height / (float)kaynak.Height);
            if (oran <= 0) return;
            float w = kaynak.Width * oran, h = kaynak.Height * oran;
            float dx = (picGiris.ClientSize.Width - w) / 2f, dy = (picGiris.ClientSize.Height - h) / 2f;
            if (e.X < dx || e.X >= dx + w || e.Y < dy || e.Y >= dy + h) return;
            secilen = new Point(Math.Clamp((int)((e.X - dx) / oran), 0, kaynak.Width - 1),
                                Math.Clamp((int)((e.Y - dy) / oran), 0, kaynak.Height - 1));
            PikselBilgisi();
        }

        private void PikselBilgisi()
        {
            if (kaynak == null) return;
            Color c = kaynak.GetPixel(secilen.X, secilen.Y);
            int v = chkGri.Checked ? Gri(c) : c.R;
            int n = trkKaydir.Value;
            lblPiksel.Text = $"Piksel ({secilen.X}, {secilen.Y})\n" +
                $"{(chkGri.Checked ? "Gri" : "R kanalı")}: {v} = {Ikili(v)}\n\n" +
                $"Sola {n}: {Ikili(Sola(v, n))} = {Sola(v, n)}\n" +
                $"Sağa {n}: {Ikili(Saga(v, n))} = {Saga(v, n)}\n\n" +
                $"Ham çarpım: {v} × {1 << n} = {v << n}\n" +
                $"Doyurma: {Doyur(v, n)}\n" +
                $"Atılan üst bit değeri: {(v << n) >> 8}";
        }

        private void Kaydet(PictureBox kutu, string ad)
        {
            if (kutu.Image == null) return;
            using var dlg = new SaveFileDialog { Filter = "PNG Görüntüsü|*.png", FileName = ad, DefaultExt = "png", AddExtension = true };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try { kutu.Image.Save(dlg.FileName, ImageFormat.Png); lblDurum.Text = "Görüntü kaydedildi."; }
            catch (Exception ex) { MessageBox.Show("Kayıt hatası: " + ex.Message, "Bilgi"); }
        }
    }
}
