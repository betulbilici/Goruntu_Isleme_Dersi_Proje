using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta1Odev4 : Form
    {
        private Bitmap griBitmap = null;
        private byte[,] mozaikMatris = null;
        private int mozaikGenislik = 0;
        private int mozaikYukseklik = 0;
        private int blokBoyutu = 10;

        private ModernHapRozet rozetOrijinal;
        private ModernHapRozet rozetPikselDegeri;
        private Label lblAnaliz;

        public Hafta1Odev4()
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
            this.Text = "Hafta 1 - Ödev 4: Gri Seviye Mozaik ve Koordinat Okuma";

            // Designer'daki eski etiket, buton ve linkleri gizle (aktif kontrolleri taşıyacağız)
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            lblPikselDegeri.Visible = false;
            btnResimSec.Visible = false;
            btnMozaikOlustur.Visible = false;
            lnkGeri.Visible = false;
            lnkOdev5.Visible = false;

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 1 - Ödev 4 | Gri Seviye Mozaik ve f_gray(i, j) Koordinat Okuma",
                oncekiYazi: "< Ödev 3",
                oncekiTikla: () =>
                {
                    Form odev3 = Application.OpenForms["Hafta1Odev3"];
                    if (odev3 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev3);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev3());
                },
                sonrakiYazi: "Ödev 5 >",
                sonrakiTikla: () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta1Odev5())
            );

            // 3. Sağ Kontrol Paneli
            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 290);

            Label lblKontrolBaslik = new Label
            {
                Text = "Mozaik & Koordinat Ayarları",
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

            // Mozaik Boyutu (Adım)
            Label lblAdim = new Label
            {
                Text = "Mozaik Boyutu (Adım):",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 106),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblAdim);

            cmbMozaikBoyut.Parent?.Controls.Remove(cmbMozaikBoyut);
            cmbMozaikBoyut.Location = new Point(18, 128);
            cmbMozaikBoyut.Size = new Size(252, 30);
            cmbMozaikBoyut.Font = new Font("Segoe UI", 9.8f);
            if (cmbMozaikBoyut.Items.Count > 0 && cmbMozaikBoyut.SelectedIndex < 0)
                cmbMozaikBoyut.SelectedIndex = 2;
            pnlSag.Controls.Add(cmbMozaikBoyut);

            // Mozaik Oluştur Butonu
            ModernHapButon btnModernMozaik = FormGezintiYardimcisi.ModernButonOlustur("🧱 Mozaik Oluştur", false, 252, 38);
            btnModernMozaik.Location = new Point(18, 168);
            btnModernMozaik.Click += btnMozaikOlustur_Click;
            pnlSag.Controls.Add(btnModernMozaik);

            // Satır (i) ve Sütun (j) Koordinatları (Yan Yana Düzen)
            Label lblSatir = new Label
            {
                Text = "Satır (i):",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 220),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblSatir);

            numI.Parent?.Controls.Remove(numI);
            numI.Location = new Point(18, 242);
            numI.Size = new Size(118, 30);
            numI.Font = new Font("Segoe UI", 9.8f);
            numI.Minimum = 0;
            numI.Maximum = 9999;
            numI.ValueChanged -= KoordinatDegeriGuncelle;
            numI.ValueChanged += KoordinatDegeriGuncelle;
            pnlSag.Controls.Add(numI);

            Label lblSutun = new Label
            {
                Text = "Sütun (j):",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(152, 220),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblSutun);

            numJ.Parent?.Controls.Remove(numJ);
            numJ.Location = new Point(152, 242);
            numJ.Size = new Size(118, 30);
            numJ.Font = new Font("Segoe UI", 9.8f);
            numJ.Minimum = 0;
            numJ.Maximum = 9999;
            numJ.ValueChanged -= KoordinatDegeriGuncelle;
            numJ.ValueChanged += KoordinatDegeriGuncelle;
            pnlSag.Controls.Add(numJ);

            // Designer'daki pictureBox1 (Slayt/Formül Referans Görseli) varsa sağ panele ekle
            int bilgiKartiY = 288;
            if (pictureBox1 != null && pictureBox1.Image != null)
            {
                ModernKartPanel ornekKart = new ModernKartPanel
                {
                    Location = new Point(18, 286),
                    Size = new Size(252, 125),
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

                bilgiKartiY = 422;
            }

            // Açık Mavi Bilgi Kartı
            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, bilgiKartiY),
                boyut: new Size(252, 185),
                icerikEtiketi: out Label lblBilgi
            );
            lblBilgi.Text =
                "Mozaik & Blok Ortalama:\n\n" +
                "• Gri dönüşüm döngüyle (0.299R + 0.587G + 0.114B) yapılır.\n" +
                "• Kenar blokları kesilmeden ortalamaya dahil edilir.\n" +
                "• Görüntülere tıklayarak veya (i, j) girerek f_gray(i, j) okuyun.";
            pnlSag.Controls.Add(bilgiKarti);

            // 4. Orta Çalışma Alanı (Yan Yana 2 Kart + Alt Analiz Şeridi)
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
                RowCount = 1
            };
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            kartIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            rozetOrijinal = new ModernHapRozet();
            rozetOrijinal.MetinGuncelle("Bekleniyor");

            rozetPikselDegeri = new ModernHapRozet();
            rozetPikselDegeri.MetinGuncelle("f_gray(i,j) = -");

            MevcutPictureBoxKartaTasi(kartIzgara, 0, 0, "Orijinal Gri Seviye Görüntü", picGri, rozetOrijinal);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 0, "Mozaik Görüntü (Seçili Blok İşaretli)", picMozaik, rozetPikselDegeri);

            picGri.Cursor = Cursors.Hand;
            picMozaik.Cursor = Cursors.Hand;
            picGri.MouseClick -= PictureBox_MouseClick;
            picGri.MouseClick += PictureBox_MouseClick;
            picMozaik.MouseClick -= PictureBox_MouseClick;
            picMozaik.MouseClick += PictureBox_MouseClick;

            // Alt Analiz Şeridi
            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Gri seviye mozaik oluşturmak için sağ panelden bir resim seçiniz.",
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
                const string hedefDosya = "lena.png";
                string kaynakAdi = Array.Find(
                    asm.GetManifestResourceNames(),
                    n => n.EndsWith("." + hedefDosya, StringComparison.OrdinalIgnoreCase)
                      || n.Equals(hedefDosya, StringComparison.OrdinalIgnoreCase));

                if (kaynakAdi == null)
                    return;

                using Stream stream = asm.GetManifestResourceStream(kaynakAdi);
                if (stream == null)
                    return;

                using Bitmap yuklenen = new Bitmap(stream);
                GoruntuyuGriyeCevirVeYukle(yuklenen);
            }
            catch
            {
                // Kaynak bulunamazsa form boş açılır
            }
        }

        private Bitmap ManuelGriyeCevir(Bitmap renkliBmp)
        {
            int genislik = renkliBmp.Width;
            int yukseklik = renkliBmp.Height;

            Bitmap kaynak = renkliBmp.PixelFormat == PixelFormat.Format24bppRgb
                ? renkliBmp
                : renkliBmp.Clone(new Rectangle(0, 0, genislik, yukseklik), PixelFormat.Format24bppRgb);

            Bitmap griBmp = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            Rectangle rect = new Rectangle(0, 0, genislik, yukseklik);

            BitmapData srcData = kaynak.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = griBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int srcStride = srcData.Stride;
                int dstStride = dstData.Stride;
                byte[] srcBuf = new byte[Math.Abs(srcStride) * yukseklik];
                byte[] dstBuf = new byte[Math.Abs(dstStride) * yukseklik];

                System.Runtime.InteropServices.Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);

                for (int y = 0; y < yukseklik; y++)
                {
                    int srcRow = y * srcStride;
                    int dstRow = y * dstStride;
                    for (int x = 0; x < genislik; x++)
                    {
                        int idx = srcRow + x * 3;
                        byte b = srcBuf[idx];
                        byte g = srcBuf[idx + 1];
                        byte r = srcBuf[idx + 2];

                        double griDeger = (0.299 * r) + (0.587 * g) + (0.114 * b);
                        byte ton = (byte)Math.Clamp(Math.Round(griDeger), 0, 255);

                        dstBuf[idx] = ton;
                        dstBuf[idx + 1] = ton;
                        dstBuf[idx + 2] = ton;
                    }
                }

                System.Runtime.InteropServices.Marshal.Copy(dstBuf, 0, dstData.Scan0, dstBuf.Length);
            }
            finally
            {
                kaynak.UnlockBits(srcData);
                griBmp.UnlockBits(dstData);
                if (!ReferenceEquals(kaynak, renkliBmp))
                    kaynak.Dispose();
            }

            return griBmp;
        }

        private void GoruntuyuGriyeCevirVeYukle(Bitmap yuklenen)
        {
            Bitmap eskiGri = griBitmap;
            griBitmap = ManuelGriyeCevir(yuklenen);

            Image eskiPicGri = picGri.Image;
            picGri.Image = (Bitmap)griBitmap.Clone();
            eskiPicGri?.Dispose();
            eskiGri?.Dispose();

            mozaikMatris = null;
            mozaikGenislik = 0;
            mozaikYukseklik = 0;

            Image eskiPicMozaik = picMozaik.Image;
            picMozaik.Image = null;
            eskiPicMozaik?.Dispose();

            rozetOrijinal.MetinGuncelle($"{griBitmap.Width} × {griBitmap.Height}");
            rozetPikselDegeri.MetinGuncelle("f_gray(i,j) = -");
            lblAnaliz.Text = $"Görüntü yüklendi ({griBitmap.Width}×{griBitmap.Height} px) • Adım boyutunu seçip 'Mozaik Oluştur' butonuna tıklayınız.";
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("Gri Seviye Mozaik İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            try
            {
                using Bitmap yuklenen = new Bitmap(dosyaYolu);
                GoruntuyuGriyeCevirVeYukle(yuklenen);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenemedi:\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMozaikOlustur_Click(object sender, EventArgs e)
        {
            if (griBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir resim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            blokBoyutu = 10;
            if (cmbMozaikBoyut.SelectedItem != null)
            {
                int.TryParse(cmbMozaikBoyut.SelectedItem.ToString(), out blokBoyutu);
                if (blokBoyutu <= 0) blokBoyutu = 1;
            }

            int genislik = griBitmap.Width;
            int yukseklik = griBitmap.Height;

            // Sağ/alt kenar kesilmesin diye tavan bölmesi ile tüm blokları kapsa
            mozaikGenislik = (genislik + blokBoyutu - 1) / blokBoyutu;
            mozaikYukseklik = (yukseklik + blokBoyutu - 1) / blokBoyutu;

            if (mozaikGenislik <= 0 || mozaikYukseklik <= 0) return;

            mozaikMatris = new byte[mozaikYukseklik, mozaikGenislik];

            Rectangle rect = new Rectangle(0, 0, genislik, yukseklik);
            BitmapData srcData = griBitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            try
            {
                int stride = srcData.Stride;
                byte[] srcBuf = new byte[Math.Abs(stride) * yukseklik];
                System.Runtime.InteropServices.Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);

                for (int i = 0; i < mozaikYukseklik; i++)
                {
                    int baslangicY = i * blokBoyutu;
                    int bitisY = Math.Min(baslangicY + blokBoyutu, yukseklik);

                    for (int j = 0; j < mozaikGenislik; j++)
                    {
                        int baslangicX = j * blokBoyutu;
                        int bitisX = Math.Min(baslangicX + blokBoyutu, genislik);

                        long toplamGri = 0;
                        int sayac = 0;

                        for (int y = baslangicY; y < bitisY; y++)
                        {
                            int row = y * stride;
                            for (int x = baslangicX; x < bitisX; x++)
                            {
                                toplamGri += srcBuf[row + x * 3];
                                sayac++;
                            }
                        }

                        mozaikMatris[i, j] = (byte)(toplamGri / Math.Max(1, sayac));
                    }
                }
            }
            finally
            {
                griBitmap.UnlockBits(srcData);
            }

            numI.Maximum = Math.Max(0, mozaikYukseklik - 1);
            numJ.Maximum = Math.Max(0, mozaikGenislik - 1);
            numI.Value = Math.Min(numI.Value, numI.Maximum);
            numJ.Value = Math.Min(numJ.Value, numJ.Maximum);

            KoordinatDegeriGuncelle(null, EventArgs.Empty);
        }

        private void PictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (griBitmap == null) return;

            PictureBox pb = sender as PictureBox;
            if (pb?.Image == null) return;

            if (!ZoomPikselKoordinatiBul(pb, e.Location, out int px, out int py))
                return;

            if (mozaikMatris == null)
                btnMozaikOlustur_Click(sender, EventArgs.Empty);

            if (mozaikMatris == null) return;

            int i = Math.Clamp(py / blokBoyutu, 0, mozaikYukseklik - 1);
            int j = Math.Clamp(px / blokBoyutu, 0, mozaikGenislik - 1);

            numI.Value = i;
            numJ.Value = j;
            KoordinatDegeriGuncelle(null, EventArgs.Empty);
        }

        private bool ZoomPikselKoordinatiBul(PictureBox pb, Point tikNoktasi, out int imgX, out int imgY)
        {
            imgX = 0;
            imgY = 0;

            int imgW = pb.Image.Width;
            int imgH = pb.Image.Height;
            int boxW = pb.ClientSize.Width;
            int boxH = pb.ClientSize.Height;
            if (imgW <= 0 || imgH <= 0 || boxW <= 0 || boxH <= 0) return false;

            float scale = Math.Min((float)boxW / imgW, (float)boxH / imgH);
            float drawW = imgW * scale;
            float drawH = imgH * scale;
            float offsetX = (boxW - drawW) / 2f;
            float offsetY = (boxH - drawH) / 2f;

            if (tikNoktasi.X < offsetX || tikNoktasi.X >= offsetX + drawW ||
                tikNoktasi.Y < offsetY || tikNoktasi.Y >= offsetY + drawH)
                return false;

            imgX = Math.Clamp((int)((tikNoktasi.X - offsetX) / scale), 0, imgW - 1);
            imgY = Math.Clamp((int)((tikNoktasi.Y - offsetY) / scale), 0, imgH - 1);
            return true;
        }

        private void KoordinatDegeriGuncelle(object sender, EventArgs e)
        {
            if (mozaikMatris == null || griBitmap == null) return;

            int i = (int)numI.Value;
            int j = (int)numJ.Value;

            if (i < 0 || j < 0 || i >= mozaikYukseklik || j >= mozaikGenislik) return;

            byte deger = mozaikMatris[i, j];

            rozetPikselDegeri.MetinGuncelle($"f_gray({i},{j}) = {deger}");
            lblAnaliz.Text = $"Adım: {blokBoyutu}×{blokBoyutu} • Mozaik Boyutu: {mozaikGenislik}×{mozaikYukseklik} • Seçilen Piksel Değeri: f_gray({i}, {j}) = {deger}";

            int imgW = griBitmap.Width;
            int imgH = griBitmap.Height;

            Bitmap kucukMozaik = new Bitmap(mozaikGenislik, mozaikYukseklik, PixelFormat.Format24bppRgb);
            Rectangle kRect = new Rectangle(0, 0, mozaikGenislik, mozaikYukseklik);
            BitmapData kData = kucukMozaik.LockBits(kRect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int kStride = kData.Stride;
                byte[] kBuf = new byte[Math.Abs(kStride) * mozaikYukseklik];
                for (int r = 0; r < mozaikYukseklik; r++)
                {
                    int row = r * kStride;
                    for (int c = 0; c < mozaikGenislik; c++)
                    {
                        byte v = mozaikMatris[r, c];
                        int idx = row + c * 3;
                        kBuf[idx] = v;
                        kBuf[idx + 1] = v;
                        kBuf[idx + 2] = v;
                    }
                }
                System.Runtime.InteropServices.Marshal.Copy(kBuf, 0, kData.Scan0, kBuf.Length);
            }
            finally
            {
                kucukMozaik.UnlockBits(kData);
            }

            Bitmap renkliGosterim = new Bitmap(imgW, imgH, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(renkliGosterim))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(kucukMozaik, 0, 0, imgW, imgH);

                int x = j * blokBoyutu;
                int y = i * blokBoyutu;
                int rectW = Math.Max(1, Math.Min(blokBoyutu, imgW - x));
                int rectH = Math.Max(1, Math.Min(blokBoyutu, imgH - y));
                int merkezX = x + (rectW / 2);
                int merkezY = y + (rectH / 2);

                int kalinlik = Math.Max(2, imgW / 300);
                int nisanBoyu = Math.Max(18, imgW / 35);

                using Pen kirmiziKalem = new Pen(Color.Red, kalinlik);
                g.DrawRectangle(kirmiziKalem, x, y, rectW, rectH);
                g.DrawLine(kirmiziKalem, Math.Max(0, merkezX - nisanBoyu), merkezY, Math.Min(imgW - 1, merkezX + nisanBoyu), merkezY);
                g.DrawLine(kirmiziKalem, merkezX, Math.Max(0, merkezY - nisanBoyu), merkezX, Math.Min(imgH - 1, merkezY + nisanBoyu));
            }
            kucukMozaik.Dispose();

            Image eskiPicMozaik = picMozaik.Image;
            picMozaik.Image = renkliGosterim;
            eskiPicMozaik?.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            griBitmap?.Dispose();
            griBitmap = null;
            base.OnFormClosed(e);
        }
    }
}