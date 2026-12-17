using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    // Hafta 10 - Ödev 2: 0 ve 5 numaralı bit görüntülerini toplama/çıkarma.
    // Slayt 34-35: Convert.ToString(..., 2).PadLeft(8, '0') ve soldan bit seçme.
    public class Hafta10Odev2 : Form
    {
        private PictureBox picGiris, picBit0, picBit5, picToplam, picFark, picMutlak;
        private ComboBox cmbYon;
        private CheckBox chkGri, chkGorunur;
        private Label lblDurum, lblPiksel, lblAgirlik;
        private Bitmap? kaynak;
        private Point secilenPiksel;
        private bool hazir;

        public Hafta10Odev2()
        {
            Text = "Hafta 10 - Ödev 2 | Bit Dilimleme ve Aritmetik İşlemler";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            hazir = true;
            OrnekYukle();
            FormClosed += (s, e) =>
            {
                kaynak?.Dispose();
                foreach (PictureBox p in new[] { picGiris, picBit0, picBit5, picToplam, picFark, picMutlak })
                    ResimAta(p, null);
                if (e.CloseReason == CloseReason.UserClosing)
                    Application.Exit();
            };
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Bit 0 ve Bit 5 • Toplama ve Çıkarma",
                "< Ödev 1", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta10Odev1()),
                "Ödev 3 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta10Odev3()),
                  haftaRozetMetni: "HAFTA 10 • ÖDEV 2");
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
            CheckBox Kutu(string metin, bool secili)
            {
                var kutu = new CheckBox
                {
                    Text = metin, Checked = secili,
                    Location = new Point(16, y), Size = new Size(260, 25),
                    Font = new Font("Segoe UI", 9f),
                    ForeColor = FormGezintiYardimcisi.KoyuYazi
                };
                sag.Controls.Add(kutu);
                y += 30;
                kutu.CheckedChanged += (s, e) => Hesapla();
                return kutu;
            }

            Baslik("GÖRÜNTÜ KAYNAĞI");
            Buton("Resim Seç", true, ResimSec);
            Buton("Örnek Görüntüyü Yükle", false, OrnekYukle);
            Buton("Toplamı Kaydet (PNG)", false, () => Kaydet(picToplam, "bit0_artı_bit5.png"));
            Buton("Çıkarmayı Kaydet (PNG)", false, () => Kaydet(picFark, "bit0_eksi_bit5.png"));
            y += 6;
            Baslik("BİT DİLİMLEME AYARLARI");
            cmbYon = new ComboBox
            {
                Location = new Point(16, y), Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f)
            };
            cmbYon.Items.AddRange(new object[] { "Soldan 0 (hocanın slaytı)", "Sağdan 0 (LSB)" });
            cmbYon.SelectedIndex = 0;
            cmbYon.SelectedIndexChanged += (s, e) => Hesapla();
            sag.Controls.Add(cmbYon);
            y += 33;
            lblAgirlik = new Label
            {
                Text = "Ağırlıklar: 128 ve 4", Location = new Point(16, y), Size = new Size(260, 20),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };
            sag.Controls.Add(lblAgirlik);
            y += 26;
            chkGri = Kutu("Gri ton üzerinden işle", true);
            chkGorunur = Kutu("Bit dilimlerini 0/255 göster", true);
            y += 5;

            Baslik("PİKSEL ANALİZİ");
            var kart = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y), new Size(260, 220), out lblPiksel);
            lblPiksel.Text = "İlk görüntüden bir piksel seçin.";
            sag.Controls.Add(kart);
            y += 230;

            var bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y), new Size(260, 118), out Label aciklama);
            aciklama.Text = "Bit dilimleri AND maskesiyle alınır.\n" +
                            "Toplama ve çıkarma gerçek bit ağırlıkları ile hesaplanır.\n" +
                            "0/255 seçeneği yalnızca bit dilimi önizlemesini değiştirir.";
            sag.Controls.Add(bilgi);

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 3, RowCount = 3,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };
            for (int i = 0; i < 3; i++) tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            picGiris = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 0, "1. Giriş Görüntüsü");
            picBit0 = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Bit 0");
            picBit5 = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 2, 0, "3. Bit 5");
            picToplam = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "4. Bit 0 + Bit 5");
            picFark = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "5. Bit 0 − Bit 5 (0 sınırı)");
            picMutlak = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 2, 1, "6. Mutlak Fark");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur("Resim seçin.", out lblDurum, "ÖDEV 2");
            tablo.Controls.Add(analiz, 0, 2);
            tablo.SetColumnSpan(analiz, 3);
            Controls.Add(tablo);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, ust, sag, tablo);

            picGiris.Cursor = Cursors.Cross;
            picGiris.MouseClick += PikselSec;
            foreach (PictureBox kutu in new[] { picBit0, picBit5, picToplam, picFark, picMutlak })
                kutu.DoubleClick += (s, e) => BuyukGoster(kutu);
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
            secilenPiksel = new Point(kaynak.Width / 2, kaynak.Height / 2);
            Hesapla();
        }

        private void OrnekYukle()
        {
            using Bitmap? im = BitmapYardimcisi.OrnekGorselYukle("manzara_arkaplan.jpg");
            if (im == null)
            {
                lblDurum.Text = "Örnek bulunamadı. Resim Seç düğmesini kullanın.";
                return;
            }
            KaynakAta(BitmapYardimcisi.BoyutSinirla(im, 720));
        }

        private void ResimSec()
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec("Bit Dilimleme için Resim Seç");
            if (yol == null) return;
            try
            {
                using Bitmap im = new Bitmap(yol);
                KaynakAta(BitmapYardimcisi.BoyutSinirla(im, 720));
            }
            catch (Exception ex) { MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi"); }
        }

        private static int Gri(Color c) => (c.R + c.G + c.B) / 3;

        // Hocanın kodunda metnin solundaki karakter 0. indextir (128).
        // Standart bit sıra numarası sağdan başlar (1).
        private int Maske(int bit) => 1 << (cmbYon.SelectedIndex == 0 ? 7 - bit : bit);

        private static int Dilim(int deger, int maske) => deger & maske;

        private int Gorunur(int deger) => chkGorunur.Checked && deger > 0 ? 255 : deger;

        private Color KanalRengi(Color c, int m, bool gorunur)
        {
            int r = Dilim(c.R, m), g = Dilim(c.G, m), b = Dilim(c.B, m);
            return Color.FromArgb(gorunur ? Gorunur(r) : r, gorunur ? Gorunur(g) : g, gorunur ? Gorunur(b) : b);
        }

        private void Hesapla()
        {
            if (!hazir || kaynak == null) return;
            var saat = Stopwatch.StartNew();
            int w = kaynak.Width, h = kaynak.Height;
            int m0 = Maske(0), m5 = Maske(5);
            lblAgirlik.Text = $"Bit 0 ağırlığı: {m0} | Bit 5: {m5}";
            var giris = new Bitmap(w, h);
            var bit0 = new Bitmap(w, h);
            var bit5 = new Bitmap(w, h);
            var toplam = new Bitmap(w, h);
            var fark = new Bitmap(w, h);
            var mutlak = new Bitmap(w, h);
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

                // Gerçek bit değerleri: AND ile diğer yedi bit sıfırlanır.
                Color a = KanalRengi(c, m0, false);
                Color b = KanalRengi(c, m5, false);
                bit0.SetPixel(x, y, KanalRengi(c, m0, true));
                bit5.SetPixel(x, y, KanalRengi(c, m5, true));
                toplam.SetPixel(x, y, Color.FromArgb(
                    Math.Clamp(a.R + b.R, 0, 255), Math.Clamp(a.G + b.G, 0, 255), Math.Clamp(a.B + b.B, 0, 255)));
                fark.SetPixel(x, y, Color.FromArgb(
                    Math.Max(0, a.R - b.R), Math.Max(0, a.G - b.G), Math.Max(0, a.B - b.B)));
                mutlak.SetPixel(x, y, Color.FromArgb(
                    Math.Abs(a.R - b.R), Math.Abs(a.G - b.G), Math.Abs(a.B - b.B)));
            }
            ResimAta(picGiris, giris);
            ResimAta(picBit0, bit0);
            ResimAta(picBit5, bit5);
            ResimAta(picToplam, toplam);
            ResimAta(picFark, fark);
            ResimAta(picMutlak, mutlak);
            lblDurum.Text = $"AND maskeleri: {m0}, {m5} | Toplam aralığı: 0–{m0 + m5} | İşlem: {saat.ElapsedMilliseconds} ms";
            PikselBilgisi();
        }

        private void PikselSec(object? s, MouseEventArgs e)
        {
            if (kaynak == null) return;
            float oran = Math.Min(picGiris.ClientSize.Width / (float)kaynak.Width,
                                  picGiris.ClientSize.Height / (float)kaynak.Height);
            if (oran <= 0) return;
            float w = kaynak.Width * oran, h = kaynak.Height * oran;
            float dx = (picGiris.ClientSize.Width - w) / 2, dy = (picGiris.ClientSize.Height - h) / 2;
            if (e.X < dx || e.X >= dx + w || e.Y < dy || e.Y >= dy + h) return;
            secilenPiksel = new Point(Math.Clamp((int)((e.X - dx) / oran), 0, kaynak.Width - 1),
                                     Math.Clamp((int)((e.Y - dy) / oran), 0, kaynak.Height - 1));
            PikselBilgisi();
        }

        private void PikselBilgisi()
        {
            if (kaynak == null) return;
            Color c = kaynak.GetPixel(secilenPiksel.X, secilenPiksel.Y);
            int v = chkGri.Checked ? Gri(c) : c.R;
            int m0 = Maske(0), m5 = Maske(5), a = Dilim(v, m0), b = Dilim(v, m5);
            lblPiksel.Text = $"Piksel ({secilenPiksel.X}, {secilenPiksel.Y})\n" +
                $"{(chkGri.Checked ? "Gri" : "R kanalı")}: {v} = {Convert.ToString(v, 2).PadLeft(8, '0')}\n\n" +
                $"Bit 0: {v} AND {m0} = {a}\n" +
                $"Bit 5: {v} AND {m5} = {b}\n\n" +
                $"Toplam: {a} + {b} = {a + b}\n" +
                $"Fark: {a} − {b} = {a - b}\n" +
                $"0 sınırı: {Math.Max(0, a - b)}\n" +
                $"Mutlak fark: {Math.Abs(a - b)}";
        }

        private void BuyukGoster(PictureBox kutu)
        {
            if (kutu.Image == null) return;
            using var form = new Form { Text = "Görüntü Önizleme", WindowState = FormWindowState.Maximized };
            using var kopya = new Bitmap(kutu.Image);
            var pic = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = kopya };
            form.Controls.Add(pic);
            form.ShowDialog(this);
            pic.Image = null;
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
