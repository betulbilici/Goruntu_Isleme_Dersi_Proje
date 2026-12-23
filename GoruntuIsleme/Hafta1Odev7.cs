using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta1Odev7 : Form
    {
        private ModernHapRozet rozetOrijinal;
        private Label lblBilgi;
        private Label lblAnaliz;

        public Hafta1Odev7()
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
            this.Text = "Hafta 1 - Ödev 7: Bant Birleşimleri (RGB - GRB - RBG - GBR)";

            // Designer'daki eski etiket, buton ve linkleri gizle (PictureBox'ları koruyoruz)
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            btnResimSec.Visible = false;
            lnkGeri.Visible = false;
            lnkOdev8.Visible = false;
            linkLabel1.Visible = false;

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 1 - Ödev 7 | Bant Birleşimleri (Doğal ve Yapay Renk Kanalları)",
                oncekiYazi: "< Ödev 6",
                oncekiTikla: () =>
                {
                    Form odev6 = Application.OpenForms["Hafta1Odev6"];
                    if (odev6 != null)
                    {
                        FormGezintiYardimcisi.FormGecisYap(this, odev6);
                    }
                    else
                    {
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev6());
                    }
                },
                sonrakiYazi: "Ödev 8 >",
                sonrakiTikla: () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev8())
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

            // Resim Seç Butonu (Mevcut btnResimSec_Click metoduna bağlı)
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
                "Bant Birleşim Sıraları:\n\n" +
                "• (1-2-3): Doğal Renk (RGB)\n" +
                "• (2-1-3): Yapay Renk (GRB)\n" +
                "• (1-3-2): Yapay Renk (RBG)\n" +
                "• (2-3-1): Yapay Renk (GBR)\n\n" +
                "Not: Bitmap belleği B-G-R sırasıyla tutulduğu için LockBits döngüsüyle bant sıraları yeniden birleştirilir.";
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

            MevcutPictureBoxKartaTasi(kartIzgara, 0, 0, "Doğal Renkli Görüntü • Bant Birleşimi (1-2-3)", picOrijinal, rozetOrijinal);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 0, "Yapay Renkli Görüntü • Bant Birleşimi (2-1-3)", picBant213);
            MevcutPictureBoxKartaTasi(kartIzgara, 0, 1, "Yapay Renkli Görüntü • Bant Birleşimi (1-3-2)", picBant132);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 1, "Yapay Renkli Görüntü • Bant Birleşimi (2-3-1)", picBant231);

            // Alt Analiz Şeridi
            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Bant birleşimlerini görmek için sağ panelden bir resim seçiniz.",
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

            // Designer'daki mevcut PictureBox'ı formdan alıp kartın içine oturtuyoruz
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
                string[] adayDosyalar = { "hafta1-5.jpg", "hafta1-7.jpg" };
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
                BantBilesimleriniUretVeGoster(original);
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private void BantBilesimleriniUretVeGoster(Bitmap original)
        {
            int genislik = original.Width;
            int yukseklik = original.Height;
            Rectangle rect = new Rectangle(0, 0, genislik, yukseklik);

            Bitmap kaynak = original.PixelFormat == PixelFormat.Format24bppRgb
                ? original
                : original.Clone(rect, PixelFormat.Format24bppRgb);

            Bitmap bmp213 = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            Bitmap bmp132 = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            Bitmap bmp231 = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);

            BitmapData srcData = kaynak.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData d213 = bmp213.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData d132 = bmp132.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData d231 = bmp231.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int srcStride = srcData.Stride;
                int dstStride = d213.Stride;

                byte[] srcBuf = new byte[Math.Abs(srcStride) * yukseklik];
                byte[] buf213 = new byte[Math.Abs(dstStride) * yukseklik];
                byte[] buf132 = new byte[Math.Abs(dstStride) * yukseklik];
                byte[] buf231 = new byte[Math.Abs(dstStride) * yukseklik];

                Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);

                for (int y = 0; y < yukseklik; y++)
                {
                    int srcRow = y * srcStride;
                    int dstRow = y * dstStride;

                    for (int x = 0; x < genislik; x++)
                    {
                        int idx = srcRow + x * 3;
                        int dIdx = dstRow + x * 3;

                        byte b = srcBuf[idx];     // Bant 3
                        byte g = srcBuf[idx + 1]; // Bant 2
                        byte r = srcBuf[idx + 2]; // Bant 1

                        // (2-1-3) GRB -> BGR: (B, R, G)
                        buf213[dIdx] = b;
                        buf213[dIdx + 1] = r;
                        buf213[dIdx + 2] = g;

                        // (1-3-2) RBG -> BGR: (G, B, R)
                        buf132[dIdx] = g;
                        buf132[dIdx + 1] = b;
                        buf132[dIdx + 2] = r;

                        // (2-3-1) GBR -> BGR: (R, B, G)
                        buf231[dIdx] = r;
                        buf231[dIdx + 1] = b;
                        buf231[dIdx + 2] = g;
                    }
                }

                Marshal.Copy(buf213, 0, d213.Scan0, buf213.Length);
                Marshal.Copy(buf132, 0, d132.Scan0, buf132.Length);
                Marshal.Copy(buf231, 0, d231.Scan0, buf231.Length);
            }
            finally
            {
                kaynak.UnlockBits(srcData);
                bmp213.UnlockBits(d213);
                bmp132.UnlockBits(d132);
                bmp231.UnlockBits(d231);
            }

            Bitmap yeniOrijinal = (Bitmap)kaynak.Clone();
            if (!ReferenceEquals(kaynak, original))
                kaynak.Dispose();

            Image eskiOrijinal = picOrijinal.Image;
            Image eski213 = picBant213.Image;
            Image eski132 = picBant132.Image;
            Image eski231 = picBant231.Image;

            picOrijinal.Image = yeniOrijinal;
            picBant213.Image = bmp213;
            picBant132.Image = bmp132;
            picBant231.Image = bmp231;

            eskiOrijinal?.Dispose();
            eski213?.Dispose();
            eski132?.Dispose();
            eski231?.Dispose();

            rozetOrijinal.MetinGuncelle($"{genislik} × {yukseklik}");
            lblAnaliz.Text = $"Görüntü işlendi ({genislik}×{yukseklik} px) • Saf LockBits döngüsü ile (1-2-3), (2-1-3), (1-3-2) ve (2-3-1) oluşturuldu.";
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("Bant Birleşimi İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            try
            {
                using Bitmap original = new Bitmap(dosyaYolu);
                BantBilesimleriniUretVeGoster(original);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenemedi:\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            picOrijinal.Image?.Dispose(); picOrijinal.Image = null;
            picBant213.Image?.Dispose(); picBant213.Image = null;
            picBant132.Image?.Dispose(); picBant132.Image = null;
            picBant231.Image?.Dispose(); picBant231.Image = null;

            rozetOrijinal.MetinGuncelle("Bekleniyor");
            lblAnaliz.Text = "Görseller temizlendi. Yeni bir resim seçebilirsiniz.";
        }
    }
}