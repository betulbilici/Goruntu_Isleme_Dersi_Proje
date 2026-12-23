using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta1Odev6 : Form
    {
        private ModernHapRozet rozetOrijinal;
        private Label lblBilgi;
        private Label lblAnaliz;

        public Hafta1Odev6()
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
            this.Text = "Hafta 1 - Ödev 6: RGB Bantlarının Gri Tonları";

            // Designer'daki eski etiket, buton ve linkleri gizle (PictureBox'ları koruyoruz)
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            btnResimSec.Visible = false;
            lnkGeri.Visible = false;
            lnkOdev7.Visible = false;

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 1 - Ödev 6 | RGB Bantlarının Gri Tonları",
                oncekiYazi: "< Ödev 5",
                oncekiTikla: () =>
                {
                    Form odev5 = Application.OpenForms["Hafta1Odev5"];
                    if (odev5 != null)
                    {
                        FormGezintiYardimcisi.FormGecisYap(this, odev5);
                    }
                    else
                    {
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev5());
                    }
                },
                sonrakiYazi: "Ödev 7 >",
                sonrakiTikla: () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev7())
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

            // Designer'daki pictureBox1 (Slayt/Formül Referans Görseli) varsa sağ panele kart içinde yerleştir
            int bilgiKartiY = 158;
            if (pictureBox1 != null && pictureBox1.Image != null)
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

                pictureBox1.Parent?.Controls.Remove(pictureBox1);
                pictureBox1.Dock = DockStyle.Fill;
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox1.BorderStyle = BorderStyle.None;
                pictureBox1.BackColor = Color.White;

                ornekKart.Controls.Add(pictureBox1);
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
                "RGB Bant Ayrıştırma:\n\n" +
                "• Orijinal: Doğal RGB görüntü\n" +
                "• 1. Bant (R): (R, R, R) gri ton\n" +
                "• 2. Bant (G): (G, G, G) gri ton\n" +
                "• 3. Bant (B): (B, B, B) gri ton\n\n" +
                "LockBits döngüsüyle tek kanal 3 kanala kopyalanarak gri ton yoğunluğu elde edilir.";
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

            MevcutPictureBoxKartaTasi(kartIzgara, 0, 0, "Orijinal RGB Görüntü (Doğal Renk)", picOrijinal, rozetOrijinal);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 0, "Kırmızı (R) Bandın (1. Bant) Gri-Ton Görüntüsü", picKirmiziGri);
            MevcutPictureBoxKartaTasi(kartIzgara, 0, 1, "Yeşil (G) Bandın (2. Bant) Gri-Ton Görüntüsü", picYesilGri);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 1, "Mavi (B) Bandın (3. Bant) Gri-Ton Görüntüsü", picMaviGri);

            // Alt Analiz Şeridi
            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "RGB bantlarının gri-ton karşılıklarını görmek için sağ panelden bir resim seçiniz.",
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
                string[] adayDosyalar = { "hafta1-5.jpg", "hafta1-6.jpg" };
                string kaynakAdi = null;

                foreach (string hedef in adayDosyalar)
                {
                    kaynakAdi = Array.Find(
                        asm.GetManifestResourceNames(),
                        n => n.EndsWith("." + hedef, StringComparison.OrdinalIgnoreCase)
                          || n.Equals(hedef, StringComparison.OrdinalIgnoreCase));
                    if (kaynakAdi != null) break;
                }

                if (kaynakAdi == null)
                    return;

                using Stream stream = asm.GetManifestResourceStream(kaynakAdi);
                if (stream == null)
                    return;

                using Bitmap original = new Bitmap(stream);
                BantGriTonlariniUretVeGoster(original);
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private void BantGriTonlariniUretVeGoster(Bitmap original)
        {
            int genislik = original.Width;
            int yukseklik = original.Height;
            Rectangle rect = new Rectangle(0, 0, genislik, yukseklik);

            Bitmap kaynak = original.PixelFormat == PixelFormat.Format24bppRgb
                ? original
                : original.Clone(rect, PixelFormat.Format24bppRgb);

            Bitmap kirmiziGriBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            Bitmap yesilGriBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            Bitmap maviGriBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);

            BitmapData srcData = kaynak.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData rData = kirmiziGriBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData gData = yesilGriBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData bData = maviGriBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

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

                        // (R,R,R), (G,G,G), (B,B,B)
                        rBuf[dIdx] = r;
                        rBuf[dIdx + 1] = r;
                        rBuf[dIdx + 2] = r;

                        gBuf[dIdx] = g;
                        gBuf[dIdx + 1] = g;
                        gBuf[dIdx + 2] = g;

                        bBuf[dIdx] = b;
                        bBuf[dIdx + 1] = b;
                        bBuf[dIdx + 2] = b;
                    }
                }

                Marshal.Copy(rBuf, 0, rData.Scan0, rBuf.Length);
                Marshal.Copy(gBuf, 0, gData.Scan0, gBuf.Length);
                Marshal.Copy(bBuf, 0, bData.Scan0, bBuf.Length);
            }
            finally
            {
                kaynak.UnlockBits(srcData);
                kirmiziGriBmp.UnlockBits(rData);
                yesilGriBmp.UnlockBits(gData);
                maviGriBmp.UnlockBits(bData);
                if (!ReferenceEquals(kaynak, original))
                    kaynak.Dispose();
            }

            Image eskiOrijinal = picOrijinal.Image;
            Image eskiKirmizi = picKirmiziGri.Image;
            Image eskiYesil = picYesilGri.Image;
            Image eskiMavi = picMaviGri.Image;

            picOrijinal.Image = (Bitmap)kaynak.Clone();
            picKirmiziGri.Image = kirmiziGriBmp;
            picYesilGri.Image = yesilGriBmp;
            picMaviGri.Image = maviGriBmp;

            eskiOrijinal?.Dispose();
            eskiKirmizi?.Dispose();
            eskiYesil?.Dispose();
            eskiMavi?.Dispose();

            rozetOrijinal.MetinGuncelle($"{genislik} × {yukseklik}");
            lblAnaliz.Text = $"Görüntü işlendi ({genislik}×{yukseklik} px) • Saf LockBits döngüsü ile R, G ve B gri-tonları oluşturuldu.";
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("RGB Bant Ayrıştırma İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            try
            {
                using Bitmap original = new Bitmap(dosyaYolu);
                BantGriTonlariniUretVeGoster(original);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenemedi:\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            picOrijinal.Image?.Dispose(); picOrijinal.Image = null;
            picKirmiziGri.Image?.Dispose(); picKirmiziGri.Image = null;
            picYesilGri.Image?.Dispose(); picYesilGri.Image = null;
            picMaviGri.Image?.Dispose(); picMaviGri.Image = null;

            rozetOrijinal.MetinGuncelle("Bekleniyor");
            lblAnaliz.Text = "Görseller temizlendi. Yeni bir resim seçebilirsiniz.";
        }
    }
}