using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace GoruntuIsleme
{
    public partial class Hafta3Odev11 : Form
    {
        private Bitmap orijinalBmp = null;
        private Bitmap islenmisBmp = null;
        private const int KAYDIRMA_PIKSEL = 50; // Köşelerden 50 piksel

        private ModernHapRozet rozetOrijinal;
        private ModernHapRozet rozetKaydirilmis;
        private Label lblKatsayiKart;
        private Label lblAnaliz;

        public Hafta3Odev11()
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
            this.Text = "Hafta 3 - Ödev 11: Açı Olmadan Kaydırma (Shear) ile Döndürme";

            // Designer'daki tüm eski kontrolleri gizle
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Visible = false;
            }

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 3 - Ödev 11 | Açı Kullanmadan 50 px Kaydırma (Shear) ile Döndürme",
                oncekiYazi: "< Ödev 10",
                oncekiTikla: () =>
                {
                    Form odev10 = Application.OpenForms["Hafta3Odev10"];
                    if (odev10 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev10);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev10());
                },
                sonrakiYazi: "Ödev 12 >",
                sonrakiTikla: () =>
                {
                    Form odev12 = Application.OpenForms["Hafta3Odev12"];
                    if (odev12 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev12);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev12());
                }
            );

            // 3. Sağ Kontrol Paneli
            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 290);

            Label lblKontrolBaslik = new Label
            {
                Text = "Shear Döndürme Kontrolleri",
                Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 16),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKontrolBaslik);

            // Resim Seç Butonu
            ModernHapButon btnModernResimSec = FormGezintiYardimcisi.ModernButonOlustur("📁 Resim Seç", true, 252, 38);
            btnModernResimSec.Location = new Point(18, 48);
            btnModernResimSec.Click += btnResimSec_Click;
            pnlSag.Controls.Add(btnModernResimSec);

            // Saat Yönünde (50 px) Butonu
            ModernHapButon btnModernSaatYonu = FormGezintiYardimcisi.ModernButonOlustur("↻ Saat Yönünde (50 px)", true, 252, 40);
            btnModernSaatYonu.Location = new Point(18, 96);
            btnModernSaatYonu.Click += (s, e) => KaydirmaUygula(saatYonu: true);
            pnlSag.Controls.Add(btnModernSaatYonu);

            // Saat Yönü Tersi (50 px) Butonu
            ModernHapButon btnModernSaatTersi = FormGezintiYardimcisi.ModernButonOlustur("↺ Saat Yönü Tersi (50 px)", false, 252, 40);
            btnModernSaatTersi.Location = new Point(18, 144);
            btnModernSaatTersi.Click += (s, e) => KaydirmaUygula(saatYonu: false);
            pnlSag.Controls.Add(btnModernSaatTersi);

            // Sıfırla Butonu
            ModernHapButon btnModernSifirla = FormGezintiYardimcisi.ModernButonOlustur("🔄 Orijinale Sıfırla", false, 252, 36);
            btnModernSifirla.Location = new Point(18, 192);
            btnModernSifirla.Click += btnSifirla_Click;
            pnlSag.Controls.Add(btnModernSifirla);

            // Açık Mavi Matris & Kaydırma Bilgi Kartı
            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, 242),
                boyut: new Size(252, 310),
                icerikEtiketi: out lblKatsayiKart
            );
            lblKatsayiKart.Text =
                "Yöntem & Matris Bilgisi:\n\n" +
                "• Trigonometrik açı (sin/cos) yerine ardışık yatay ve dikey 50 px kaydırma uygulanır.\n\n" +
                "• Eğim = 50.0 / (Max(W, H) / 2.0)\n" +
                "• 1. Adım: X kaydırma (ara bitmap)\n" +
                "• 2. Adım: Y kaydırma (det = 1)\n\n" +
                "• Ekran koordinatlarında CW için üst sağa (+50), sağ aşağı (+50) kaydırılır.";
            pnlSag.Controls.Add(bilgiKarti);

            // 4. Orta Çalışma Alanı (Üst: Orijinal & Kaydırılmış Kartları | Alt: Analiz Şeridi)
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
            anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f));

            // 2 Sütunlu Görüntü Izgarası
            TableLayoutPanel goruntuIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            goruntuIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            goruntuIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            goruntuIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            rozetOrijinal = new ModernHapRozet(); rozetOrijinal.MetinGuncelle("Kaynak");
            rozetKaydirilmis = new ModernHapRozet(); rozetKaydirilmis.MetinGuncelle("50 px Shear");

            MevcutPictureBoxKartaTasi(goruntuIzgara, 0, 0, "Orijinal Resim", picOrijinal, FormGezintiYardimcisi.TemaZemin, rozetOrijinal);
            MevcutPictureBoxKartaTasi(goruntuIzgara, 1, 0, "Kaydırma ile Döndürülmüş Resim (50 px Shear)", picKaydirilmis, FormGezintiYardimcisi.TemaZemin, rozetKaydirilmis);

            // Alt Analiz Şeridi
            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Bir resim seçin ve sağ panelden 'Saat Yönünde' veya 'Saat Yönü Tersi' butonlarıyla 50 px kaydırmalı döndürme uygulayın.",
                out lblAnaliz,
                "50 px Shear"
            );

            anaYerlesim.Controls.Add(goruntuIzgara, 0, 0);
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
            Color zeminRengi,
            ModernHapRozet sagUstRozet)
        {
            ModernKartPanel kart = new ModernKartPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Padding = new Padding(12)
            };

            Panel pnlKartUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.White
            };

            Label lbl = new Label
            {
                Text = baslik,
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(0, 4),
                Font = new Font("Segoe UI Semibold", 9.6f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                BackColor = Color.White
            };
            pnlKartUst.Controls.Add(lbl);

            if (sagUstRozet != null)
            {
                sagUstRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                sagUstRozet.Location = new Point(pnlKartUst.Width - sagUstRozet.Width - 2, 1);
                pnlKartUst.Resize += (s, e) =>
                {
                    sagUstRozet.Location = new Point(pnlKartUst.Width - sagUstRozet.Width - 2, 1);
                };
                pnlKartUst.Controls.Add(sagUstRozet);
                sagUstRozet.BringToFront();
            }

            mevcutPb.Parent?.Controls.Remove(mevcutPb);
            mevcutPb.Visible = true;
            mevcutPb.Dock = DockStyle.Fill;
            mevcutPb.SizeMode = PictureBoxSizeMode.Zoom;
            mevcutPb.BorderStyle = BorderStyle.None;
            mevcutPb.BackColor = zeminRengi;

            kart.Controls.Add(mevcutPb);
            kart.Controls.Add(pnlKartUst);
            tablo.Controls.Add(kart, sutun, satir);
        }

        private void VarsayilanGoruntuyuYukle()
        {
            const string hedefDosya = "hafta3-11.jpg";

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                string kaynakAdi = Array.Find(
                    asm.GetManifestResourceNames(),
                    n => n.EndsWith("." + hedefDosya, StringComparison.OrdinalIgnoreCase)
                      || n.Equals(hedefDosya, StringComparison.OrdinalIgnoreCase));

                if (kaynakAdi == null)
                    return;

                using (Stream stream = asm.GetManifestResourceStream(kaynakAdi))
                using (Bitmap temp = new Bitmap(stream))
                {
                    GoruntuyuHazirla(temp);
                }
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private void GoruntuyuHazirla(Bitmap kaynak)
        {
            orijinalBmp?.Dispose();
            islenmisBmp?.Dispose();
            islenmisBmp = null;

            orijinalBmp = new Bitmap(kaynak);

            if (picOrijinal != null)
            {
                picOrijinal.Image?.Dispose();
                picOrijinal.SizeMode = PictureBoxSizeMode.Zoom;
                picOrijinal.Image = new Bitmap(orijinalBmp);
            }

            if (picKaydirilmis != null)
            {
                picKaydirilmis.Image?.Dispose();
                picKaydirilmis.SizeMode = PictureBoxSizeMode.Zoom;
                picKaydirilmis.Image = new Bitmap(orijinalBmp);
            }

            rozetOrijinal.MetinGuncelle($"{orijinalBmp.Width}×{orijinalBmp.Height}");
            rozetKaydirilmis.MetinGuncelle("Hazır");
            lblAnaliz.Text = $"Resim yüklendi ({orijinalBmp.Width}×{orijinalBmp.Height} px) • Saat yönünde veya tersinde 50 px kaydırma seçiniz.";
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("Kaydırma (Shear) ile Döndürme İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            using (Bitmap temp = new Bitmap(dosyaYolu))
            {
                GoruntuyuHazirla(temp);
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            if (orijinalBmp == null) return;

            if (picKaydirilmis != null)
            {
                picKaydirilmis.Image?.Dispose();
                picKaydirilmis.Image = new Bitmap(orijinalBmp);
            }

            rozetKaydirilmis.MetinGuncelle("Sıfırlandı");
            lblAnaliz.Text = "Resim orijinal konumuna sıfırlandı.";
        }

        private static byte[] BitmapToRgbBuffer(Bitmap bmp, out int stride)
        {
            int w = bmp.Width;
            int h = bmp.Height;
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            stride = Math.Abs(data.Stride);
            byte[] buf = new byte[stride * h];
            Marshal.Copy(data.Scan0, buf, 0, buf.Length);
            bmp.UnlockBits(data);
            return buf;
        }

        private static Bitmap RgbBufferToBitmap(byte[] buf, int w, int h, int stride)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            Marshal.Copy(buf, 0, data.Scan0, buf.Length);
            bmp.UnlockBits(data);
            return bmp;
        }

        // Ardışık Shear (X -> Ara Bitmap -> Y, det = 1)
        private void KaydirmaUygula(bool saatYonu)
        {
            if (orijinalBmp == null)
            {
                MessageBox.Show("Lütfen önce bir resim seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            int w = orijinalBmp.Width;
            int h = orijinalBmp.Height;

            // Ekran koordinatlarında Y aşağı arttığı için CW: üst kenar sağa (+50), sağ kenar aşağı (+50)
            double yon = saatYonu ? 1.0 : -1.0;
            double egim = KAYDIRMA_PIKSEL / (Math.Max(w, h) / 2.0);
            double shx = yon * egim;   // Yatay kayma (üst sağa, alt sola)
            double shy = yon * egim;   // Dikey kayma (sağ aşağı, sol yukarı)

            int pad = KAYDIRMA_PIKSEL * 2;
            int araW = w + pad;
            int araH = h;

            int hedefW = araW;
            int hedefH = h + pad;

            Bitmap kaynak24 = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(kaynak24))
            {
                g.DrawImage(orijinalBmp, 0, 0, w, h);
            }

            byte[] srcBuf = BitmapToRgbBuffer(kaynak24, out int srcStride);
            kaynak24.Dispose();

            // 1. ADIM: X yönünde kaydırma -> ara bitmap
            int araStride = ((araW * 3 + 3) / 4) * 4;
            byte[] araBuf = new byte[araStride * araH];
            for (int i = 0; i < araBuf.Length; i++) araBuf[i] = 255;

            double cxSrc = w / 2.0;
            double cySrc = h / 2.0;
            double cxAra = araW / 2.0;

            Parallel.For(0, araH, y =>
            {
                double dy = y - cySrc;
                int rowDst = y * araStride;

                for (int x = 0; x < araW; x++)
                {
                    double dx = x - cxAra;
                    // Ters X-shear: x' = x + shx * y  =>  x = x' - shx * y
                    int srcX = (int)Math.Round(cxSrc + (dx - shx * dy));
                    int srcY = y;

                    if (srcX >= 0 && srcX < w && srcY >= 0 && srcY < h)
                    {
                        int sIdx = srcY * srcStride + srcX * 3;
                        int dIdx = rowDst + x * 3;
                        araBuf[dIdx] = srcBuf[sIdx];
                        araBuf[dIdx + 1] = srcBuf[sIdx + 1];
                        araBuf[dIdx + 2] = srcBuf[sIdx + 2];
                    }
                }
            });

            // 2. ADIM: Ara bitmap üzerinde Y yönünde kaydırma -> nihai bitmap (det = 1)
            int dstStride = ((hedefW * 3 + 3) / 4) * 4;
            byte[] dstBuf = new byte[dstStride * hedefH];
            for (int i = 0; i < dstBuf.Length; i++) dstBuf[i] = 255;

            double cyAra = araH / 2.0;
            double cyDst = hedefH / 2.0;

            Parallel.For(0, hedefH, y =>
            {
                double dy = y - cyDst;
                int rowDst = y * dstStride;

                for (int x = 0; x < hedefW; x++)
                {
                    double dx = x - cxAra;
                    // Ters Y-shear: y' = y + shy * x  =>  y = y' - shy * x
                    int srcX = x;
                    int srcY = (int)Math.Round(cyAra + (dy - shy * dx));

                    if (srcX >= 0 && srcX < araW && srcY >= 0 && srcY < araH)
                    {
                        int sIdx = srcY * araStride + srcX * 3;
                        int dIdx = rowDst + x * 3;
                        dstBuf[dIdx] = araBuf[sIdx];
                        dstBuf[dIdx + 1] = araBuf[sIdx + 1];
                        dstBuf[dIdx + 2] = araBuf[sIdx + 2];
                    }
                }
            });

            islenmisBmp?.Dispose();
            islenmisBmp = RgbBufferToBitmap(dstBuf, hedefW, hedefH, dstStride);

            if (picKaydirilmis != null)
            {
                picKaydirilmis.Image?.Dispose();
                picKaydirilmis.SizeMode = PictureBoxSizeMode.Zoom;
                picKaydirilmis.Image = new Bitmap(islenmisBmp);
            }

            string yonMetni = saatYonu ? "Saat Yönünde (CW)" : "Saat Yönünün Tersine (CCW)";
            rozetKaydirilmis.MetinGuncelle(saatYonu ? "CW • 50 px" : "CCW • 50 px");

            lblKatsayiKart.Text =
                "Hesaplanan Ardışık Shear Değerleri:\n\n" +
                $"• Yön: {yonMetni}\n" +
                $"• Kaydırma Miktarı: {KAYDIRMA_PIKSEL} px\n" +
                $"• Eğim (tan): {egim:F4}\n" +
                $"• Shx / Shy: {shx:F4} / {shy:F4}\n" +
                "• Determinant (det): 1.0000\n" +
                $"• Çıktı Tuvali: {hedefW} × {hedefH} px";

            lblAnaliz.Text = $"Yön: {yonMetni} • Ardışık Shear (X → Y, det=1) • Eğim = {egim:F4} • Çıktı: {hedefW}×{hedefH} px";
            this.Cursor = Cursors.Default;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            orijinalBmp?.Dispose();
            islenmisBmp?.Dispose();
            base.OnFormClosed(e);
        }
    }
}