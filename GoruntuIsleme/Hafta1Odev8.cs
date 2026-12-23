using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta1Odev8 : Form
    {
        private Bitmap? yuklenenBitmap;
        private bool varsayilanGoruntuKullaniliyor = true;
        private ModernHapRozet rozetDurum;
        private Label lblBilgi;
        private Label lblAnaliz;

        public Hafta1Odev8()
        {
            InitializeComponent();
            ModernArayuzuUygula();
            VarsayilanGoruntuyuYukle();
        }

        private void ModernArayuzuUygula()
        {
            // 1. Form Temel Ayarları (1250x750, Standart Kenarlık ve X ile Ana Menüye Dönüş)
            FormGezintiYardimcisi.FormuHazirla(this);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Text = "Hafta 1 - Ödev 8: Bit Derinliği ve Gri Seviye Çözünürlüğü (m = 8..1 bit)";

            // Designer'daki eski etiket, buton ve linkleri gizle
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
            label9.Visible = false;
            btnResimSec.Visible = false;
            btnUygula.Visible = false;
            lnkGeri.Visible = false;
            lnkAnaMenu.Visible = false;

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 1 - Ödev 8 | Bit Derinliği Azaltma (m = 8..1 bit, G = 256..2)",
                oncekiYazi: "< Ödev 7",
                oncekiTikla: () =>
                {
                    Form odev7 = Application.OpenForms["Hafta1Odev7"];
                    if (odev7 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev7);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev7());
                },
                sonrakiYazi: "Hafta 2 >",
                sonrakiTikla: () =>
                {
                    Form hafta2 = Application.OpenForms["Hafta2Odev1"];
                    if (hafta2 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, hafta2);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta2Odev1());
                }
            );

            // 3. Sağ Kontrol Paneli
            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 290);

            Label lblKontrolBaslik = new Label
            {
                Text = "Kuantizasyon Ayarları",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 18),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKontrolBaslik);

            // Resim Seç Butonu
            ModernHapButon btnModernResimSec = FormGezintiYardimcisi.ModernButonOlustur("📁 Resim Seç", true, 252, 40);
            btnModernResimSec.Location = new Point(18, 52);
            btnModernResimSec.Click += BtnResimSec_Click;
            pnlSag.Controls.Add(btnModernResimSec);

            // Renk Modu Etiketi ve Designer'daki cmbMod
            Label lblMod = new Label
            {
                Text = "İşlem Modu:",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 106),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblMod);

            cmbMod.Parent?.Controls.Remove(cmbMod);
            cmbMod.Location = new Point(18, 130);
            cmbMod.Size = new Size(252, 32);
            cmbMod.Font = new Font("Segoe UI", 9.8f);
            if (cmbMod.Items.Count > 0 && cmbMod.SelectedIndex < 0)
            {
                cmbMod.SelectedIndex = 0; // Varsayılan: Gri-Ton (Grayscale)
            }
            cmbMod.SelectedIndexChanged += (s, e) =>
            {
                if (varsayilanGoruntuKullaniliyor || yuklenenBitmap == null)
                    VarsayilanGoruntuyuYukle();
                else
                    OnizlemeGoruntusunuGoster();
            };
            pnlSag.Controls.Add(cmbMod);

            // Tüm Bitleri Oluştur Butonu
            ModernHapButon btnModernUygula = FormGezintiYardimcisi.ModernButonOlustur("⚡ Tüm Bitleri Oluştur (8)", false, 252, 40);
            btnModernUygula.Location = new Point(18, 174);
            btnModernUygula.Click += BtnUygula_Click;
            pnlSag.Controls.Add(btnModernUygula);

            // Temizle Butonu
            ModernHapButon btnTemizle = FormGezintiYardimcisi.ModernButonOlustur("🔄 Temizle", false, 252, 36);
            btnTemizle.Location = new Point(18, 222);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            // Açık Mavi Teorik Açıklama Kartı (Designer'daki label9 metnini de destekler)
            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, 272),
                boyut: new Size(252, 310),
                icerikEtiketi: out lblBilgi
            );
            lblBilgi.Text = !string.IsNullOrWhiteSpace(label9.Text)
                ? label9.Text
                : "Bit Derinliği Formülü: G = 2^m\n\n" +
                  "• m = 8 bit → 256 gri seviye\n" +
                  "• m = 7 bit → 128 gri seviye\n" +
                  "• m = 6 bit → 64 gri seviye\n" +
                  "• m = 5 bit → 32 gri seviye\n" +
                  "• m = 4 bit → 16 gri seviye\n" +
                  "• m = 3 bit → 8 gri seviye\n" +
                  "• m = 2 bit → 4 gri seviye\n" +
                  "• m = 1 bit → 2 seviye (Siyah-Beyaz)\n\n" +
                  "Bit sayısı azaldıkça ton geçişlerinde yapay konturlanma (false contouring) oluşur.";
            pnlSag.Controls.Add(bilgiKarti);

            // 4. Orta Çalışma Alanı (4x2 = 8 Kartlı Izgara + Alt Analiz Şeridi)
            Panel pnlOrta = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                BackColor = FormGezintiYardimcisi.TemaZemin
            };

            TableLayoutPanel anaYerlesim = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 52f));

            TableLayoutPanel kartIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2
            };
            for (int c = 0; c < 4; c++)
                kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            for (int r = 0; r < 2; r++)
                kartIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            rozetDurum = new ModernHapRozet();
            rozetDurum.MetinGuncelle("256 Ton");

            // Üst Satır: m = 8, 7, 6, 5 bit
            MevcutPictureBoxKartaTasi(kartIzgara, 0, 0, "m = 8 bit (G = 256)", picBit8, rozetDurum);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 0, "m = 7 bit (G = 128)", picBit7);
            MevcutPictureBoxKartaTasi(kartIzgara, 2, 0, "m = 6 bit (G = 64)", picBit6);
            MevcutPictureBoxKartaTasi(kartIzgara, 3, 0, "m = 5 bit (G = 32)", picBit5);

            // Alt Satır: m = 4, 3, 2, 1 bit
            MevcutPictureBoxKartaTasi(kartIzgara, 0, 1, "m = 4 bit (G = 16)", picBit4);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 1, "m = 3 bit (G = 8)", picBit3);
            MevcutPictureBoxKartaTasi(kartIzgara, 2, 1, "m = 2 bit (G = 4)", picBit2);
            MevcutPictureBoxKartaTasi(kartIzgara, 3, 1, "m = 1 bit (G = 2)", picBit1);

            // Alt Analiz Şeridi
            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "8 farklı bit derinliğini (m = 8..1) karşılaştırmak için sağ panelden bir resim seçiniz.",
                out lblAnaliz,
                "Hazır"
            );

            anaYerlesim.Controls.Add(kartIzgara, 0, 0);
            anaYerlesim.Controls.Add(altSerit, 0, 1);
            pnlOrta.Controls.Add(anaYerlesim);

            this.Controls.Add(pnlOrta);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, pnlOrta);
        }

        private void MevcutPictureBoxKartaTasi(
            TableLayoutPanel tablo,
            int sutun,
            int satir,
            string baslik,
            PictureBox mevcutPb,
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
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                BackColor = Color.White
            };
            pnlKartUst.Controls.Add(lbl);

            if (sagUstRozet != null)
            {
                sagUstRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                sagUstRozet.Location = new Point(Math.Max(0, pnlKartUst.Width - sagUstRozet.Width - 2), 1);
                pnlKartUst.Resize += (s, e) =>
                {
                    sagUstRozet.Location = new Point(Math.Max(0, pnlKartUst.Width - sagUstRozet.Width - 2), 1);
                };
                pnlKartUst.Controls.Add(sagUstRozet);
            }

            mevcutPb.Parent?.Controls.Remove(mevcutPb);
            mevcutPb.Dock = DockStyle.Fill;
            mevcutPb.SizeMode = PictureBoxSizeMode.Zoom;
            mevcutPb.BorderStyle = BorderStyle.None;
            mevcutPb.BackColor = FormGezintiYardimcisi.TemaZemin;

            kart.Controls.Add(mevcutPb);
            kart.Controls.Add(pnlKartUst);
            tablo.Controls.Add(kart, sutun, satir);
        }

        private void VarsayilanGoruntuyuYukle()
        {
            bool griModMu = cmbMod.SelectedIndex == 0;
            string hedefDosya = griModMu ? "lena.png" : "lena_rgb.jpg";

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                string? kaynakAdi = Array.Find(
                    asm.GetManifestResourceNames(),
                    n => n.EndsWith("." + hedefDosya, StringComparison.OrdinalIgnoreCase)
                      || n.Equals(hedefDosya, StringComparison.OrdinalIgnoreCase));

                if (kaynakAdi == null)
                    return;

                using Stream? stream = asm.GetManifestResourceStream(kaynakAdi);
                if (stream == null)
                    return;

                using Bitmap okunan = new Bitmap(stream);
                Bitmap kopya = okunan.PixelFormat == PixelFormat.Format24bppRgb
                    ? (Bitmap)okunan.Clone()
                    : okunan.Clone(new Rectangle(0, 0, okunan.Width, okunan.Height), PixelFormat.Format24bppRgb);

                Bitmap? eski = yuklenenBitmap;
                yuklenenBitmap = kopya;
                eski?.Dispose();

                varsayilanGoruntuKullaniliyor = true;
                OnizlemeGoruntusunuGoster();
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private static Bitmap GriyeCevir24bpp(Bitmap kaynak)
        {
            int genislik = kaynak.Width;
            int yukseklik = kaynak.Height;
            Rectangle rect = new Rectangle(0, 0, genislik, yukseklik);

            Bitmap srcBmp = kaynak.PixelFormat == PixelFormat.Format24bppRgb
                ? kaynak
                : kaynak.Clone(rect, PixelFormat.Format24bppRgb);

            Bitmap dstBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);

            BitmapData srcData = srcBmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = dstBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int srcStride = srcData.Stride;
                int dstStride = dstData.Stride;
                byte[] srcBuf = new byte[Math.Abs(srcStride) * yukseklik];
                byte[] dstBuf = new byte[Math.Abs(dstStride) * yukseklik];

                Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);

                for (int y = 0; y < yukseklik; y++)
                {
                    int sRow = y * srcStride;
                    int dRow = y * dstStride;
                    for (int x = 0; x < genislik; x++)
                    {
                        int sIdx = sRow + x * 3;
                        int dIdx = dRow + x * 3;

                        byte b = srcBuf[sIdx];
                        byte g = srcBuf[sIdx + 1];
                        byte r = srcBuf[sIdx + 2];

                        double gri = (0.299 * r) + (0.587 * g) + (0.114 * b);
                        byte ton = (byte)Math.Clamp(Math.Round(gri), 0, 255);

                        dstBuf[dIdx] = ton;
                        dstBuf[dIdx + 1] = ton;
                        dstBuf[dIdx + 2] = ton;
                    }
                }

                Marshal.Copy(dstBuf, 0, dstData.Scan0, dstBuf.Length);
            }
            finally
            {
                srcBmp.UnlockBits(srcData);
                dstBmp.UnlockBits(dstData);
                if (!ReferenceEquals(srcBmp, kaynak))
                    srcBmp.Dispose();
            }

            return dstBmp;
        }

        private Bitmap TemelGoruntuyuHazirla()
        {
            if (yuklenenBitmap == null)
                throw new InvalidOperationException("Yüklü görüntü yok.");

            bool griModMu = cmbMod.SelectedIndex == 0;
            if (griModMu)
                return GriyeCevir24bpp(yuklenenBitmap);

            return yuklenenBitmap.PixelFormat == PixelFormat.Format24bppRgb
                ? (Bitmap)yuklenenBitmap.Clone()
                : yuklenenBitmap.Clone(new Rectangle(0, 0, yuklenenBitmap.Width, yuklenenBitmap.Height), PixelFormat.Format24bppRgb);
        }

        private void OnizlemeGoruntusunuGoster()
        {
            if (yuklenenBitmap == null) return;

            bool griModMu = cmbMod.SelectedIndex == 0;
            PictureBox[] kutular = { picBit8, picBit7, picBit6, picBit5, picBit4, picBit3, picBit2, picBit1 };

            for (int i = 1; i < kutular.Length; i++)
            {
                kutular[i].Image?.Dispose();
                kutular[i].Image = null;
            }

            Bitmap temel = TemelGoruntuyuHazirla();
            Image? eski = picBit8.Image;
            picBit8.Image = temel;
            eski?.Dispose();

            string modMetni = griModMu ? "Gri-Ton (Grayscale)" : "Renkli (RGB)";
            rozetDurum.MetinGuncelle("256 Ton");
            lblAnaliz.Text = $"Görsel yüklendi ({modMetni}, {yuklenenBitmap.Width}×{yuklenenBitmap.Height} px) • Diğer bit seviyeleri için 'Tüm Bitleri Oluştur' butonuna basın.";
        }

        private void BtnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("Bit Derinliği Analizi İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            try
            {
                using Bitmap okunan = new Bitmap(dosyaYolu);
                Bitmap kopya = okunan.PixelFormat == PixelFormat.Format24bppRgb
                    ? (Bitmap)okunan.Clone()
                    : okunan.Clone(new Rectangle(0, 0, okunan.Width, okunan.Height), PixelFormat.Format24bppRgb);

                Bitmap? eski = yuklenenBitmap;
                yuklenenBitmap = kopya;
                eski?.Dispose();

                varsayilanGoruntuKullaniliyor = false;
                OnizlemeGoruntusunuGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenemedi!\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            if (yuklenenBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir resim seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TumBitleriOlustur();
        }

        private void TumBitleriOlustur()
        {
            if (yuklenenBitmap == null) return;

            bool griModMu = cmbMod.SelectedIndex == 0;
            PictureBox[] kutular = { picBit8, picBit7, picBit6, picBit5, picBit4, picBit3, picBit2, picBit1 };

            using Bitmap temel = TemelGoruntuyuHazirla();

            for (int i = 0; i < 8; i++)
            {
                int bitSayisi = 8 - i; // 8, 7, 6, 5, 4, 3, 2, 1
                Bitmap kuantize = BitDerinligiUygula(temel, bitSayisi);
                Image? eski = kutular[i].Image;
                kutular[i].Image = kuantize;
                eski?.Dispose();
            }

            string modMetni = griModMu ? "Gri-Ton (Grayscale)" : "Renkli (RGB)";
            rozetDurum.MetinGuncelle("256 Ton");
            lblAnaliz.Text = $"Mod: {modMetni} • m = 8 bit (G=256) seviyesinden m = 1 bit (G=2) seviyesine tüm kuantizasyon adımları oluşturuldu.";
        }

        private static Bitmap BitDerinligiUygula(Bitmap kaynak, int bitSayisi)
        {
            int genislik = kaynak.Width;
            int yukseklik = kaynak.Height;
            Rectangle rect = new Rectangle(0, 0, genislik, yukseklik);

            if (bitSayisi >= 8)
            {
                return kaynak.PixelFormat == PixelFormat.Format24bppRgb
                    ? (Bitmap)kaynak.Clone()
                    : kaynak.Clone(rect, PixelFormat.Format24bppRgb);
            }

            int kaydirma = 8 - bitSayisi;
            int maxDeger = (1 << bitSayisi) - 1;
            double olcek = 255.0 / maxDeger;

            byte[] lut = new byte[256];
            for (int v = 0; v < 256; v++)
            {
                int seviye = v >> kaydirma;
                lut[v] = (byte)Math.Clamp(Math.Round(seviye * olcek), 0, 255);
            }

            Bitmap dstBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            BitmapData srcData = kaynak.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = dstBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int srcStride = srcData.Stride;
                int dstStride = dstData.Stride;
                byte[] srcBuf = new byte[Math.Abs(srcStride) * yukseklik];
                byte[] dstBuf = new byte[Math.Abs(dstStride) * yukseklik];

                Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);

                for (int y = 0; y < yukseklik; y++)
                {
                    int sRow = y * srcStride;
                    int dRow = y * dstStride;
                    for (int x = 0; x < genislik; x++)
                    {
                        int sIdx = sRow + x * 3;
                        int dIdx = dRow + x * 3;

                        dstBuf[dIdx] = lut[srcBuf[sIdx]];
                        dstBuf[dIdx + 1] = lut[srcBuf[sIdx + 1]];
                        dstBuf[dIdx + 2] = lut[srcBuf[sIdx + 2]];
                    }
                }

                Marshal.Copy(dstBuf, 0, dstData.Scan0, dstBuf.Length);
            }
            finally
            {
                kaynak.UnlockBits(srcData);
                dstBmp.UnlockBits(dstData);
            }

            return dstBmp;
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            yuklenenBitmap?.Dispose();
            yuklenenBitmap = null;
            varsayilanGoruntuKullaniliyor = true;

            PictureBox[] kutular = { picBit8, picBit7, picBit6, picBit5, picBit4, picBit3, picBit2, picBit1 };
            foreach (PictureBox pb in kutular)
            {
                pb.Image?.Dispose();
                pb.Image = null;
            }

            rozetDurum.MetinGuncelle("256 Ton");
            lblAnaliz.Text = "Görseller temizlendi. Yeni bir resim seçebilirsiniz.";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            yuklenenBitmap?.Dispose();
            yuklenenBitmap = null;
            base.OnFormClosed(e);
        }
    }
}