using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    // Hafta 10 - Ödev 3: 0. biti göstermeden diğer yedi biti koruma.
    // Bit maskesi: NOT(1 << bit) AND 255. Sonuç = giriş AND maske.
    public class Hafta10Odev3 : Form
    {
        private PictureBox picGiris, picBit0, picDiger, picBirlesim;
        private Label lblDurum, lblMaske, lblPiksel;
        private ComboBox cmbYon;
        private CheckBox chkGri, chkGorunur;
        private Bitmap? kaynak;
        private Point secilen;
        private bool hazir;

        public Hafta10Odev3()
        {
            Text = "Hafta 10 - Ödev 3 | 0. Biti Sıfırlama";
            FormGezintiYardimcisi.FormuHazirla(this);
            ArayuzuOlustur();
            hazir = true;
            OrnekYukle();
            FormClosed += (s, e) =>
            {
                kaynak?.Dispose();
                foreach (PictureBox p in new[] { picGiris, picBit0, picDiger, picBirlesim })
                    ResimAta(p, null);
                if (e.CloseReason == CloseReason.UserClosing)
                    Application.Exit();
            };
        }

        private void ArayuzuOlustur()
        {
            Panel ust = FormGezintiYardimcisi.UstBarOlustur(
                this, "Bit 0'ı Sıfırla • Diğer 7 Biti Koru",
                "< Ödev 2", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta10Odev2()),
                "Ödev 4 >", () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta10Odev4()),
                 haftaRozetMetni: "HAFTA 10 • ÖDEV 3");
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
                var k = new CheckBox
                {
                    Text = metin, Checked = secili, Location = new Point(16, y),
                    Size = new Size(260, 25), Font = new Font("Segoe UI", 9f),
                    ForeColor = FormGezintiYardimcisi.KoyuYazi
                };
                sag.Controls.Add(k);
                y += 30;
                k.CheckedChanged += (s, e) => Hesapla();
                return k;
            }

            Baslik("GÖRÜNTÜ KAYNAĞI");
            Buton("Resim Seç", true, ResimSec);
            Buton("Örnek Görüntüyü Yükle", false, OrnekYukle);
            Buton("Sonucu PNG Olarak Kaydet", false, SonucuKaydet);
            y += 6;
            Baslik("BİT NUMARALANDIRMA");
            cmbYon = new ComboBox
            {
                Location = new Point(16, y), Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f)
            };
            cmbYon.Items.AddRange(new object[] { "Soldan 0 (hocanın slaytı)", "Sağdan 0 (LSB)" });
            cmbYon.SelectedIndex = 0;
            cmbYon.SelectedIndexChanged += (s, e) => Hesapla();
            sag.Controls.Add(cmbYon);
            y += 34;
            lblMaske = new Label
            {
                Text = "AND maskesi: 01111111", Location = new Point(16, y), Size = new Size(260, 22),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };
            sag.Controls.Add(lblMaske);
            y += 27;
            chkGri = Kutu("Gri ton üzerinden işle", true);
            chkGorunur = Kutu("Yalnız bit 0 önizlemesini 0/255 göster", true);
            y += 5;
            Baslik("PİKSEL ANALİZİ");
            ModernKartPanel kart = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y), new Size(260, 220), out lblPiksel);
            lblPiksel.Text = "Giriş görüntüsünden piksel seçin.";
            sag.Controls.Add(kart);
            y += 230;
            var bilgi = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                new Point(16, y), new Size(260, 128), out Label aciklama);
            aciklama.Text = "M = NOT(bit0 ağırlığı) AND 255.\n" +
                            "Q = I AND M.\n" +
                            "Böylece yalnız bit 0 sıfırlanır.\n" +
                            "Q OR (I AND bit0 maskesi) ile giriş tekrar elde edilir.";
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
            picBit0 = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 0, "2. Yalnız Bit 0");
            picDiger = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 0, 1, "3. Bit 0 Hariç Diğer 7 Bit");
            picBirlesim = FormGezintiYardimcisi.KartliPictureBoxOlustur(tablo, 1, 1, "4. OR ile Yeniden Birleştirme");
            var analiz = FormGezintiYardimcisi.AltAnalizSeridiOlustur("Görüntü seçin.", out lblDurum, "ÖDEV 3");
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
                lblDurum.Text = "Örnek resim yok. Resim Seç düğmesini kullanın.";
                return;
            }
            KaynakAta(BitmapYardimcisi.BoyutSinirla(im, 720));
        }

        private void ResimSec()
        {
            string? yol = FormGezintiYardimcisi.ResimDosyasiSec("Bit İşlemi için Görüntü Seç");
            if (yol == null) return;
            try
            {
                using Bitmap im = new Bitmap(yol);
                KaynakAta(BitmapYardimcisi.BoyutSinirla(im, 720));
            }
            catch (Exception ex) { MessageBox.Show("Resim açılamadı: " + ex.Message, "Bilgi"); }
        }

        private int Bit0 => cmbYon.SelectedIndex == 0 ? 128 : 1;
        private static string Ikili(int v) => Convert.ToString(v, 2).PadLeft(8, '0');
        private int Goster(int v) => chkGorunur.Checked && v != 0 ? 255 : v;
        private static int Gri(Color c) => (c.R + c.G + c.B) / 3;

        private void Hesapla()
        {
            if (!hazir || kaynak == null) return;
            var saat = Stopwatch.StartNew();
            int w = kaynak.Width, h = kaynak.Height;
            int b0 = Bit0;
            int maske = (~b0) & 255;
            lblMaske.Text = $"AND maskesi: {Ikili(maske)} ({maske})";
            var giris = new Bitmap(w, h);
            var yalniz = new Bitmap(w, h);
            var diger = new Bitmap(w, h);
            var birlesim = new Bitmap(w, h);
            int degisen = 0, hata = 0;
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
                // A: yalnız 0. bit. Q: diğer 7 bit; 0. bit sıfır.
                int ar = c.R & b0, ag = c.G & b0, ab = c.B & b0;
                int qr = c.R & maske, qg = c.G & maske, qb = c.B & maske;
                yalniz.SetPixel(x, y, Color.FromArgb(Goster(ar), Goster(ag), Goster(ab)));
                diger.SetPixel(x, y, Color.FromArgb(qr, qg, qb));
                // OR ile, önizleme için yükseltilmiş değil ham bit değerleri kullanılır.
                int rr = qr | ar, rg = qg | ag, rb = qb | ab;
                birlesim.SetPixel(x, y, Color.FromArgb(rr, rg, rb));
                if (ar != 0 || ag != 0 || ab != 0) degisen++;
                if (rr != c.R || rg != c.G || rb != c.B) hata++;
            }
            ResimAta(picGiris, giris);
            ResimAta(picBit0, yalniz);
            ResimAta(picDiger, diger);
            ResimAta(picBirlesim, birlesim);
            lblDurum.Text = $"Sıfırlanan bit: {b0} | Değişen piksel: %{100.0 * degisen / (w * h):F1} | Birleştirme hatası: {hata} | {saat.ElapsedMilliseconds} ms";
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
            int a = v & Bit0, m = (~Bit0) & 255, q = v & m;
            lblPiksel.Text = $"Piksel ({secilen.X}, {secilen.Y})\n" +
                $"{(chkGri.Checked ? "Gri" : "R kanalı")}: {v} = {Ikili(v)}\n\n" +
                $"Bit 0: {Ikili(a)} ({a})\n" +
                $"AND maskesi: {Ikili(m)}\n" +
                $"Diğer 7 bit: {Ikili(q)} ({q})\n\n" +
                $"OR: {q} | {a} = {q | a}\n" +
                "Girişin geri elde edildiğini doğrulayın.";
        }

        private void SonucuKaydet()
        {
            if (picDiger.Image == null) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "PNG Görüntüsü|*.png", FileName = "hafta10_odev3.png",
                DefaultExt = "png", AddExtension = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try { picDiger.Image.Save(dlg.FileName, ImageFormat.Png); lblDurum.Text = "Sonuç kaydedildi."; }
            catch (Exception ex) { MessageBox.Show("Kayıt hatası: " + ex.Message, "Bilgi"); }
        }
    }
}
