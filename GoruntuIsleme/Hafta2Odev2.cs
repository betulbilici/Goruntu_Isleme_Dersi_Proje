using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace GoruntuIsleme
{
    public partial class Hafta2Odev2 : Form
    {
        private Bitmap orijinalBmp = null;
        private int[] histGri = new int[256];
        private int[] histR = new int[256];
        private int[] histG = new int[256];
        private int[] histB = new int[256];

        private ModernHapRozet rozetGiris;
        private ModernHapRozet rozetCikis;
        private ModernHapRozet rozetAralik;

        // Gri mod sürgüleri (2 adet)
        private Panel pnlGriKontrol;
        private ModernSurgu surguMin, surguMax;
        private Label lblMinDeger, lblMaxDeger;

        // RGB mod panelleri, histogramları ve sürgüleri (3 histogram + 6 sürgü)
        private TableLayoutPanel pnlRgbKontrol;
        private PictureBox picHistR, picHistG, picHistB;
        private TrackBar surguRMin, surguRMax, surguGMin, surguGMax, surguBMin, surguBMax;
        private Label lblRMin, lblRMax, lblGMin, lblGMax, lblBMin, lblBMax;

        // Histogram kartı içi kapsayıcı
        private Panel pnlHistogramIcerik;
        private Label lblAnaliz;
        private bool senkronizeDegisiyor = false;

        public Hafta2Odev2()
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
            this.Text = "Hafta 2 - Ödev 2: Aralık Eşikleme (Thresholding) ve Histogram Analizi";

            foreach (Control ctrl in this.Controls)
                ctrl.Visible = false;

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 2 - Ödev 2 | Aralık Eşikleme (Min - Max Thresholding) ve Histogram",
                oncekiYazi: "< Ödev 1",
                oncekiTikla: () =>
                {
                    Form odev1 = Application.OpenForms["Hafta2Odev1"];
                    if (odev1 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev1);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta2Odev1());
                },
                sonrakiYazi: "Ödev 3 >",
                sonrakiTikla: () => FormGezintiYardimcisi.FormGecisYap(this, new Hafta2Odev3())
            );

            // 3. Sağ Kontrol Paneli
            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 270);

            Label lblKontrolBaslik = new Label
            {
                Text = "Eşikleme Parametreleri",
                Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 18),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKontrolBaslik);

            ModernHapButon btnModernResimSec = FormGezintiYardimcisi.ModernButonOlustur("📁 Resim Seç", true, 234, 40);
            btnModernResimSec.Location = new Point(18, 52);
            btnModernResimSec.Click += btnResimSec_Click;
            pnlSag.Controls.Add(btnModernResimSec);

            Label lblMod = new Label
            {
                Text = "Eşikleme Modu:",
                Font = new Font("Segoe UI Semibold", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 106),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblMod);

            cmbMod.Parent?.Controls.Remove(cmbMod);
            cmbMod.Visible = true;
            cmbMod.Location = new Point(18, 128);
            cmbMod.Size = new Size(234, 32);
            cmbMod.Font = new Font("Segoe UI", 9.5f);
            cmbMod.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbMod.Items.Count == 0)
            {
                cmbMod.Items.Add("Gri-Ton Eşikleme");
                cmbMod.Items.Add("Renkli Eşikleme (RGB)");
            }
            cmbMod.SelectedIndex = 0;
            cmbMod.SelectedIndexChanged -= CmbMod_SelectedIndexChanged;
            cmbMod.SelectedIndexChanged += CmbMod_SelectedIndexChanged;
            pnlSag.Controls.Add(cmbMod);

            ModernHapButon btnSifirla = FormGezintiYardimcisi.ModernButonOlustur("🔄 Varsayılan [50 - 200]", false, 234, 36);
            btnSifirla.Location = new Point(18, 174);
            btnSifirla.Click += (s, e) => VarsayilanEsikleriAyarla();
            pnlSag.Controls.Add(btnSifirla);

            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, 224),
                boyut: new Size(234, 270),
                icerikEtiketi: out Label lblBilgi
            );
            lblBilgi.Text =
                "Aralık Eşikleme Kuralı:\n\n" +
                "• Gri: Y = 0.299R + 0.587G + 0.114B\n" +
                "• Min ≤ değer ≤ Max ise korunur, dışındaysa 0 yapılır.\n" +
                "• RGB modda R, G, B için 3 ayrı histogram ve 6 sürgü aktif olur.";
            pnlSag.Controls.Add(bilgiKarti);

            // 4. Orta Çalışma Alanı
            Panel pnlOrta = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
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
                ColumnCount = 3,
                RowCount = 1
            };
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
            kartIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            kartIzgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            rozetGiris = new ModernHapRozet();
            rozetGiris.MetinGuncelle("Bekleniyor");

            rozetCikis = new ModernHapRozet();
            rozetCikis.MetinGuncelle("Gri-Ton");

            rozetAralik = new ModernHapRozet();
            rozetAralik.MetinGuncelle("[50 - 200]");

            MevcutPictureBoxKartaTasi(kartIzgara, 0, 0, "Orijinal Görüntü", picGiris, FormGezintiYardimcisi.TemaZemin, rozetGiris);
            MevcutPictureBoxKartaTasi(kartIzgara, 1, 0, "Eşiklenmiş Sonuç", picCikis, FormGezintiYardimcisi.TemaZemin, rozetCikis);

            // 3. Kart: Histogram + Mod bazlı sürgüler
            ModernKartPanel histKart = new ModernKartPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Padding = new Padding(12)
            };

            Panel pnlHistUst = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Color.White };
            pnlHistUst.Controls.Add(new Label
            {
                Text = "Histogram Grafiği",
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(0, 4),
                Font = new Font("Segoe UI Semibold", 9.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                BackColor = Color.White
            });
            rozetAralik.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rozetAralik.Location = new Point(pnlHistUst.Width - rozetAralik.Width - 2, 2);
            pnlHistUst.Resize += (s, e) => rozetAralik.Location = new Point(pnlHistUst.Width - rozetAralik.Width - 2, 2);
            pnlHistUst.Controls.Add(rozetAralik);
            rozetAralik.BringToFront();

            pnlHistogramIcerik = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            GriVeRgbKontrolleriniOlustur();
            pnlHistogramIcerik.Controls.Add(pnlRgbKontrol);
            pnlHistogramIcerik.Controls.Add(pnlGriKontrol);

            histKart.Controls.Add(pnlHistogramIcerik);
            histKart.Controls.Add(pnlHistUst);
            kartIzgara.Controls.Add(histKart, 2, 0);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Aralık eşikleme ve histogram grafiğini incelemek için sağ panelden bir resim seçiniz.",
                out lblAnaliz,
                "Hazır"
            );

            anaYerlesim.Controls.Add(kartIzgara, 0, 0);
            anaYerlesim.Controls.Add(altSerit, 0, 1);
            pnlOrta.Controls.Add(anaYerlesim);

            this.Controls.Add(pnlOrta);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, pnlOrta);

            ModGorunumunuGuncelle();
        }

        private void GriVeRgbKontrolleriniOlustur()
        {
            // --- GRI MOD: 1 Histogram + 2 Sürgü ---
            pnlGriKontrol = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            Panel pnlGriSurguAlt = new Panel { Dock = DockStyle.Bottom, Height = 108, BackColor = Color.White, Padding = new Padding(0, 6, 0, 0) };
            Panel pMin = FormGezintiYardimcisi.KartAltSurguPaneliOlustur("Alt Eşik (Min): 50", "0 .. 255", 0, 255, 50, out surguMin, out lblMinDeger);
            pMin.Dock = DockStyle.Top;
            Panel pMax = FormGezintiYardimcisi.KartAltSurguPaneliOlustur("Üst Eşik (Max): 200", "0 .. 255", 0, 255, 200, out surguMax, out lblMaxDeger);
            pMax.Dock = DockStyle.Top;
            pnlGriSurguAlt.Controls.Add(pMax);
            pnlGriSurguAlt.Controls.Add(pMin);

            surguMin.Scroll += (s, e) => GriEsikDegisti(true);
            surguMax.Scroll += (s, e) => GriEsikDegisti(false);

            picHistogram.Parent?.Controls.Remove(picHistogram);
            picHistogram.Visible = true;
            picHistogram.Dock = DockStyle.Fill;
            picHistogram.SizeMode = PictureBoxSizeMode.StretchImage;
            picHistogram.BackColor = Color.FromArgb(15, 23, 42);
            picHistogram.Resize += (s, e) => GriHistogramCiz();

            pnlGriKontrol.Controls.Add(picHistogram);
            pnlGriKontrol.Controls.Add(pnlGriSurguAlt);

            // --- RGB MOD: 3 Ayrı Histogram + Her Birinin Altında 2'şer Sürgü (Toplam 6 Sürgü) ---
            pnlRgbKontrol = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White
            };
            for (int i = 0; i < 3; i++)
                pnlRgbKontrol.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));

            pnlRgbKontrol.Controls.Add(KanalBlokuOlustur("R", Color.FromArgb(220, 38, 38), out picHistR, out surguRMin, out surguRMax, out lblRMin, out lblRMax), 0, 0);
            pnlRgbKontrol.Controls.Add(KanalBlokuOlustur("G", Color.FromArgb(22, 163, 74), out picHistG, out surguGMin, out surguGMax, out lblGMin, out lblGMax), 0, 1);
            pnlRgbKontrol.Controls.Add(KanalBlokuOlustur("B", Color.FromArgb(37, 99, 235), out picHistB, out surguBMin, out surguBMax, out lblBMin, out lblBMax), 0, 2);

            surguRMin.Scroll += (s, e) => RgbEsikDegisti();
            surguRMax.Scroll += (s, e) => RgbEsikDegisti();
            surguGMin.Scroll += (s, e) => RgbEsikDegisti();
            surguGMax.Scroll += (s, e) => RgbEsikDegisti();
            surguBMin.Scroll += (s, e) => RgbEsikDegisti();
            surguBMax.Scroll += (s, e) => RgbEsikDegisti();
        }

        private Panel KanalBlokuOlustur(
            string kanalAdi,
            Color etiketRengi,
            out PictureBox histPb,
            out TrackBar sMin,
            out TrackBar sMax,
            out Label lMin,
            out Label lMax)
        {
            Panel blok = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 2, 0, 4), BackColor = Color.White };

            TableLayoutPanel surguIzgara = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.White
            };
            surguIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            surguIzgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            Panel solHucre = KompaktSurguKutusu($"{kanalAdi} Min: 50", etiketRengi, 0, 255, 50, out sMin, out lMin);
            Panel sagHucre = KompaktSurguKutusu($"{kanalAdi} Max: 200", etiketRengi, 0, 255, 200, out sMax, out lMax);

            surguIzgara.Controls.Add(solHucre, 0, 0);
            surguIzgara.Controls.Add(sagHucre, 1, 0);

            histPb = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 23, 42),
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            histPb.Resize += (s, e) => RgbHistogramlariCiz();

            blok.Controls.Add(histPb);
            blok.Controls.Add(surguIzgara);
            return blok;
        }

        private Panel KompaktSurguKutusu(
            string baslik,
            Color vurgu,
            int min,
            int max,
            int deger,
            out TrackBar surgu,
            out Label etiket)
        {
            Panel p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 1, 6, 0), BackColor = Color.White };

            etiket = new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 17,
                Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
                ForeColor = vurgu,
                BackColor = Color.White
            };

            surgu = new TrackBar
            {
                Dock = DockStyle.Fill,
                Minimum = min,
                Maximum = max,
                Value = deger,
                TickStyle = TickStyle.None,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            p.Controls.Add(surgu);
            p.Controls.Add(etiket);
            return p;
        }

        private void MevcutPictureBoxKartaTasi(
            TableLayoutPanel tablo,
            int sutun,
            int satir,
            string baslik,
            PictureBox mevcutPb,
            Color zeminRengi,
            ModernHapRozet sagUstRozet = null)
        {
            ModernKartPanel kart = new ModernKartPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Padding = new Padding(12)
            };

            Panel pnlKartUst = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Color.White };
            pnlKartUst.Controls.Add(new Label
            {
                Text = baslik,
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(0, 4),
                Font = new Font("Segoe UI Semibold", 9.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                BackColor = Color.White
            });

            if (sagUstRozet != null)
            {
                sagUstRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                sagUstRozet.Location = new Point(pnlKartUst.Width - sagUstRozet.Width - 2, 2);
                pnlKartUst.Resize += (s, e) => sagUstRozet.Location = new Point(pnlKartUst.Width - sagUstRozet.Width - 2, 2);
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

        private void VarsayilanEsikleriAyarla()
        {
            senkronizeDegisiyor = true;
            surguMin.Value = 50; surguMax.Value = 200;
            surguRMin.Value = 50; surguRMax.Value = 200;
            surguGMin.Value = 50; surguGMax.Value = 200;
            surguBMin.Value = 50; surguBMax.Value = 200;
            senkronizeDegisiyor = false;

            lblMinDeger.Text = "Alt Eşik (Min): 50";
            lblMaxDeger.Text = "Üst Eşik (Max): 200";
            EtiketleriGuncelleRgb();
            RozetAralikGuncelle();

            HistogramlariCiz();
            EsiklemeUygula();
        }

        private void EtiketleriGuncelleRgb()
        {
            lblRMin.Text = $"R Min: {surguRMin.Value}";
            lblRMax.Text = $"R Max: {surguRMax.Value}";
            lblGMin.Text = $"G Min: {surguGMin.Value}";
            lblGMax.Text = $"G Max: {surguGMax.Value}";
            lblBMin.Text = $"B Min: {surguBMin.Value}";
            lblBMax.Text = $"B Max: {surguBMax.Value}";
        }

        private void RozetAralikGuncelle()
        {
            if (cmbMod.SelectedIndex == 0)
                rozetAralik?.MetinGuncelle($"[{surguMin.Value}-{surguMax.Value}]");
            else
                rozetAralik?.MetinGuncelle("RGB [R,G,B]");
        }

        private void ModGorunumunuGuncelle()
        {
            bool griMod = cmbMod.SelectedIndex == 0;
            pnlGriKontrol.Visible = griMod;
            pnlRgbKontrol.Visible = !griMod;
            rozetCikis?.MetinGuncelle(griMod ? "Gri-Ton" : "RGB");
            RozetAralikGuncelle();
            HistogramlariCiz();
        }

        private void CmbMod_SelectedIndexChanged(object sender, EventArgs e)
        {
            ModGorunumunuGuncelle();
            VarsayilanGoruntuyuYukle();
        }

        private void GriEsikDegisti(bool minDegisti)
        {
            if (senkronizeDegisiyor) return;
            if (surguMin.Value > surguMax.Value)
            {
                if (minDegisti) surguMax.Value = surguMin.Value;
                else surguMin.Value = surguMax.Value;
            }
            lblMinDeger.Text = $"Alt Eşik (Min): {surguMin.Value}";
            lblMaxDeger.Text = $"Üst Eşik (Max): {surguMax.Value}";
            RozetAralikGuncelle();

            GriHistogramCiz();
            EsiklemeUygula();
        }

        private void RgbEsikDegisti()
        {
            if (senkronizeDegisiyor) return;
            if (surguRMin.Value > surguRMax.Value) surguRMax.Value = surguRMin.Value;
            if (surguGMin.Value > surguGMax.Value) surguGMax.Value = surguGMin.Value;
            if (surguBMin.Value > surguBMax.Value) surguBMax.Value = surguBMin.Value;

            EtiketleriGuncelleRgb();
            RozetAralikGuncelle();

            RgbHistogramlariCiz();
            EsiklemeUygula();
        }

        private void VarsayilanGoruntuyuYukle()
        {
            bool griMod = cmbMod.SelectedIndex == 0;
            string hedefDosya = griMod ? "hafta2-2-gri.jpg" : "hafta2-2.jpg";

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
                using (Bitmap okunan = new Bitmap(stream))
                {
                    if (okunan.Width <= 0 || okunan.Height <= 0) return;

                    orijinalBmp?.Dispose();
                    orijinalBmp = Format24RgbKopya(okunan);

                    GoruntuyuHazirlaVeIsle();
                }
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private static Bitmap Format24RgbKopya(Image kaynak)
        {
            Bitmap kopya = new Bitmap(kaynak.Width, kaynak.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(kopya))
            {
                g.DrawImage(kaynak, 0, 0, kaynak.Width, kaynak.Height);
            }
            return kopya;
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("Eşikleme ve Histogram İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            try
            {
                using (Image okunan = Image.FromFile(dosyaYolu))
                {
                    orijinalBmp?.Dispose();
                    orijinalBmp = Format24RgbKopya(okunan);
                }
            }
            catch
            {
                MessageBox.Show("Resim yüklenemedi!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GoruntuyuHazirlaVeIsle();
        }

        private void GoruntuyuHazirlaVeIsle()
        {
            picGiris.Image?.Dispose();
            picGiris.Image = (Bitmap)orijinalBmp.Clone();
            rozetGiris.MetinGuncelle($"{orijinalBmp.Width}×{orijinalBmp.Height}");

            HistogramlariHesapla();
            HistogramlariCiz();
            EsiklemeUygula();
        }

        private void HistogramlariHesapla()
        {
            if (orijinalBmp == null) return;
            Array.Clear(histGri, 0, 256);
            Array.Clear(histR, 0, 256);
            Array.Clear(histG, 0, 256);
            Array.Clear(histB, 0, 256);

            int w = orijinalBmp.Width;
            int h = orijinalBmp.Height;
            BitmapData data = orijinalBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                int stride = Math.Abs(data.Stride);
                byte[] buf = new byte[stride * h];
                Marshal.Copy(data.Scan0, buf, 0, buf.Length);

                for (int y = 0; y < h; y++)
                {
                    int satir = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = satir + x * 3;
                        byte b = buf[idx];
                        byte g = buf[idx + 1];
                        byte r = buf[idx + 2];

                        histB[b]++;
                        histG[g]++;
                        histR[r]++;

                        byte gri = (byte)Math.Clamp(Math.Round(0.299 * r + 0.587 * g + 0.114 * b), 0, 255);
                        histGri[gri]++;
                    }
                }
            }
            finally
            {
                orijinalBmp.UnlockBits(data);
            }
        }

        private void HistogramlariCiz()
        {
            if (cmbMod.SelectedIndex == 0)
                GriHistogramCiz();
            else
                RgbHistogramlariCiz();
        }

        private void GriHistogramCiz()
        {
            if (picHistogram == null || orijinalBmp == null) return;
            int w = Math.Max(256, picHistogram.ClientSize.Width);
            int h = Math.Max(100, picHistogram.ClientSize.Height);
            picHistogram.Image?.Dispose();
            picHistogram.Image = TekHistogramBitmap(w, h, histGri, surguMin.Value, surguMax.Value, Color.FromArgb(250, 204, 21));
        }

        private void RgbHistogramlariCiz()
        {
            if (orijinalBmp == null) return;

            if (picHistR != null)
            {
                int w = Math.Max(256, picHistR.ClientSize.Width);
                int h = Math.Max(60, picHistR.ClientSize.Height);
                picHistR.Image?.Dispose();
                picHistR.Image = TekHistogramBitmap(w, h, histR, surguRMin.Value, surguRMax.Value, Color.FromArgb(248, 113, 113));
            }
            if (picHistG != null)
            {
                int w = Math.Max(256, picHistG.ClientSize.Width);
                int h = Math.Max(60, picHistG.ClientSize.Height);
                picHistG.Image?.Dispose();
                picHistG.Image = TekHistogramBitmap(w, h, histG, surguGMin.Value, surguGMax.Value, Color.FromArgb(74, 222, 128));
            }
            if (picHistB != null)
            {
                int w = Math.Max(256, picHistB.ClientSize.Width);
                int h = Math.Max(60, picHistB.ClientSize.Height);
                picHistB.Image?.Dispose();
                picHistB.Image = TekHistogramBitmap(w, h, histB, surguBMin.Value, surguBMax.Value, Color.FromArgb(96, 165, 250));
            }
        }

        private Bitmap TekHistogramBitmap(int w, int h, int[] veri, int minT, int maxT, Color aktifRenk)
        {
            Bitmap bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(15, 23, 42));

                int maxSayi = 1;
                for (int i = 0; i < 256; i++)
                    if (veri[i] > maxSayi) maxSayi = veri[i];

                using (Pen penAktif = new Pen(aktifRenk, 1.5f))
                using (Pen penPasif = new Pen(Color.FromArgb(100, 116, 139), 1f))
                {
                    for (int i = 0; i < 256; i++)
                    {
                        float x = (float)i / 255f * (w - 1);
                        float barBoyu = ((float)veri[i] / maxSayi) * (h - 10);
                        Pen p = (i >= minT && i <= maxT) ? penAktif : penPasif;
                        g.DrawLine(p, x, h - 1, x, h - 1 - barBoyu);
                    }
                }

                using (Pen penSinir = new Pen(Color.FromArgb(239, 68, 68), 1.8f))
                {
                    float xMin = (float)minT / 255f * (w - 1);
                    float xMax = (float)maxT / 255f * (w - 1);
                    g.DrawLine(penSinir, xMin, 0, xMin, h);
                    g.DrawLine(penSinir, xMax, 0, xMax, h);
                }
            }
            return bmp;
        }

        private void EsiklemeUygula()
        {
            if (orijinalBmp == null) return;

            bool griMod = (cmbMod != null && cmbMod.SelectedIndex == 0);
            int w = orijinalBmp.Width;
            int h = orijinalBmp.Height;
            Bitmap sonucBmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData srcData = orijinalBmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sonucBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int stride = Math.Abs(srcData.Stride);
                int byteSayisi = stride * h;
                byte[] src = new byte[byteSayisi];
                byte[] dst = new byte[byteSayisi];
                Marshal.Copy(srcData.Scan0, src, 0, byteSayisi);

                if (griMod)
                {
                    int minT = surguMin.Value;
                    int maxT = surguMax.Value;

                    for (int y = 0; y < h; y++)
                    {
                        int satir = y * stride;
                        for (int x = 0; x < w; x++)
                        {
                            int idx = satir + x * 3;
                            byte gri = (byte)Math.Clamp(Math.Round(0.299 * src[idx + 2] + 0.587 * src[idx + 1] + 0.114 * src[idx]), 0, 255);
                            byte cikis = (gri >= minT && gri <= maxT) ? gri : (byte)0;
                            dst[idx] = cikis;
                            dst[idx + 1] = cikis;
                            dst[idx + 2] = cikis;
                        }
                    }

                    if (lblAnaliz != null)
                        lblAnaliz.Text = $"Mod: Gri-Ton Eşikleme • Aralık: [{minT} - {maxT}] • Boyut: {w}×{h} px";
                }
                else
                {
                    int rMin = surguRMin.Value, rMax = surguRMax.Value;
                    int gMin = surguGMin.Value, gMax = surguGMax.Value;
                    int bMin = surguBMin.Value, bMax = surguBMax.Value;

                    for (int y = 0; y < h; y++)
                    {
                        int satir = y * stride;
                        for (int x = 0; x < w; x++)
                        {
                            int idx = satir + x * 3;
                            byte b = (src[idx] >= bMin && src[idx] <= bMax) ? src[idx] : (byte)0;
                            byte g = (src[idx + 1] >= gMin && src[idx + 1] <= gMax) ? src[idx + 1] : (byte)0;
                            byte r = (src[idx + 2] >= rMin && src[idx + 2] <= rMax) ? src[idx + 2] : (byte)0;
                            dst[idx] = b;
                            dst[idx + 1] = g;
                            dst[idx + 2] = r;
                        }
                    }

                    if (lblAnaliz != null)
                        lblAnaliz.Text = $"Mod: Renkli (RGB) • R[{rMin}-{rMax}] G[{gMin}-{gMax}] B[{bMin}-{bMax}] • {w}×{h} px";
                }

                Marshal.Copy(dst, 0, dstData.Scan0, byteSayisi);
            }
            finally
            {
                orijinalBmp.UnlockBits(srcData);
                sonucBmp.UnlockBits(dstData);
            }

            picCikis.Image?.Dispose();
            picCikis.Image = sonucBmp;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            orijinalBmp?.Dispose();
            base.OnFormClosed(e);
        }
    }
}