using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace GoruntuIsleme
{
    public partial class Hafta3Odev2 : Form
    {
        // Dışarı taşan piksellerin kaybolmaması için tutulan dizi yapısı
        private struct PikselBilgi
        {
            public int X;
            public int Y;
            public Color Renk;
        }

        private Bitmap orijinalBmp = null;
        private Bitmap aktifShearBmp = null;

        private PikselBilgi[] orijinalPikselDizisi = null;
        private PikselBilgi[] pikselDizisi = null;
        private int orijinalGenislik = 0;
        private int orijinalYukseklik = 0;

        private int resimGenisligi = 0;
        private int resimYuksekligi = 0;

        // Eğme katsayıları (görsel/raporlama amaçlı)
        private double egmeKatsayisiX = 0.0;
        private double egmeKatsayisiY = 0.0;

        // Fare ile kenarlardan tutma takibi
        private enum KenarTipi { Yok, Ust, Alt, Sol, Sag }
        private KenarTipi secilenKenar = KenarTipi.Yok;
        private KenarTipi sonSabitKenar = KenarTipi.Alt;
        private Point fareBaslangicKonum;
        private double baslangicKatsayiX = 0.0;
        private double baslangicKatsayiY = 0.0;

        private ModernHapRozet rozetTuval;
        private ModernSurgu surguShx;
        private ModernSurgu surguShy;
        private Label lblValShx;
        private Label lblValShy;
        private Label lblFormulKart;
        private Label lblAnaliz;

        public Hafta3Odev2()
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
            this.Text = "Hafta 3 - Ödev 2: İnteraktif Resim Eğme / Kaydırma (Shear)";

            // Designer'daki tüm eski kontrolleri gizle
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Visible = false;
            }

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 3 - Ödev 2 | İnteraktif Resim Eğme / Kaydırma (Shear Dönüşümü)",
                oncekiYazi: "< Ödev 1",
                oncekiTikla: () =>
                {
                    Form odev1 = Application.OpenForms["Hafta3Odev1"];
                    if (odev1 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev1);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev1());
                },
                sonrakiYazi: "Ödev 3 >",
                sonrakiTikla: () =>
                {
                    Form odev3 = Application.OpenForms["Hafta3Odev3"];
                    if (odev3 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev3);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev3());
                }
            );

            // 3. Sağ Kontrol Paneli
            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 300);

            Label lblKontrolBaslik = new Label
            {
                Text = "Shear (Eğme) Kontrolleri",
                Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 16),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKontrolBaslik);

            // Resim Seç & Sıfırla Butonları
            ModernHapButon btnModernResimSec = FormGezintiYardimcisi.ModernButonOlustur("📁 Resim Seç", true, 132, 38);
            btnModernResimSec.Location = new Point(18, 46);
            btnModernResimSec.Click += btnResimSec_Click;
            pnlSag.Controls.Add(btnModernResimSec);

            ModernHapButon btnModernSifirla = FormGezintiYardimcisi.ModernButonOlustur("🔄 Sıfırla", false, 122, 38);
            btnModernSifirla.Location = new Point(158, 46);
            btnModernSifirla.Click += btnSifirla_Click;
            pnlSag.Controls.Add(btnModernSifirla);

            // Fare ile Kenardan Tut & Sürükle Seçeneği
            rbFareyleSurukle.Parent?.Controls.Remove(rbFareyleSurukle);
            rbFareyleSurukle.Visible = true;
            rbFareyleSurukle.Checked = true;
            rbFareyleSurukle.Location = new Point(18, 96);
            rbFareyleSurukle.Font = new Font("Segoe UI Semibold", 9.3f, FontStyle.Bold);
            rbFareyleSurukle.ForeColor = FormGezintiYardimcisi.KoyuYazi;
            rbFareyleSurukle.Text = "Fare ile Kenardan Tut & Sürükle";
            pnlSag.Controls.Add(rbFareyleSurukle);

            // Yatay Eğme (Shx) Sürgüsü (-120 ile +120 arası -> -1.20 ile +1.20)
            surguShx = SurguEkle(pnlSag, "Yatay Eğme (Shx)", -120, 120, 0, 134, out lblValShx, (val) =>
            {
                double yeniShx = val / 100.0;
                double deltaShx = yeniShx - egmeKatsayisiX;
                egmeKatsayisiX = yeniShx;
                lblValShx.Text = $"{egmeKatsayisiX:F2}";

                if (Math.Abs(deltaShx) > 1e-6)
                    ShearUygulaVeGuncelle(deltaShx, 0.0, KenarTipi.Alt);

                BilgiMetniniGuncelle();
                picCanvas.Invalidate();
            });

            // Dikey Eğme (Shy) Sürgüsü
            surguShy = SurguEkle(pnlSag, "Dikey Eğme (Shy)", -120, 120, 0, 192, out lblValShy, (val) =>
            {
                double yeniShy = val / 100.0;
                double deltaShy = yeniShy - egmeKatsayisiY;
                egmeKatsayisiY = yeniShy;
                lblValShy.Text = $"{egmeKatsayisiY:F2}";

                if (Math.Abs(deltaShy) > 1e-6)
                    ShearUygulaVeGuncelle(0.0, deltaShy, KenarTipi.Sol);

                BilgiMetniniGuncelle();
                picCanvas.Invalidate();
            });

            // Açık Mavi Formül ve Piksel Dizisi Kartı
            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, 256),
                boyut: new Size(262, 310),
                icerikEtiketi: out lblFormulKart
            );
            lblFormulKart.Text =
                "Ters Eşleme (Piksel Dizisi):\n" +
                "• Üst/Alt Sabit: x' = x + shx·(H - 1 - y)\n" +
                "• Sol/Sağ Sabit: y' = y + shy·(W - 1 - x)\n\n" +
                "Kullanım:\n" +
                "• Kenar tutamaçlarını sürükleyerek ardışık shear uygulayın.\n" +
                "• Her adımda piksel koordinat/renk dizisi güncellenir.";
            pnlSag.Controls.Add(bilgiKarti);

            // 4. Orta Çalışma Alanı (Üst: Ana Tuval Kartı | Alt: Analiz Şeridi)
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

            // Tuval Kartı
            ModernKartPanel tuvalKart = new ModernKartPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Padding = new Padding(12)
            };

            Panel pnlTuvalUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.White
            };

            Label lblTuvalBaslik = new Label
            {
                Text = "Ana Tuval (Kenar Tutamaçlarını Sürükleyerek Eğme Uygulayın)",
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(0, 4),
                Font = new Font("Segoe UI Semibold", 9.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            pnlTuvalUst.Controls.Add(lblTuvalBaslik);

            rozetTuval = new ModernHapRozet();
            rozetTuval.MetinGuncelle("Shx: 0.00 | Shy: 0.00");
            rozetTuval.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rozetTuval.Location = new Point(pnlTuvalUst.Width - rozetTuval.Width - 2, 1);
            pnlTuvalUst.Resize += (s, e) =>
            {
                rozetTuval.Location = new Point(pnlTuvalUst.Width - rozetTuval.Width - 2, 1);
            };
            pnlTuvalUst.Controls.Add(rozetTuval);

            picCanvas.Parent?.Controls.Remove(picCanvas);
            picCanvas.Visible = true;
            picCanvas.Dock = DockStyle.Fill;
            picCanvas.BorderStyle = BorderStyle.None;
            picCanvas.BackColor = Color.FromArgb(241, 245, 249);
            picCanvas.MouseDown -= PicCanvas_MouseDown;
            picCanvas.MouseMove -= PicCanvas_MouseMove;
            picCanvas.MouseUp -= PicCanvas_MouseUp;
            picCanvas.Paint -= PicCanvas_Paint;

            picCanvas.MouseDown += PicCanvas_MouseDown;
            picCanvas.MouseMove += PicCanvas_MouseMove;
            picCanvas.MouseUp += PicCanvas_MouseUp;
            picCanvas.Paint += PicCanvas_Paint;

            tuvalKart.Controls.Add(picCanvas);
            tuvalKart.Controls.Add(pnlTuvalUst);

            // Alt Analiz Şeridi
            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Lütfen bir resim seçip kenarlardaki tutamaçlardan sürükleyin veya sürgüleri hareket ettirin.",
                out lblAnaliz,
                "Shear Dönüşümü"
            );

            anaYerlesim.Controls.Add(tuvalKart, 0, 0);
            anaYerlesim.Controls.Add(altSerit, 0, 1);
            pnlOrta.Controls.Add(anaYerlesim);

            this.Controls.Add(pnlOrta);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, pnlOrta);
        }

        private ModernSurgu SurguEkle(
            Panel pnl,
            string baslik,
            int min,
            int max,
            int deger,
            int y,
            out Label lblDeger,
            Action<int> degistiginde)
        {
            Label lblAd = new Label
            {
                Text = baslik,
                Location = new Point(18, y),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            pnl.Controls.Add(lblAd);

            lblDeger = new Label
            {
                Text = $"{deger / 100.0:F2}",
                Location = new Point(215, y),
                Size = new Size(65, 18),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };
            pnl.Controls.Add(lblDeger);

            ModernSurgu surgu = new ModernSurgu
            {
                Minimum = min,
                Maximum = max,
                Value = deger,
                Location = new Point(18, y + 20),
                Size = new Size(262, 24)
            };
            surgu.Scroll += (s, e) => degistiginde?.Invoke(surgu.Value);
            pnl.Controls.Add(surgu);
            return surgu;
        }

        private void VarsayilanGoruntuyuYukle()
        {
            const string hedefDosya = "hafta3-2.jpg";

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
                    BitmapiHazirlaVeDiziyiDoldur(temp);
                }
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private void BitmapiHazirlaVeDiziyiDoldur(Bitmap kaynak)
        {
            orijinalBmp?.Dispose();
            aktifShearBmp?.Dispose();

            int hedefW = kaynak.Width;
            int hedefH = kaynak.Height;
            if (hedefW > 400 || hedefH > 400)
            {
                double oran = Math.Min(350.0 / hedefW, 350.0 / hedefH);
                hedefW = Math.Max(1, (int)(hedefW * oran));
                hedefH = Math.Max(1, (int)(hedefH * oran));
            }

            orijinalBmp = new Bitmap(hedefW, hedefH, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(orijinalBmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(kaynak, 0, 0, hedefW, hedefH);
            }

            orijinalGenislik = hedefW;
            orijinalYukseklik = hedefH;
            resimGenisligi = hedefW;
            resimYuksekligi = hedefH;

            orijinalPikselDizisi = BitmapToPikselDizisi(orijinalBmp);
            pikselDizisi = (PikselBilgi[])orijinalPikselDizisi.Clone();
            aktifShearBmp = PikselDizisiToBitmap(pikselDizisi, resimGenisligi, resimYuksekligi);

            egmeKatsayisiX = 0.0;
            egmeKatsayisiY = 0.0;
            sonSabitKenar = KenarTipi.Alt;
            surguShx.Value = 0;
            surguShy.Value = 0;
            lblValShx.Text = "0.00";
            lblValShy.Text = "0.00";

            BilgiMetniniGuncelle();
            picCanvas.Invalidate();
        }

        private PikselBilgi[] BitmapToPikselDizisi(Bitmap bmp)
        {
            int w = bmp.Width;
            int h = bmp.Height;
            PikselBilgi[] dizi = new PikselBilgi[w * h];

            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = Math.Abs(data.Stride);
                byte[] buffer = new byte[stride * h];
                Marshal.Copy(data.Scan0, buffer, 0, buffer.Length);

                int idx = 0;
                for (int y = 0; y < h; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int p = row + x * 4;
                        byte b = buffer[p];
                        byte g = buffer[p + 1];
                        byte r = buffer[p + 2];
                        byte a = buffer[p + 3];

                        dizi[idx++] = new PikselBilgi
                        {
                            X = x,
                            Y = y,
                            Renk = Color.FromArgb(a, r, g, b)
                        };
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(data);
            }

            return dizi;
        }

        private Bitmap PikselDizisiToBitmap(PikselBilgi[] dizi, int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = Math.Abs(data.Stride);
                byte[] buffer = new byte[stride * h];

                for (int i = 0; i < dizi.Length; i++)
                {
                    var pk = dizi[i];
                    if (pk.X < 0 || pk.X >= w || pk.Y < 0 || pk.Y >= h) continue;
                    int p = pk.Y * stride + pk.X * 4;
                    buffer[p] = pk.Renk.B;
                    buffer[p + 1] = pk.Renk.G;
                    buffer[p + 2] = pk.Renk.R;
                    buffer[p + 3] = pk.Renk.A;
                }

                Marshal.Copy(buffer, 0, data.Scan0, buffer.Length);
            }
            finally
            {
                bmp.UnlockBits(data);
            }

            return bmp;
        }

        // Ters eşleme ile gerçek piksel dizisi tabanlı shear (birikimli / ardışık eğme destekli)
        private void ShearUygulaVeGuncelle(double dShx, double dShy, KenarTipi tutulanKenar)
        {
            if (pikselDizisi == null || resimGenisligi <= 0 || resimYuksekligi <= 0) return;

            int w = resimGenisligi;
            int h = resimYuksekligi;

            // Tutulan kenarın karşı kenarı sabit kalır
            KenarTipi sabitKenar;
            if (tutulanKenar == KenarTipi.Ust) sabitKenar = KenarTipi.Alt;
            else if (tutulanKenar == KenarTipi.Alt) sabitKenar = KenarTipi.Ust;
            else if (tutulanKenar == KenarTipi.Sol) sabitKenar = KenarTipi.Sag;
            else if (tutulanKenar == KenarTipi.Sag) sabitKenar = KenarTipi.Sol;
            else sabitKenar = sonSabitKenar;

            sonSabitKenar = sabitKenar;

            // Kaynak pikselleri hızlı erişim için 2D/düz matrise al
            Color[,] kaynakGrid = new Color[h, w];
            for (int i = 0; i < pikselDizisi.Length; i++)
            {
                var pk = pikselDizisi[i];
                if (pk.X >= 0 && pk.X < w && pk.Y >= 0 && pk.Y < h)
                    kaynakGrid[pk.Y, pk.X] = pk.Renk;
            }

            // İleri eşleme ile hedef sınırlarını (taşan pikseller dahil) bul
            double minX = 0, maxX = w - 1;
            double minY = 0, maxY = h - 1;

            PointF[] koseler =
            {
                new PointF(0, 0),
                new PointF(w - 1, 0),
                new PointF(w - 1, h - 1),
                new PointF(0, h - 1)
            };

            foreach (var k in koseler)
            {
                double x = k.X;
                double y = k.Y;

                if (Math.Abs(dShx) > 1e-6)
                {
                    double dyRef = (sabitKenar == KenarTipi.Alt) ? (h - 1 - y) : y;
                    x = x + dShx * dyRef;
                }
                if (Math.Abs(dShy) > 1e-6)
                {
                    double dxRef = (sabitKenar == KenarTipi.Sag) ? (w - 1 - x) : x;
                    y = y + dShy * dxRef;
                }

                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }

            int offsetX = (int)Math.Floor(minX);
            int offsetY = (int)Math.Floor(minY);
            int yeniW = Math.Max(1, (int)Math.Ceiling(maxX) - offsetX + 1);
            int yeniH = Math.Max(1, (int)Math.Ceiling(maxY) - offsetY + 1);

            // Çok büyük taşmalarda bellek şişmesini sınırla
            if (yeniW > 1400) yeniW = 1400;
            if (yeniH > 1400) yeniH = 1400;

            PikselBilgi[] yeniDizi = new PikselBilgi[yeniW * yeniH];
            int idx = 0;

            // Ters eşleme döngüsü: hedef (xHedef, yHedef) -> kaynak (xKaynak, yKaynak)
            for (int yHedef = 0; yHedef < yeniH; yHedef++)
            {
                double yWorld = yHedef + offsetY;
                for (int xHedef = 0; xHedef < yeniW; xHedef++)
                {
                    double xWorld = xHedef + offsetX;

                    double xKaynak = xWorld;
                    double yKaynak = yWorld;

                    if (Math.Abs(dShy) > 1e-6)
                    {
                        double dxRef = (sabitKenar == KenarTipi.Sag) ? (w - 1 - xKaynak) : xKaynak;
                        yKaynak = yKaynak - dShy * dxRef;
                    }

                    if (Math.Abs(dShx) > 1e-6)
                    {
                        double dyRef = (sabitKenar == KenarTipi.Alt) ? (h - 1 - yKaynak) : yKaynak;
                        xKaynak = xKaynak - dShx * dyRef;
                    }

                    int sx = (int)Math.Round(xKaynak);
                    int sy = (int)Math.Round(yKaynak);

                    Color renk = (sx >= 0 && sx < w && sy >= 0 && sy < h)
                        ? kaynakGrid[sy, sx]
                        : Color.Transparent;

                    yeniDizi[idx++] = new PikselBilgi
                    {
                        X = xHedef,
                        Y = yHedef,
                        Renk = renk
                    };
                }
            }

            pikselDizisi = yeniDizi;
            resimGenisligi = yeniW;
            resimYuksekligi = yeniH;

            Bitmap yeniBmp = PikselDizisiToBitmap(pikselDizisi, resimGenisligi, resimYuksekligi);
            aktifShearBmp?.Dispose();
            aktifShearBmp = yeniBmp;
        }

        // 1. Resim Seçme ve Tüm Pikselleri Diziye Kaydetme
        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("Eğme (Shear) Dönüşümü İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            using (Bitmap temp = new Bitmap(dosyaYolu))
            {
                BitmapiHazirlaVeDiziyiDoldur(temp);
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            if (orijinalPikselDizisi == null) return;

            resimGenisligi = orijinalGenislik;
            resimYuksekligi = orijinalYukseklik;
            pikselDizisi = (PikselBilgi[])orijinalPikselDizisi.Clone();

            aktifShearBmp?.Dispose();
            aktifShearBmp = PikselDizisiToBitmap(pikselDizisi, resimGenisligi, resimYuksekligi);

            egmeKatsayisiX = 0.0;
            egmeKatsayisiY = 0.0;
            sonSabitKenar = KenarTipi.Alt;
            surguShx.Value = 0;
            surguShy.Value = 0;
            lblValShx.Text = "0.00";
            lblValShy.Text = "0.00";

            BilgiMetniniGuncelle();
            picCanvas.Invalidate();
        }

        // 2. Fare Olayları: Kenarları Yakalama ve Ardışık (Kümülatif) Shear
        private void PicCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (pikselDizisi == null || (rbFareyleSurukle != null && !rbFareyleSurukle.Checked)) return;

            secilenKenar = HangiKenarUzerinde(e.Location);
            if (secilenKenar != KenarTipi.Yok)
            {
                fareBaslangicKonum = e.Location;
                baslangicKatsayiX = egmeKatsayisiX;
                baslangicKatsayiY = egmeKatsayisiY;
            }
        }

        private void PicCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (pikselDizisi == null || (rbFareyleSurukle != null && !rbFareyleSurukle.Checked))
            {
                picCanvas.Cursor = Cursors.Default;
                return;
            }

            KenarTipi k = HangiKenarUzerinde(e.Location);
            if (k == KenarTipi.Ust || k == KenarTipi.Alt)
                picCanvas.Cursor = Cursors.SizeWE;
            else if (k == KenarTipi.Sol || k == KenarTipi.Sag)
                picCanvas.Cursor = Cursors.SizeNS;
            else if (secilenKenar == KenarTipi.Yok)
                picCanvas.Cursor = Cursors.Default;

            if (e.Button == MouseButtons.Left && secilenKenar != KenarTipi.Yok)
            {
                int dx = e.X - fareBaslangicKonum.X;
                int dy = e.Y - fareBaslangicKonum.Y;

                double yeniShx = egmeKatsayisiX;
                double yeniShy = egmeKatsayisiY;

                if (secilenKenar == KenarTipi.Ust)
                    yeniShx = baslangicKatsayiX + ((double)dx / Math.Max(1, resimYuksekligi));
                else if (secilenKenar == KenarTipi.Alt)
                    yeniShx = baslangicKatsayiX - ((double)dx / Math.Max(1, resimYuksekligi));
                else if (secilenKenar == KenarTipi.Sag)
                    yeniShy = baslangicKatsayiY + ((double)dy / Math.Max(1, resimGenisligi));
                else if (secilenKenar == KenarTipi.Sol)
                    yeniShy = baslangicKatsayiY - ((double)dy / Math.Max(1, resimGenisligi));

                yeniShx = Math.Clamp(yeniShx, -1.2, 1.2);
                yeniShy = Math.Clamp(yeniShy, -1.2, 1.2);

                double deltaX = yeniShx - egmeKatsayisiX;
                double deltaY = yeniShy - egmeKatsayisiY;

                if (Math.Abs(deltaX) > 1e-6 || Math.Abs(deltaY) > 1e-6)
                {
                    ShearUygulaVeGuncelle(deltaX, deltaY, secilenKenar);
                    egmeKatsayisiX = yeniShx;
                    egmeKatsayisiY = yeniShy;
                    fareBaslangicKonum = e.Location;
                    baslangicKatsayiX = egmeKatsayisiX;
                    baslangicKatsayiY = egmeKatsayisiY;
                }

                surguShx.Value = Math.Clamp((int)Math.Round(egmeKatsayisiX * 100), surguShx.Minimum, surguShx.Maximum);
                surguShy.Value = Math.Clamp((int)Math.Round(egmeKatsayisiY * 100), surguShy.Minimum, surguShy.Maximum);
                lblValShx.Text = $"{egmeKatsayisiX:F2}";
                lblValShy.Text = $"{egmeKatsayisiY:F2}";

                BilgiMetniniGuncelle();
                picCanvas.Invalidate();
            }
        }

        private void PicCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            secilenKenar = KenarTipi.Yok;
        }

        private void BilgiMetniniGuncelle()
        {
            rozetTuval?.MetinGuncelle($"Shx: {egmeKatsayisiX:F2} | Shy: {egmeKatsayisiY:F2}");

            if (pikselDizisi == null)
            {
                lblAnaliz.Text = "Lütfen bir resim seçiniz.";
                return;
            }

            string sabitEtiket = sonSabitKenar == KenarTipi.Alt ? "y = H - 1 (Alt)"
                : sonSabitKenar == KenarTipi.Ust ? "y = 0 (Üst)"
                : sonSabitKenar == KenarTipi.Sol ? "x = 0 (Sol)" : "x = W - 1 (Sağ)";

            lblFormulKart.Text =
                "Ters Eşleme (Piksel Dizisi):\n" +
                $"• Yatay: x' = x {(egmeKatsayisiX >= 0 ? "+" : "-")} {Math.Abs(egmeKatsayisiX):F2}·(H-1-y)\n" +
                $"• Dikey: y' = y {(egmeKatsayisiY >= 0 ? "+" : "-")} {Math.Abs(egmeKatsayisiY):F2}·(W-1-x)\n" +
                $"• Sabit Kenar: {sabitEtiket}\n\n" +
                $"Dizideki Piksel: {pikselDizisi.Length:N0} ({resimGenisligi}×{resimYuksekligi} px)";

            lblAnaliz.Text = $"Shx = {egmeKatsayisiX:F2}, Shy = {egmeKatsayisiY:F2} • Sabit: {sabitEtiket} • Dizi: {resimGenisligi}×{resimYuksekligi}";
        }

        private KenarTipi HangiKenarUzerinde(Point p)
        {
            if (resimGenisligi <= 0 || resimYuksekligi <= 0) return KenarTipi.Yok;

            int ox = (picCanvas.Width - resimGenisligi) / 2;
            int oy = (picCanvas.Height - resimYuksekligi) / 2;

            PointF pUst = new PointF(ox + resimGenisligi / 2f, oy);
            PointF pAlt = new PointF(ox + resimGenisligi / 2f, oy + resimYuksekligi);
            PointF pSol = new PointF(ox, oy + resimYuksekligi / 2f);
            PointF pSag = new PointF(ox + resimGenisligi, oy + resimYuksekligi / 2f);

            int tol = 18;
            if (Math.Abs(p.X - pUst.X) <= tol && Math.Abs(p.Y - pUst.Y) <= tol) return KenarTipi.Ust;
            if (Math.Abs(p.X - pAlt.X) <= tol && Math.Abs(p.Y - pAlt.Y) <= tol) return KenarTipi.Alt;
            if (Math.Abs(p.X - pSol.X) <= tol && Math.Abs(p.Y - pSol.Y) <= tol) return KenarTipi.Sol;
            if (Math.Abs(p.X - pSag.X) <= tol && Math.Abs(p.Y - pSag.Y) <= tol) return KenarTipi.Sag;

            return KenarTipi.Yok;
        }

        // 3. Orijinal Mavi Kutu + Piksel Dizisinden Üretilen Eğilmiş Resim ve Tutamaç Çizimi
        private void PicCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen pIzgara = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                for (int x = 0; x < picCanvas.Width; x += 40)
                    g.DrawLine(pIzgara, x, 0, x, picCanvas.Height);
                for (int y = 0; y < picCanvas.Height; y += 40)
                    g.DrawLine(pIzgara, 0, y, picCanvas.Width, y);
            }

            if (pikselDizisi == null || aktifShearBmp == null || orijinalBmp == null) return;

            int refX = (picCanvas.Width - orijinalGenislik) / 2;
            int refY = (picCanvas.Height - orijinalYukseklik) / 2;

            // 1. Orijinal Mavi Çerçeve (Sabit Referans Dikdörtgen)
            Rectangle orijinalKutu = new Rectangle(refX, refY, orijinalGenislik, orijinalYukseklik);
            using (Pen pMavi = new Pen(Color.FromArgb(14, 165, 233), 1.5f))
            {
                g.DrawRectangle(pMavi, orijinalKutu);
            }

            // 2. Piksel Dizisinden Üretilen Eğilmiş Bitmap
            int ox = (picCanvas.Width - resimGenisligi) / 2;
            int oy = (picCanvas.Height - resimYuksekligi) / 2;
            Rectangle hedefKutu = new Rectangle(ox, oy, resimGenisligi, resimYuksekligi);

            using (HatchBrush damaBrush = new HatchBrush(HatchStyle.LargeCheckerBoard, Color.White, Color.Gainsboro))
            {
                g.FillRectangle(damaBrush, hedefKutu);
            }

            g.DrawImage(aktifShearBmp, hedefKutu);

            // 3. Çerçeve ve Kenar Tutamaçları
            using (Pen cercevePen = new Pen(Color.FromArgb(30, 41, 59), 1.4f))
            {
                g.DrawRectangle(cercevePen, hedefKutu);
            }

            PointF ustOrta = new PointF(ox + resimGenisligi / 2f, oy);
            PointF altOrta = new PointF(ox + resimGenisligi / 2f, oy + resimYuksekligi);
            PointF solOrta = new PointF(ox, oy + resimYuksekligi / 2f);
            PointF sagOrta = new PointF(ox + resimGenisligi, oy + resimYuksekligi / 2f);
            PointF merkezNokta = new PointF(ox + resimGenisligi / 2f, oy + resimYuksekligi / 2f);

            PointF[] siyahTutamaclar = { ustOrta, altOrta, solOrta, sagOrta, merkezNokta };

            int k = 8;
            using (Brush bSiyah = new SolidBrush(Color.FromArgb(15, 23, 42)))
            using (Pen pBeyaz = new Pen(Color.White, 1.3f))
            {
                foreach (var pt in siyahTutamaclar)
                {
                    RectangleF r = new RectangleF(pt.X - k / 2f, pt.Y - k / 2f, k, k);
                    g.FillRectangle(bSiyah, r);
                    g.DrawRectangle(pBeyaz, r.X, r.Y, r.Width, r.Height);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            orijinalBmp?.Dispose();
            aktifShearBmp?.Dispose();
            base.OnFormClosed(e);
        }
    }
}