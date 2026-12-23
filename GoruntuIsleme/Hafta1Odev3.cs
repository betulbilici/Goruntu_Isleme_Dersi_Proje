using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace GoruntuIsleme
{
    public partial class Hafta1Odev3 : Form
    {
        private Bitmap? orijinalBitmap;
        private ModernHapRozet rozetOrijinal;
        private ModernHapRozet rozetSonuc;

        public Hafta1Odev3()
        {
            InitializeComponent();
            ModernArayuzuUygula();

            if (cmbOrnekleme.Items.Count > 0) cmbOrnekleme.SelectedIndex = 0;
            if (cmbNicemleme.Items.Count > 0) cmbNicemleme.SelectedIndex = 0;

            VarsayilanGoruntuyuYukle();

            FormClosed += (s, e) =>
            {
                orijinalBitmap?.Dispose();
                orijinalBitmap = null;
            };
        }

        private void ModernArayuzuUygula()
        {
            // 1. Form Temel Ayarları (1250x750, Standart Kenarlık ve X ile Ana Menüye Dönüş)
            FormGezintiYardimcisi.FormuHazirla(this);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Text = "Hafta 1 - Ödev 3: Örnekleme ve Renk Nicemleme";

            // Designer'daki tüm eski kontrolleri gizle (aktif kontrolleri aşağıda taşıyacağız)
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Visible = false;
            }

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 1 - Ödev 3 | Örnekleme (Sampling) ve Renk Nicemleme (Quantization)",
                oncekiYazi: "< Ödev 2",
                oncekiTikla: () =>
                {
                    Form odev2 = Application.OpenForms["Hafta1Odev2"];
                    if (odev2 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev2);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev2());
                },
                sonrakiYazi: "Ödev 4 >",
                sonrakiTikla: () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev4())
            );

            // 3. Sağ Kontrol Paneli
            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 290);

            Label lblKontrolBaslik = new Label
            {
                Text = "Örnekleme & Nicemleme",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 18),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKontrolBaslik);

            // Resim Yükle Butonu
            ModernHapButon btnModernResimSec = FormGezintiYardimcisi.ModernButonOlustur("📁 Resim Yükle", true, 252, 40);
            btnModernResimSec.Location = new Point(18, 52);
            btnModernResimSec.Click += btnResimSec_Click;
            pnlSag.Controls.Add(btnModernResimSec);

            // Örnekleme Adımı
            Label lblOrnekleme = new Label
            {
                Text = "Örnekleme Adımı (Uzamsal):",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 108),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblOrnekleme);

            cmbOrnekleme.Parent?.Controls.Remove(cmbOrnekleme);
            cmbOrnekleme.Visible = true;
            cmbOrnekleme.Location = new Point(18, 130);
            cmbOrnekleme.Size = new Size(252, 32);
            cmbOrnekleme.Font = new Font("Segoe UI", 9.8f);
            cmbOrnekleme.DropDownStyle = ComboBoxStyle.DropDownList;
            pnlSag.Controls.Add(cmbOrnekleme);

            // Renk Nicemleme
            Label lblNicemleme = new Label
            {
                Text = "Renk Nicemleme (Ton Adımı):",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 176),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblNicemleme);

            cmbNicemleme.Parent?.Controls.Remove(cmbNicemleme);
            cmbNicemleme.Visible = true;
            cmbNicemleme.Location = new Point(18, 198);
            cmbNicemleme.Size = new Size(252, 32);
            cmbNicemleme.Font = new Font("Segoe UI", 9.8f);
            cmbNicemleme.DropDownStyle = ComboBoxStyle.DropDownList;
            pnlSag.Controls.Add(cmbNicemleme);

            // Uygula / Dönüştür Butonu
            ModernHapButon btnModernUygula = FormGezintiYardimcisi.ModernButonOlustur("⚡ Uygula / Dönüştür", false, 252, 40);
            btnModernUygula.Location = new Point(18, 244);
            btnModernUygula.Click += btnUygula_Click;
            pnlSag.Controls.Add(btnModernUygula);

            // Açık Mavi Bilgi Kartı
            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, 300),
                boyut: new Size(252, 230),
                icerikEtiketi: out Label lblBilgi
            );
            lblBilgi.Text =
                "İşlem Özeti:\n\n" +
                "• Boyutlandırma: Seçilen görüntü otomatik olarak 1000 × 1000 piksele ölçeklenir.\n" +
                "• Örnekleme: Belirlenen N×N piksel blokları tek örnek renkle doldurulur.\n" +
                "• Nicemleme: RGB kanal değerleri seçilen adım katlarına yuvarlanır.";
            pnlSag.Controls.Add(bilgiKarti);

            // 4. Orta Çalışma Alanı (Yan Yana 2 Tam Boy Modern Kart)
            Panel pnlOrta = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                BackColor = FormGezintiYardimcisi.TemaZemin
            };

            TableLayoutPanel kartIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            kartIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            rozetOrijinal = new ModernHapRozet();
            rozetOrijinal.MetinGuncelle("1000 × 1000");

            rozetSonuc = new ModernHapRozet();
            rozetSonuc.MetinGuncelle("Bekleniyor");

            MevcutPictureBoxKartaTasi(kartIzgara, 0, 0, "Orijinal Görüntü (1000 × 1000)", picOrijinal, rozetOrijinal);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 0, "İşlenmiş Görüntü", picSonuc, rozetSonuc);

            pnlOrta.Controls.Add(kartIzgara);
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
                Height = 32,
                BackColor = Color.White
            };

            Label lbl = new Label
            {
                Text = baslik,
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(0, 5),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                BackColor = Color.White
            };
            pnlKartUst.Controls.Add(lbl);

            if (sagUstRozet != null)
            {
                sagUstRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                sagUstRozet.Location = new Point(Math.Max(0, pnlKartUst.Width - sagUstRozet.Width - 2), 3);
                pnlKartUst.Resize += (s, e) =>
                {
                    sagUstRozet.Location = new Point(Math.Max(0, pnlKartUst.Width - sagUstRozet.Width - 2), 3);
                };
                pnlKartUst.Controls.Add(sagUstRozet);
                sagUstRozet.BringToFront();
            }

            mevcutPb.Parent?.Controls.Remove(mevcutPb);
            mevcutPb.Visible = true;
            mevcutPb.Dock = DockStyle.Fill;
            mevcutPb.SizeMode = PictureBoxSizeMode.Zoom;
            mevcutPb.BorderStyle = BorderStyle.None;
            mevcutPb.BackColor = FormGezintiYardimcisi.TemaZemin;

            kart.Controls.Add(mevcutPb);
            kart.Controls.Add(pnlKartUst);
            tablo.Controls.Add(kart, sutun, satir);
        }

        private static Bitmap Boyutlandir1000(Image kaynak)
        {
            Bitmap hedef = new Bitmap(1000, 1000, PixelFormat.Format24bppRgb);
            using Graphics g = Graphics.FromImage(hedef);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.DrawImage(kaynak, 0, 0, 1000, 1000);
            return hedef;
        }

        private void OrijinalGoruntuyuAta(Bitmap yeni1000)
        {
            Bitmap yeniOrijinal = (Bitmap)yeni1000.Clone();
            Bitmap yeniSonuc = (Bitmap)yeni1000.Clone();

            Bitmap? eskiOrijinal = orijinalBitmap;
            Image? eskiPbOrijinal = picOrijinal.Image;
            Image? eskiPbSonuc = picSonuc.Image;

            orijinalBitmap = yeni1000;
            picOrijinal.Image = yeniOrijinal;
            picSonuc.Image = yeniSonuc;

            eskiPbOrijinal?.Dispose();
            eskiPbSonuc?.Dispose();
            eskiOrijinal?.Dispose();

            rozetOrijinal.MetinGuncelle("1000 × 1000");
            rozetSonuc.MetinGuncelle("Hazır");
        }

        // GÖMÜLÜ KAYNAKTAN (hafta1-3.jpg) VARSAYILAN GÖRÜNTÜ YÜKLEME
        private void VarsayilanGoruntuyuYukle()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                const string hedefDosya = "hafta1-3.jpg";
                string? kaynakAdi = Array.Find(
                    asm.GetManifestResourceNames(),
                    n => n.EndsWith("." + hedefDosya, StringComparison.OrdinalIgnoreCase)
                      || n.Equals(hedefDosya, StringComparison.OrdinalIgnoreCase));

                if (kaynakAdi == null)
                    return;

                using Stream? stream = asm.GetManifestResourceStream(kaynakAdi);
                if (stream == null)
                    return;

                using Bitmap yuklenen = new Bitmap(stream);
                Bitmap boyutlu = Boyutlandir1000(yuklenen);
                OrijinalGoruntuyuAta(boyutlu);
            }
            catch
            {
                // Kaynak bulunamazsa form boş açılır
            }
        }

        // RESİM YÜKLEME
        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using Bitmap yuklenen = new Bitmap(ofd.FileName);
                Bitmap boyutlu = Boyutlandir1000(yuklenen);
                OrijinalGoruntuyuAta(boyutlu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ÖRNEKLEME VE RENK NİCEMLEME (LockBits ile 1000x1000 üzerinde hızlı saf C#)
        private void btnUygula_Click(object sender, EventArgs e)
        {
            if (orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir resim yükleyin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int adim = 1;
            if (cmbOrnekleme.SelectedItem != null)
            {
                string secim = cmbOrnekleme.SelectedItem.ToString()!.Split(' ')[0];
                if (!int.TryParse(secim, out adim) || adim <= 0)
                    adim = 1;
            }

            int qAdim = 0;
            if (cmbNicemleme.SelectedItem != null)
            {
                string secim = cmbNicemleme.SelectedItem.ToString()!.Split(' ')[0];
                int.TryParse(secim, out qAdim);
            }

            try
            {
                int genislik = orijinalBitmap.Width;
                int yukseklik = orijinalBitmap.Height;

                Bitmap kaynak = orijinalBitmap.PixelFormat == PixelFormat.Format24bppRgb
                    ? orijinalBitmap
                    : orijinalBitmap.Clone(new Rectangle(0, 0, genislik, yukseklik), PixelFormat.Format24bppRgb);

                Bitmap sonuc = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);

                Rectangle rect = new Rectangle(0, 0, genislik, yukseklik);
                BitmapData srcData = kaynak.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                BitmapData dstData = sonuc.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

                try
                {
                    int srcStride = srcData.Stride;
                    int dstStride = dstData.Stride;
                    byte[] srcBuffer = new byte[Math.Abs(srcStride) * yukseklik];
                    byte[] dstBuffer = new byte[Math.Abs(dstStride) * yukseklik];

                    System.Runtime.InteropServices.Marshal.Copy(srcData.Scan0, srcBuffer, 0, srcBuffer.Length);

                    for (int y = 0; y < yukseklik; y += adim)
                    {
                        int maxY = Math.Min(y + adim, yukseklik);
                        for (int x = 0; x < genislik; x += adim)
                        {
                            int srcIdx = y * srcStride + x * 3;
                            byte b = srcBuffer[srcIdx];
                            byte g = srcBuffer[srcIdx + 1];
                            byte r = srcBuffer[srcIdx + 2];

                            if (qAdim > 0)
                            {
                                b = Yuvarla(b, qAdim);
                                g = Yuvarla(g, qAdim);
                                r = Yuvarla(r, qAdim);
                            }

                            int maxX = Math.Min(x + adim, genislik);
                            for (int by = y; by < maxY; by++)
                            {
                                int rowOffset = by * dstStride;
                                for (int bx = x; bx < maxX; bx++)
                                {
                                    int dstIdx = rowOffset + bx * 3;
                                    dstBuffer[dstIdx] = b;
                                    dstBuffer[dstIdx + 1] = g;
                                    dstBuffer[dstIdx + 2] = r;
                                }
                            }
                        }
                    }

                    System.Runtime.InteropServices.Marshal.Copy(dstBuffer, 0, dstData.Scan0, dstBuffer.Length);
                }
                finally
                {
                    kaynak.UnlockBits(srcData);
                    sonuc.UnlockBits(dstData);
                    if (!ReferenceEquals(kaynak, orijinalBitmap))
                        kaynak.Dispose();
                }

                Image? eskiGoruntu = picSonuc.Image;
                picSonuc.Image = sonuc;
                picSonuc.SizeMode = PictureBoxSizeMode.Zoom;
                eskiGoruntu?.Dispose();

                string qMetin = qAdim > 0 ? $" | Q:{qAdim}" : "";
                rozetSonuc.MetinGuncelle($"Adım: {adim}px{qMetin}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görüntü işlenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // RENK YUVARLAMA
        private byte Yuvarla(byte deger, int adim)
        {
            int yuvarlanmis = (int)(Math.Round((double)deger / adim) * adim);
            yuvarlanmis = Math.Clamp(yuvarlanmis, 0, 255);
            return (byte)yuvarlanmis;
        }
    }
}