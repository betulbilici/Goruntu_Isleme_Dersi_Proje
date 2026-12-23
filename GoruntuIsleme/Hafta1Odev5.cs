using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta1Odev5 : Form
    {
        private ModernHapRozet rozetOrijinal;
        private Label lblBilgi;
        private Label lblAnaliz;

        public Hafta1Odev5()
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
            this.Text = "Hafta 1 - Ödev 5: RGB Renk Kanalları (Yapay Renklendirme)";

            // Designer'daki eski etiket, buton ve linkleri gizle (PictureBox'ları koruyoruz)
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            btnResimSec.Visible = false;
            lnkGeri.Visible = false;
            lnkOdev6.Visible = false;

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 1 - Ödev 5 | RGB Renk Kanalları (R00 - 0G0 - 00B)",
                oncekiYazi: "< Ödev 4",
                oncekiTikla: () =>
                {
                    Form odev4 = Application.OpenForms["Hafta1Odev4"];
                    if (odev4 != null)
                    {
                        FormGezintiYardimcisi.FormGecisYap(this, odev4);
                    }
                    else
                    {
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev4());
                    }
                },
                sonrakiYazi: "Ödev 6 >",
                sonrakiTikla: () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev6())
            );

            // 3. Sağ Kontrol Paneli
            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 290);

            Label lblKontrolBaslik = new Label
            {
                Text = "İşlem Kontrolleri",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 18),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKontrolBaslik);

            // Resim Seç Butonu
            ModernHapButon btnModernResimSec = FormGezintiYardimcisi.ModernButonOlustur("📁 Resim Seç", true, 252, 40);
            btnModernResimSec.Location = new Point(18, 52);
            btnModernResimSec.Click += btnResimSec_Click;
            pnlSag.Controls.Add(btnModernResimSec);

            // Temizle Butonu
            ModernHapButon btnTemizle = FormGezintiYardimcisi.ModernButonOlustur("🔄 Temizle", false, 252, 38);
            btnTemizle.Location = new Point(18, 102);
            btnTemizle.Click += BtnTemizle_Click;
            pnlSag.Controls.Add(btnTemizle);

            // Designer'daki pictureBox4 (Slayt/Formül Referans Görseli) varsa sağ panele kart içinde yerleştir
            int bilgiKartiY = 158;
            if (pictureBox4 != null && pictureBox4.Image != null)
            {
                ModernKartPanel ornekKart = new ModernKartPanel
                {
                    Location = new Point(18, 154),
                    Size = new Size(252, 130),
                    Padding = new Padding(8)
                };

                Label lblOrnek = new Label
                {
                    Text = "Referans Şema",
                    Dock = DockStyle.Top,
                    Height = 20,
                    Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                    ForeColor = FormGezintiYardimcisi.KoyuMaviYazi,
                    BackColor = Color.White
                };

                pictureBox4.Parent?.Controls.Remove(pictureBox4);
                pictureBox4.Dock = DockStyle.Fill;
                pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox4.BorderStyle = BorderStyle.None;
                pictureBox4.BackColor = Color.White;

                ornekKart.Controls.Add(pictureBox4);
                ornekKart.Controls.Add(lblOrnek);
                pnlSag.Controls.Add(ornekKart);

                bilgiKartiY = 296;
            }

            // Açık Mavi Açıklama Kartı
            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, bilgiKartiY),
                boyut: new Size(252, 240),
                icerikEtiketi: out lblBilgi
            );
            lblBilgi.Text =
                "RGB Kanal Ayrıştırma:\n\n" +
                "• Doğal (RGB): Orijinal görüntü\n" +
                "• Kırmızı (R00): (0, 0, R)\n" +
                "• Yeşil (0G0): (0, G, 0)\n" +
                "• Mavi (00B): (B, 0, 0)\n\n" +
                "Her piksel için LockBits döngüsüyle diğer iki kanal 0 atanarak ilgili bandın katkısı izole edilir.";
            pnlSag.Controls.Add(bilgiKarti);

            // 4. Orta Çalışma Alanı (Designer'daki 4 PictureBox'ı Modern Kartlara Taşıma)
            Panel pnlOrta = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                BackColor = FormGezintiYardimcisi.TemaZemin
            };

            TableLayoutPanel anaYerlesim = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));

            TableLayoutPanel kartIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            kartIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            kartIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            rozetOrijinal = new ModernHapRozet();
            rozetOrijinal.MetinGuncelle("Bekleniyor");

            MevcutPictureBoxKartaTasi(kartIzgara, 0, 0, "Doğal Renkli Görüntü (RGB)", picOrijinal, rozetOrijinal);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 0, "Kırmızı Yapay Renklendirme (R00)", picKirmizi);
            MevcutPictureBoxKartaTasi(kartIzgara, 0, 1, "Yeşil Yapay Renklendirme (0G0)", picYesil);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 1, "Mavi Yapay Renklendirme (00B)", picMavi);

            // Alt Analiz Şeridi
            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "RGB renk kanallarını ayrı ayrı incelemek için sağ panelden bir resim seçiniz.",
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
                Margin = new Padding(8),
                Padding = new Padding(14)
            };

            Panel pnlKartUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = Color.White
            };

            Label lbl = new Label
            {
                Text = baslik,
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(0, 4),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                BackColor = Color.White
            };
            pnlKartUst.Controls.Add(lbl);

            if (sagUstRozet != null)
            {
                sagUstRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                sagUstRozet.Location = new Point(Math.Max(0, pnlKartUst.Width - sagUstRozet.Width - 2), 2);
                pnlKartUst.Resize += (s, e) =>
                {
                    sagUstRozet.Location = new Point(Math.Max(0, pnlKartUst.Width - sagUstRozet.Width - 2), 2);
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
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                const string hedefDosya = "hafta1-5.jpg";
                string kaynakAdi = Array.Find(
                    asm.GetManifestResourceNames(),
                    n => n.EndsWith("." + hedefDosya, StringComparison.OrdinalIgnoreCase)
                      || n.Equals(hedefDosya, StringComparison.OrdinalIgnoreCase));

                if (kaynakAdi == null)
                    return;

                using Stream stream = asm.GetManifestResourceStream(kaynakAdi);
                if (stream == null)
                    return;

                using Bitmap orijinal = new Bitmap(stream);
                KanallariAyirVeGoster(orijinal);
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private void KanallariAyirVeGoster(Bitmap orijinal)
        {
            int genislik = orijinal.Width;
            int yukseklik = orijinal.Height;
            Rectangle rect = new Rectangle(0, 0, genislik, yukseklik);

            Bitmap kaynak = orijinal.PixelFormat == PixelFormat.Format24bppRgb
                ? orijinal
                : orijinal.Clone(rect, PixelFormat.Format24bppRgb);

            Bitmap kirmiziBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            Bitmap yesilBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            Bitmap maviBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);

            BitmapData srcData = kaynak.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData rData = kirmiziBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData gData = yesilBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData bData = maviBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int srcStride = srcData.Stride;
                int dstStride = rData.Stride;

                byte[] srcBuf = new byte[Math.Abs(srcStride) * yukseklik];
                byte[] rBuf = new byte[Math.Abs(dstStride) * yukseklik];
                byte[] gBuf = new byte[Math.Abs(dstStride) * yukseklik];
                byte[] bBuf = new byte[Math.Abs(dstStride) * yukseklik];

                Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);

                for (int y = 0; y < yukseklik; y++)
                {
                    int srcRow = y * srcStride;
                    int dstRow = y * dstStride;

                    for (int x = 0; x < genislik; x++)
                    {
                        int idx = srcRow + x * 3;
                        int dIdx = dstRow + x * 3;

                        byte b = srcBuf[idx];
                        byte g = srcBuf[idx + 1];
                        byte r = srcBuf[idx + 2];

                        // R00 -> (0, 0, R)
                        rBuf[dIdx] = 0;
                        rBuf[dIdx + 1] = 0;
                        rBuf[dIdx + 2] = r;

                        // 0G0 -> (0, G, 0)
                        gBuf[dIdx] = 0;
                        gBuf[dIdx + 1] = g;
                        gBuf[dIdx + 2] = 0;

                        // 00B -> (B, 0, 0)
                        bBuf[dIdx] = b;
                        bBuf[dIdx + 1] = 0;
                        bBuf[dIdx + 2] = 0;
                    }
                }

                Marshal.Copy(rBuf, 0, rData.Scan0, rBuf.Length);
                Marshal.Copy(gBuf, 0, gData.Scan0, gBuf.Length);
                Marshal.Copy(bBuf, 0, bData.Scan0, bBuf.Length);
            }
            finally
            {
                kaynak.UnlockBits(srcData);
                kirmiziBmp.UnlockBits(rData);
                yesilBmp.UnlockBits(gData);
                maviBmp.UnlockBits(bData);
                if (!ReferenceEquals(kaynak, orijinal))
                    kaynak.Dispose();
            }

            Image eskiOrijinal = picOrijinal.Image;
            Image eskiKirmizi = picKirmizi.Image;
            Image eskiYesil = picYesil.Image;
            Image eskiMavi = picMavi.Image;

            picOrijinal.Image = (Bitmap)kaynak.Clone();
            picKirmizi.Image = kirmiziBmp;
            picYesil.Image = yesilBmp;
            picMavi.Image = maviBmp;

            eskiOrijinal?.Dispose();
            eskiKirmizi?.Dispose();
            eskiYesil?.Dispose();
            eskiMavi?.Dispose();

            rozetOrijinal.MetinGuncelle($"{genislik} × {yukseklik}");
            lblAnaliz.Text = $"Görüntü işlendi ({genislik}×{yukseklik} px) • Saf LockBits döngüsü ile R00, 0G0 ve 00B ayrıştırıldı.";
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("RGB Kanal Ayrıştırma İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            try
            {
                using Bitmap orijinal = new Bitmap(dosyaYolu);
                KanallariAyirVeGoster(orijinal);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenemedi:\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            picOrijinal.Image?.Dispose(); picOrijinal.Image = null;
            picKirmizi.Image?.Dispose(); picKirmizi.Image = null;
            picYesil.Image?.Dispose(); picYesil.Image = null;
            picMavi.Image?.Dispose(); picMavi.Image = null;

            rozetOrijinal.MetinGuncelle("Bekleniyor");
            lblAnaliz.Text = "Görseller temizlendi. Yeni bir resim seçebilirsiniz.";
        }
    }
}