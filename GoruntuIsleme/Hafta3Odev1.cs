using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta3Odev1 : Form
    {
        private Bitmap? orijinalBitmap;
        private Bitmap? guncelBitmap;
        private Bitmap? tasinmisTuvalBitmap;

        private double goruntuOlcegi = 1.0;
        private Rectangle cizilenResimDikdortgeni = Rectangle.Empty;

        // Taşıma koordinatları (Resmin Canvas üzerindeki konumu)
        private Point resimKonum = new Point(40, 30);

        // a) Tıklayarak taşıma için noktalar
        private Point? ilkTikNokta = null;
        private Point? ikinciTikNokta = null;

        // b) Basılı tutarak taşıma (Drag & Drop) kontrolü
        private bool surukleniyor = false;
        private Point suruklemeBaslangicFare;
        private Point suruklemeBaslangicResim;

        private ModernHapRozet rozetTuval;
        private ModernSurgu surguAci;
        private Label lblValAci;
        private Label lblAnaliz;

        public Hafta3Odev1()
        {
            InitializeComponent();
            ModernArayuzuUygula();
            VarsayilanGoruntuyuYukle();
        }

        private void ModernArayuzuUygula()
        {
            FormGezintiYardimcisi.FormuHazirla(this);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Text = "Hafta 3 - Ödev 1: Resim Taşıma ve Açılı Aynalama";

            foreach (Control ctrl in this.Controls)
            {
                ctrl.Visible = false;
            }

            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 3 - Ödev 1 | Resim Taşıma (2 Nokta / Sürükleme) ve Açılı Aynalama",
                oncekiYazi: "< Hafta 2",
                oncekiTikla: () =>
                {
                    Form h2 = Application.OpenForms["Hafta2Odev10"];
                    if (h2 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, h2);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta2Odev10());
                },
                sonrakiYazi: "Ödev 2 >",
                sonrakiTikla: () =>
                {
                    Form odev2 = Application.OpenForms["Hafta3Odev2"];
                    if (odev2 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev2);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev2());
                }
            );

            Panel pnlSag = FormGezintiYardimcisi.SagKontrolPaneliOlustur(this, 300);

            Label lblKontrolBaslik = new Label
            {
                Text = "Taşıma & Aynalama",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi,
                Location = new Point(18, 16),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblKontrolBaslik);

            ModernHapButon btnModernResimSec = FormGezintiYardimcisi.ModernButonOlustur("📁 Resim Seç", true, 132, 38);
            btnModernResimSec.Location = new Point(18, 46);
            btnModernResimSec.Click += btnResimSec_Click;
            pnlSag.Controls.Add(btnModernResimSec);

            ModernHapButon btnModernSifirla = FormGezintiYardimcisi.ModernButonOlustur("🔄 Sıfırla", false, 122, 38);
            btnModernSifirla.Location = new Point(158, 46);
            btnModernSifirla.Click += btnSifirla_Click;
            pnlSag.Controls.Add(btnModernSifirla);

            ModernKartPanel modKart = new ModernKartPanel
            {
                Location = new Point(18, 94),
                Size = new Size(262, 124),
                Padding = new Padding(10)
            };

            Label lblModBaslik = new Label
            {
                Text = "İşlem Modu Seçimi",
                Location = new Point(12, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };
            modKart.Controls.Add(lblModBaslik);

            rbTiklayarakTasi.Parent?.Controls.Remove(rbTiklayarakTasi);
            rbTiklayarakTasi.Visible = true;
            rbTiklayarakTasi.Location = new Point(12, 32);
            rbTiklayarakTasi.Font = new Font("Segoe UI", 9.1f, FontStyle.Bold);
            rbTiklayarakTasi.ForeColor = FormGezintiYardimcisi.KoyuYazi;
            rbTiklayarakTasi.Text = "a) Tıklayarak Taşıma (2 Nokta)";
            rbTiklayarakTasi.Checked = true;
            rbTiklayarakTasi.CheckedChanged += (s, e) => { ilkTikNokta = null; ikinciTikNokta = null; TuvaliCiz(); };
            modKart.Controls.Add(rbTiklayarakTasi);

            rbSurukleTasi.Parent?.Controls.Remove(rbSurukleTasi);
            rbSurukleTasi.Visible = true;
            rbSurukleTasi.Location = new Point(12, 60);
            rbSurukleTasi.Font = new Font("Segoe UI", 9.1f, FontStyle.Bold);
            rbSurukleTasi.ForeColor = FormGezintiYardimcisi.KoyuYazi;
            rbSurukleTasi.Text = "b) Basılı Tutup Sürükleme";
            rbSurukleTasi.CheckedChanged += (s, e) => { ilkTikNokta = null; ikinciTikNokta = null; TuvaliCiz(); };
            modKart.Controls.Add(rbSurukleTasi);

            rbAynala.Parent?.Controls.Remove(rbAynala);
            rbAynala.Visible = true;
            rbAynala.Location = new Point(12, 88);
            rbAynala.Font = new Font("Segoe UI", 9.1f, FontStyle.Bold);
            rbAynala.ForeColor = FormGezintiYardimcisi.KoyuYazi;
            rbAynala.Text = "c) Açılı Aynalama (Formül)";
            rbAynala.CheckedChanged += (s, e) => { ilkTikNokta = null; ikinciTikNokta = null; TuvaliCiz(); };
            modKart.Controls.Add(rbAynala);

            pnlSag.Controls.Add(modKart);

            Label lblAciBaslik = new Label
            {
                Text = "Ayna Ekseni Açısı (θ)",
                Location = new Point(18, 232),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            pnlSag.Controls.Add(lblAciBaslik);

            lblValAci = new Label
            {
                Text = "45°",
                Location = new Point(220, 232),
                Size = new Size(60, 18),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuMaviYazi
            };
            pnlSag.Controls.Add(lblValAci);

            surguAci = new ModernSurgu
            {
                Minimum = 0,
                Maximum = 180,
                Value = 45,
                Location = new Point(18, 252),
                Size = new Size(262, 24)
            };
            surguAci.Scroll += (s, e) =>
            {
                lblValAci.Text = $"{surguAci.Value}°";
                TuvaliCiz();
            };
            pnlSag.Controls.Add(surguAci);

            ModernHapButon btnModernAynala = FormGezintiYardimcisi.ModernButonOlustur("🪞 Aynalamayı Uygula (Formül)", true, 262, 38);
            btnModernAynala.Location = new Point(18, 286);
            btnModernAynala.Click += btnAynala_Click;
            pnlSag.Controls.Add(btnModernAynala);

            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(18, 334),
                boyut: new Size(262, 285),
                icerikEtiketi: out Label lblAciklamaKart
            );
            lblAciklamaKart.Text =
                "Açılı Aynalama Çıkarılışı:\n" +
                "1) Merkeze ötele: T(-x0,-y0)\n" +
                "2) θ yansıt: R(-θ)·F·R(θ)\n" +
                "3) Geri ötele: T(+x0,+y0)\n" +
                "Δ = (x2-x0)sinθ - (y2-y0)cosθ\n" +
                "x1 = x2 - 2Δsinθ, y1 = y2 + 2Δcosθ\n" +
                "Taşıma: x2=x1+Tx, y2=y1+Ty";
            pnlSag.Controls.Add(bilgiKarti);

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
                Text = "İnteraktif Çalışma Tuvali (Öteleme & Açılı Simetri)",
                UseMnemonic = false,
                AutoSize = true,
                Location = new Point(0, 4),
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = FormGezintiYardimcisi.KoyuYazi
            };
            pnlTuvalUst.Controls.Add(lblTuvalBaslik);

            rozetTuval = new ModernHapRozet();
            rozetTuval.MetinGuncelle("Konum: (40, 30)");
            rozetTuval.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rozetTuval.Location = new Point(Math.Max(0, pnlTuvalUst.Width - rozetTuval.Width - 2), 1);
            pnlTuvalUst.Resize += (s, e) =>
            {
                rozetTuval.Location = new Point(Math.Max(0, pnlTuvalUst.Width - rozetTuval.Width - 2), 1);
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
            picCanvas.Resize += (s, e) =>
            {
                if (guncelBitmap != null)
                {
                    VarsayilanOlcegiHesapla();
                    PikselBazliTasi(resimKonum.X, resimKonum.Y);
                    TuvaliCiz();
                }
            };

            tuvalKart.Controls.Add(picCanvas);
            tuvalKart.Controls.Add(pnlTuvalUst);

            ModernKartPanel altSerit = FormGezintiYardimcisi.AltAnalizSeridiOlustur(
                "Lütfen bir resim seçin ve sağ panelden işlem modunu (Tıklayarak Taşıma, Sürükleme veya Açılı Aynalama) belirleyin.",
                out lblAnaliz,
                "Geometrik Dönüşüm"
            );

            anaYerlesim.Controls.Add(tuvalKart, 0, 0);
            anaYerlesim.Controls.Add(altSerit, 0, 1);
            pnlOrta.Controls.Add(anaYerlesim);

            this.Controls.Add(pnlOrta);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlSag, pnlOrta);
        }

        private static Bitmap Format24Kopyala(Bitmap kaynak)
        {
            if (kaynak.PixelFormat == PixelFormat.Format24bppRgb)
                return (Bitmap)kaynak.Clone();
            return kaynak.Clone(new Rectangle(0, 0, kaynak.Width, kaynak.Height), PixelFormat.Format24bppRgb);
        }

        private void VarsayilanOlcegiHesapla()
        {
            if (guncelBitmap == null || picCanvas == null || picCanvas.Width <= 0 || picCanvas.Height <= 0)
            {
                goruntuOlcegi = 1.0;
                return;
            }

            double hedefH = picCanvas.Height * 0.80;
            double hedefW = picCanvas.Width * 0.55;
            double olcekH = hedefH / Math.Max(1, guncelBitmap.Height);
            double olcekW = hedefW / Math.Max(1, guncelBitmap.Width);

            // Küçük görselleri tuvali dolduracak şekilde büyüt, çok büyükse sığdır
            goruntuOlcegi = Math.Clamp(Math.Min(olcekH, olcekW), 0.35, 3.0);
        }

        private void VarsayilanGoruntuyuYukle()
        {
            const string hedefDosya = "hafta3-1.jpg";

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
                Bitmap kopya = Format24Kopyala(okunan);

                Bitmap? eskiOri = orijinalBitmap;
                Bitmap? eskiGun = guncelBitmap;
                orijinalBitmap = kopya;
                guncelBitmap = (Bitmap)kopya.Clone();
                eskiOri?.Dispose();
                eskiGun?.Dispose();

                resimKonum = new Point(40, 30);
                ilkTikNokta = null;
                ikinciTikNokta = null;

                VarsayilanOlcegiHesapla();
                PikselBazliTasi(resimKonum.X, resimKonum.Y);
                rozetTuval.MetinGuncelle($"Konum: ({resimKonum.X}, {resimKonum.Y})");
                lblAnaliz.Text = $"Resim yüklendi ({orijinalBitmap.Width}×{orijinalBitmap.Height} px, ölçek ×{goruntuOlcegi:F2}) • Seçili mod ile işlem yapabilirsiniz.";
                TuvaliCiz();
            }
            catch
            {
                // Kaynak bulunamazsa boş açılır
            }
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string dosyaYolu = FormGezintiYardimcisi.ResimDosyasiSec("Geometrik Dönüşüm İçin Resim Seçiniz");
            if (string.IsNullOrEmpty(dosyaYolu)) return;

            try
            {
                using Bitmap okunan = new Bitmap(dosyaYolu);
                Bitmap kopya = Format24Kopyala(okunan);

                Bitmap? eskiOri = orijinalBitmap;
                Bitmap? eskiGun = guncelBitmap;
                orijinalBitmap = kopya;
                guncelBitmap = (Bitmap)kopya.Clone();
                eskiOri?.Dispose();
                eskiGun?.Dispose();

                resimKonum = new Point(40, 30);
                ilkTikNokta = null;
                ikinciTikNokta = null;

                VarsayilanOlcegiHesapla();
                PikselBazliTasi(resimKonum.X, resimKonum.Y);
                rozetTuval.MetinGuncelle($"Konum: ({resimKonum.X}, {resimKonum.Y})");
                lblAnaliz.Text = $"Resim yüklendi ({orijinalBitmap.Width}×{orijinalBitmap.Height} px, ölçek ×{goruntuOlcegi:F2}) • Seçili mod ile işlem yapabilirsiniz.";
                TuvaliCiz();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenemedi!\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            if (orijinalBitmap == null) return;

            Bitmap? eskiGun = guncelBitmap;
            guncelBitmap = (Bitmap)orijinalBitmap.Clone();
            eskiGun?.Dispose();

            resimKonum = new Point(40, 30);
            ilkTikNokta = null;
            ikinciTikNokta = null;

            VarsayilanOlcegiHesapla();
            PikselBazliTasi(resimKonum.X, resimKonum.Y);
            rozetTuval.MetinGuncelle("Konum: (40, 30)");
            lblAnaliz.Text = "Resim ve tuval konumu başlangıç haline sıfırlandı.";
            TuvaliCiz();
        }

        // Ders mantığına uygun piksel bazlı taşıma: x2 = x1 + Tx, y2 = y1 + Ty (ölçeklenmiş kaynak üzerinden)
        private void PikselBazliTasi(int tx, int ty)
        {
            if (guncelBitmap == null || picCanvas == null || picCanvas.Width <= 0 || picCanvas.Height <= 0)
                return;

            int tuvalW = picCanvas.Width;
            int tuvalH = picCanvas.Height;

            int olcekliW = Math.Max(1, (int)Math.Round(guncelBitmap.Width * goruntuOlcegi));
            int olcekliH = Math.Max(1, (int)Math.Round(guncelBitmap.Height * goruntuOlcegi));

            using Bitmap olcekliKaynak = new Bitmap(olcekliW, olcekliH, PixelFormat.Format24bppRgb);
            using (Graphics gr = Graphics.FromImage(olcekliKaynak))
            {
                gr.InterpolationMode = InterpolationMode.Bilinear;
                gr.DrawImage(guncelBitmap, 0, 0, olcekliW, olcekliH);
            }

            Rectangle srcRect = new Rectangle(0, 0, olcekliW, olcekliH);
            Rectangle dstRect = new Rectangle(0, 0, tuvalW, tuvalH);

            Bitmap hedefBmp = new Bitmap(tuvalW, tuvalH, PixelFormat.Format24bppRgb);
            BitmapData srcData = olcekliKaynak.LockBits(srcRect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = hedefBmp.LockBits(dstRect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int sStride = srcData.Stride;
                int dStride = dstData.Stride;

                byte[] srcBuf = new byte[Math.Abs(sStride) * olcekliH];
                byte[] dstBuf = new byte[Math.Abs(dStride) * tuvalH];

                Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);

                // Zemin rengi: (241, 245, 249) -> BGR: 249, 245, 241
                for (int y = 0; y < tuvalH; y++)
                {
                    int row = y * dStride;
                    for (int x = 0; x < tuvalW; x++)
                    {
                        int idx = row + x * 3;
                        dstBuf[idx] = 249;
                        dstBuf[idx + 1] = 245;
                        dstBuf[idx + 2] = 241;
                    }
                }

                for (int y1 = 0; y1 < olcekliH; y1++)
                {
                    int y2 = y1 + ty;
                    if (y2 < 0 || y2 >= tuvalH) continue;

                    int sRow = y1 * sStride;
                    int dRow = y2 * dStride;

                    for (int x1 = 0; x1 < olcekliW; x1++)
                    {
                        int x2 = x1 + tx;
                        if (x2 < 0 || x2 >= tuvalW) continue;

                        int sIdx = sRow + x1 * 3;
                        int dIdx = dRow + x2 * 3;
                        dstBuf[dIdx] = srcBuf[sIdx];
                        dstBuf[dIdx + 1] = srcBuf[sIdx + 1];
                        dstBuf[dIdx + 2] = srcBuf[sIdx + 2];
                    }
                }

                Marshal.Copy(dstBuf, 0, dstData.Scan0, dstBuf.Length);
            }
            finally
            {
                olcekliKaynak.UnlockBits(srcData);
                hedefBmp.UnlockBits(dstData);
            }

            Bitmap? eski = tasinmisTuvalBitmap;
            tasinmisTuvalBitmap = hedefBmp;
            eski?.Dispose();

            cizilenResimDikdortgeni = new Rectangle(tx, ty, olcekliW, olcekliH);
        }

        private void PicCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (guncelBitmap == null) return;

            if (rbTiklayarakTasi != null && rbTiklayarakTasi.Checked)
            {
                if (!ilkTikNokta.HasValue || (ilkTikNokta.HasValue && ikinciTikNokta.HasValue))
                {
                    if (cizilenResimDikdortgeni.Contains(e.Location))
                    {
                        ilkTikNokta = e.Location;
                        ikinciTikNokta = null;
                        lblAnaliz.Text = $"1. Nokta seçildi: ({e.X}, {e.Y}) • Şimdi taşımak istediğiniz 2. hedef konuma tıklayın.";
                        TuvaliCiz();
                    }
                    else
                    {
                        MessageBox.Show("Lütfen ilk noktayı resmin üzerinden seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    ikinciTikNokta = e.Location;

                    int dx = ikinciTikNokta.Value.X - ilkTikNokta.Value.X;
                    int dy = ikinciTikNokta.Value.Y - ilkTikNokta.Value.Y;

                    resimKonum = new Point(resimKonum.X + dx, resimKonum.Y + dy);
                    PikselBazliTasi(resimKonum.X, resimKonum.Y);

                    rozetTuval.MetinGuncelle($"Konum: ({resimKonum.X}, {resimKonum.Y})");
                    lblAnaliz.Text = $"Resim taşındı (x2=x1+{dx}, y2=y1+{dy}) • Yeni konum: ({resimKonum.X}, {resimKonum.Y})";
                    TuvaliCiz();
                }
            }
            else if (rbSurukleTasi != null && rbSurukleTasi.Checked)
            {
                if (cizilenResimDikdortgeni.Contains(e.Location))
                {
                    surukleniyor = true;
                    suruklemeBaslangicFare = e.Location;
                    suruklemeBaslangicResim = resimKonum;
                    picCanvas.Cursor = Cursors.SizeAll;
                }
            }
        }

        private void PicCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (surukleniyor && guncelBitmap != null && rbSurukleTasi.Checked)
            {
                int dx = e.X - suruklemeBaslangicFare.X;
                int dy = e.Y - suruklemeBaslangicFare.Y;

                resimKonum = new Point(suruklemeBaslangicResim.X + dx, suruklemeBaslangicResim.Y + dy);
                PikselBazliTasi(resimKonum.X, resimKonum.Y);

                rozetTuval.MetinGuncelle($"Konum: ({resimKonum.X}, {resimKonum.Y})");
                lblAnaliz.Text = $"Sürükleniyor... Güncel konum: ({resimKonum.X}, {resimKonum.Y})";
                TuvaliCiz();
            }
        }

        private void PicCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (surukleniyor)
            {
                surukleniyor = false;
                picCanvas.Cursor = Cursors.Default;
                PikselBazliTasi(resimKonum.X, resimKonum.Y);
                lblAnaliz.Text = $"Sürükleme tamamlandı • Yeni konum: ({resimKonum.X}, {resimKonum.Y})";
                TuvaliCiz();
            }
        }

        private void btnAynala_Click(object sender, EventArgs e)
        {
            if (orijinalBitmap == null)
            {
                MessageBox.Show("Lütfen önce bir resim seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbAynala != null) rbAynala.Checked = true;
            this.Cursor = Cursors.WaitCursor;

            int w = orijinalBitmap.Width;
            int h = orijinalBitmap.Height;
            Rectangle rect = new Rectangle(0, 0, w, h);

            double x0 = w / 2.0;
            double y0 = h / 2.0;

            double thetaDerece = surguAci != null ? surguAci.Value : 45.0;
            double thetaRadyan = thetaDerece * Math.PI / 180.0;

            double sinTheta = Math.Sin(thetaRadyan);
            double cosTheta = Math.Cos(thetaRadyan);

            Bitmap aynalanmisBmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData srcData = orijinalBitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = aynalanmisBmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int sStride = srcData.Stride;
                int dStride = dstData.Stride;
                byte[] srcBuf = new byte[Math.Abs(sStride) * h];
                byte[] dstBuf = new byte[Math.Abs(dStride) * h];

                Marshal.Copy(srcData.Scan0, srcBuf, 0, srcBuf.Length);

                // Zemin rengi: (30, 41, 59) -> BGR: 59, 41, 30
                for (int y = 0; y < h; y++)
                {
                    int row = y * dStride;
                    for (int x = 0; x < w; x++)
                    {
                        int idx = row + x * 3;
                        dstBuf[idx] = 59;
                        dstBuf[idx + 1] = 41;
                        dstBuf[idx + 2] = 30;
                    }
                }

                for (int y2 = 0; y2 < h; y2++)
                {
                    int dRow = y2 * dStride;
                    for (int x2 = 0; x2 < w; x2++)
                    {
                        double delta = ((x2 - x0) * sinTheta) - ((y2 - y0) * cosTheta);

                        int x1 = (int)Math.Round(x2 + (2.0 * delta * (-sinTheta)));
                        int y1 = (int)Math.Round(y2 + (2.0 * delta * cosTheta));

                        if (x1 >= 0 && x1 < w && y1 >= 0 && y1 < h)
                        {
                            int sIdx = y1 * sStride + x1 * 3;
                            int dIdx = dRow + x2 * 3;
                            dstBuf[dIdx] = srcBuf[sIdx];
                            dstBuf[dIdx + 1] = srcBuf[sIdx + 1];
                            dstBuf[dIdx + 2] = srcBuf[sIdx + 2];
                        }
                    }
                }

                Marshal.Copy(dstBuf, 0, dstData.Scan0, dstBuf.Length);
            }
            finally
            {
                orijinalBitmap.UnlockBits(srcData);
                aynalanmisBmp.UnlockBits(dstData);
                this.Cursor = Cursors.Default;
            }

            Bitmap? eski = guncelBitmap;
            guncelBitmap = aynalanmisBmp;
            eski?.Dispose();

            PikselBazliTasi(resimKonum.X, resimKonum.Y);

            lblAnaliz.Text = $"Açılı aynalama formülü uygulandı • Merkez: ({x0:F0}, {y0:F0}), Ayna Açısı θ = {thetaDerece}°";
            TuvaliCiz();
        }

        private void TuvaliCiz()
        {
            picCanvas?.Invalidate();
        }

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

            if (tasinmisTuvalBitmap != null)
            {
                g.DrawImage(tasinmisTuvalBitmap, 0, 0);
            }

            if (guncelBitmap != null && !cizilenResimDikdortgeni.IsEmpty)
            {
                using (Pen pCerceve = new Pen(Color.FromArgb(148, 163, 184), 1.5f))
                {
                    g.DrawRectangle(pCerceve, cizilenResimDikdortgeni);
                }

                if (rbAynala != null && rbAynala.Checked && surguAci != null)
                {
                    double x0 = cizilenResimDikdortgeni.Left + (cizilenResimDikdortgeni.Width / 2.0);
                    double y0 = cizilenResimDikdortgeni.Top + (cizilenResimDikdortgeni.Height / 2.0);
                    double aciRad = surguAci.Value * Math.PI / 180.0;

                    float dx = (float)(Math.Cos(aciRad) * 260);
                    float dy = (float)(Math.Sin(aciRad) * 260);

                    using (Pen pAyna = new Pen(Color.FromArgb(14, 165, 233), 2.5f) { DashStyle = DashStyle.Dash })
                    {
                        g.DrawLine(pAyna, (float)x0 - dx, (float)y0 - dy, (float)x0 + dx, (float)y0 + dy);
                    }
                }
            }

            if (ilkTikNokta.HasValue)
            {
                using Brush b = new SolidBrush(Color.FromArgb(239, 68, 68));
                using Pen p = new Pen(Color.White, 2);
                int k = 10;
                Rectangle kare1 = new Rectangle(ilkTikNokta.Value.X - (k / 2), ilkTikNokta.Value.Y - (k / 2), k, k);
                g.FillRectangle(b, kare1);
                g.DrawRectangle(p, kare1);
            }

            if (ikinciTikNokta.HasValue)
            {
                using Brush b = new SolidBrush(Color.FromArgb(14, 165, 233));
                using Pen p = new Pen(Color.White, 2);
                int k = 10;
                Rectangle kare2 = new Rectangle(ikinciTikNokta.Value.X - (k / 2), ikinciTikNokta.Value.Y - (k / 2), k, k);
                g.FillRectangle(b, kare2);
                g.DrawRectangle(p, kare2);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            orijinalBitmap?.Dispose();
            guncelBitmap?.Dispose();
            tasinmisTuvalBitmap?.Dispose();
            orijinalBitmap = null;
            guncelBitmap = null;
            tasinmisTuvalBitmap = null;
            base.OnFormClosed(e);
        }
    }
}