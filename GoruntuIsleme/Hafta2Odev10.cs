using System;
using System.Drawing;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public partial class Hafta2Odev10 : Form
    {
        private Bitmap bmpAnaRenk;
        private Bitmap bmpTonSkala;
        private Color secilenTemelRenk = Color.Red;
        private Color secilenSonRenk = Color.Red;
        private Point anaRenkNokta = new Point(0, 0);
        private int tonSkalaY = 0;

        // Sol taraftaki 48 adet özel renk kutucuğu
        private PictureBox[] ozelRenkKutulari = new PictureBox[48];
        private int secilenKutuIndex = -1;

        public Hafta2Odev10()
        {
            InitializeComponent();
            ModernTemaUygula();

            if (btnOzelEkle != null) btnOzelEkle.Click += btnOzelEkle_Click;
            if (btnPaletiTemizle != null) btnPaletiTemizle.Click += btnPaletiTemizle_Click;

            if (picAnaRenk != null)
            {
                picAnaRenk.MouseDown += PicAnaRenk_MouseDown;
                picAnaRenk.MouseMove += PicAnaRenk_MouseMove;
                picAnaRenk.Paint += PicAnaRenk_Paint;
            }

            if (picTonSkala != null)
            {
                picTonSkala.MouseDown += PicTonSkala_MouseDown;
                picTonSkala.MouseMove += PicTonSkala_MouseMove;
                picTonSkala.Paint += PicTonSkala_Paint;
            }

            this.Load += Hafta2Odev10_Load;
        }

        private void ModernTemaUygula()
        {
            // 1. Form Temel Ayarları (1250x750, Standart Kenarlık ve X ile Ana Menüye Dönüş)
            FormGezintiYardimcisi.FormuHazirla(this);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Text = "Hafta 2 - Ödev 10 | 16 Milyon Renk Spektrumu ve Özel Palet";

            // Eski alttaki linkleri gizle (üst bara alıyoruz)
            if (lnkGeri != null) lnkGeri.Visible = false;
            if (lnkAnaMenu != null) lnkAnaMenu.Visible = false;

            // 2. Üst Gezinti Barı
            Panel pnlUst = FormGezintiYardimcisi.UstBarOlustur(
                form: this,
                baslik: "Hafta 2 - Ödev 10 | 16 Milyon Renk Spektrumu ve Özel Palet",
                oncekiYazi: "< Ödev 9",
                oncekiTikla: () =>
                {
                    Form odev9 = Application.OpenForms["Hafta2Odev9"];
                    if (odev9 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, odev9);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta2Odev9());
                },
                sonrakiYazi: "Hafta 3 >",
                sonrakiTikla: () =>
                {
                    Form hafta3 = Application.OpenForms["Hafta3Odev1"];
                    if (hafta3 != null)
                        FormGezintiYardimcisi.FormGecisYap(this, hafta3);
                    else
                        FormGezintiYardimcisi.FormGecisYap(this, new Hafta3Odev1());
                }
            );

            // 3. Mevcut kontrolleri esnek ortalanan kapsayıcı içine taşı
            Panel pnlGovde = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = FormGezintiYardimcisi.TemaZemin
            };

            Panel pnlIcerik = new Panel
            {
                Size = new Size(940, 580),
                BackColor = FormGezintiYardimcisi.TemaZemin
            };

            var tasinacaklar = new System.Collections.Generic.List<Control>();
            foreach (Control c in this.Controls)
            {
                if (c == pnlUst || c == lnkGeri || c == lnkAnaMenu) continue;
                tasinacaklar.Add(c);
            }
            foreach (Control c in tasinacaklar)
            {
                this.Controls.Remove(c);
                pnlIcerik.Controls.Add(c);
            }

            // Etiket yazı tipleri ve renkleri
            Label[] etiketler = { label1, label2, label3, label4, label5, label6, label7 };
            foreach (Label lbl in etiketler)
            {
                if (lbl == null) continue;
                lbl.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
                lbl.ForeColor = FormGezintiYardimcisi.KoyuYazi;
            }

            // Özel renkler paneli görünümü
            if (pnlOzelRenkler != null)
            {
                pnlOzelRenkler.BackColor = Color.White;
                pnlOzelRenkler.BorderStyle = BorderStyle.FixedSingle;
            }

            // RGB TextBox stilleri
            TextBox[] kutular = { txtR, txtG, txtB };
            foreach (TextBox tb in kutular)
            {
                if (tb == null) continue;
                tb.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
                tb.TextAlign = HorizontalAlignment.Center;
                tb.BackColor = Color.White;
            }

            // Butonları yuvarlatılmış hap (pill) temaya uyarla
            void YuvarlakButonYap(Button btn, Color arka, Color yazi, Color kenar)
            {
                if (btn == null) return;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = arka;
                btn.ForeColor = yazi;
                btn.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;

                void BolgeYenile()
                {
                    if (btn.Width <= 4 || btn.Height <= 4) return;
                    using var yol = ModernKartPanel.YuvarlakKoseYolu(new Rectangle(0, 0, btn.Width, btn.Height), btn.Height / 2);
                    Region eski = btn.Region;
                    btn.Region = new Region(yol);
                    eski?.Dispose();
                }
                BolgeYenile();
                btn.SizeChanged += (s, e) => BolgeYenile();
                btn.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    Rectangle r = new Rectangle(1, 1, btn.Width - 3, btn.Height - 3);
                    if (r.Width <= 0 || r.Height <= 0) return;
                    using var yol = ModernKartPanel.YuvarlakKoseYolu(r, r.Height / 2);
                    using var firca = new SolidBrush(btn.BackColor);
                    e.Graphics.FillPath(firca, yol);
                    if (kenar != Color.Transparent)
                    {
                        using var kalem = new Pen(kenar, 1.3f);
                        e.Graphics.DrawPath(kalem, yol);
                    }
                    TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, r, btn.ForeColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                };
                btn.Disposed += (s, e) => { btn.Region?.Dispose(); btn.Region = null; };
            }

            YuvarlakButonYap(btnOzelEkle, Color.FromArgb(30, 58, 95), Color.White, Color.Transparent);
            YuvarlakButonYap(btnPaletiTemizle, FormGezintiYardimcisi.AcikMaviZemin, FormGezintiYardimcisi.KoyuMaviYazi, FormGezintiYardimcisi.AcikMaviKenar);

            // Sol alt kısma kısa kullanım bilgi kartı ekle
            ModernKartPanel bilgiKarti = FormGezintiYardimcisi.AcikMaviBilgiKartiOlustur(
                konum: new Point(pnlOzelRenkler.Left, pnlOzelRenkler.Bottom + 18),
                boyut: new Size(pnlOzelRenkler.Width, 165),
                icerikEtiketi: out Label lblBilgi
            );
            lblBilgi.Text =
                "Kullanım İpuçları:\n\n" +
                "• Ortadaki renk düzleminden ana rengi, sağdaki şeritten açık/koyu tonunu seçiniz.\n" +
                "• Sol Tık: Kutudaki rengi seçer.\n" +
                "• Sağ Tık: İlgili renk kutusunu siler.";
            pnlIcerik.Controls.Add(bilgiKarti);

            pnlGovde.Controls.Add(pnlIcerik);
            this.Controls.Add(pnlGovde);
            FormGezintiYardimcisi.YerlesimiDuzenle(this, pnlUst, pnlUst, pnlGovde);

            void IcerigiOrtala()
            {
                pnlIcerik.Location = new Point(
                    Math.Max(12, (pnlGovde.ClientSize.Width - pnlIcerik.Width) / 2),
                    Math.Max(8, (pnlGovde.ClientSize.Height - pnlIcerik.Height) / 2));
            }
            pnlGovde.Resize += (s, e) => IcerigiOrtala();
            IcerigiOrtala();
        }

        private void Hafta2Odev10_Load(object sender, EventArgs e)
        {
            OzelRenkKutulariniOlustur();
            AnaRenkSpektrumunuCiz();
            tonSkalaY = (picTonSkala != null && picTonSkala.Height > 0) ? picTonSkala.Height / 2 : 0;
            TonSkalasiniCiz(secilenTemelRenk);
            RengiGuncelle(secilenTemelRenk);
        }

        // Sol taraftaki 6x8'lik 48 küçük renk kutucuğunu dinamik oluşturma ve ortalama
        private void OzelRenkKutulariniOlustur()
        {
            if (pnlOzelRenkler == null) return;
            pnlOzelRenkler.Controls.Clear();

            int sutunSayisi = 8;
            int satirSayisi = 6;
            int kutuW = 32;
            int kutuH = 32;
            int bosluk = 6;

            int toplamKutuGenisligi = (sutunSayisi * kutuW) + ((sutunSayisi - 1) * bosluk);
            int toplamKutuYuksekligi = (satirSayisi * kutuH) + ((satirSayisi - 1) * bosluk);
            int baslangicX = Math.Max(10, (pnlOzelRenkler.ClientSize.Width - toplamKutuGenisligi) / 2);
            int baslangicY = Math.Max(10, (pnlOzelRenkler.ClientSize.Height - toplamKutuYuksekligi) / 2);

            for (int i = 0; i < 48; i++)
            {
                int satir = i / sutunSayisi;
                int sutun = i % sutunSayisi;

                PictureBox pb = new PictureBox
                {
                    Size = new Size(kutuW, kutuH),
                    Location = new Point(baslangicX + sutun * (kutuW + bosluk), baslangicY + satir * (kutuH + bosluk)),
                    BorderStyle = BorderStyle.Fixed3D,
                    BackColor = Color.White,
                    Tag = false,
                    Cursor = Cursors.Hand
                };

                int index = i;

                pb.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        secilenKutuIndex = index;
                        if (pb.Tag is bool dolu && dolu)
                        {
                            RengiGuncelle(pb.BackColor);
                        }
                    }
                    else if (e.Button == MouseButtons.Right)
                    {
                        pb.BackColor = Color.White;
                        pb.Tag = false;
                        secilenKutuIndex = index;
                    }
                };

                ozelRenkKutulari[i] = pb;
                pnlOzelRenkler.Controls.Add(pb);
            }
        }

        // 16 Milyon Renk Tabanı: Hue (0-360) ve Saturation (0-1) Gradyanını Çizdirme
        private void AnaRenkSpektrumunuCiz()
        {
            if (picAnaRenk == null || picAnaRenk.Width <= 0 || picAnaRenk.Height <= 0) return;

            int w = picAnaRenk.Width;
            int h = picAnaRenk.Height;
            bmpAnaRenk?.Dispose();
            bmpAnaRenk = new Bitmap(w, h);

            for (int x = 0; x < w; x++)
            {
                double hue = (double)x / w * 360.0;

                for (int y = 0; y < h; y++)
                {
                    double sat = 1.0 - ((double)y / h);
                    Color c = HsvToRgb(hue, sat, 1.0);
                    bmpAnaRenk.SetPixel(x, y, c);
                }
            }

            picAnaRenk.Image = bmpAnaRenk;
            picAnaRenk.Invalidate();
        }

        // Üst yarı: Beyaz -> Seçilen Renk; Alt yarı: Seçilen Renk -> Siyah[cite: 8]
        private void TonSkalasiniCiz(Color temelRenk)
        {
            if (picTonSkala == null || picTonSkala.Width <= 0 || picTonSkala.Height <= 0) return;

            int w = picTonSkala.Width;
            int h = picTonSkala.Height;
            bmpTonSkala?.Dispose();
            bmpTonSkala = new Bitmap(w, h);

            double yari = Math.Max(1.0, h / 2.0);

            for (int y = 0; y < h; y++)
            {
                Color tonRengi;
                if (y < yari)
                {
                    double t = y / yari;
                    int r = (int)Math.Round(255 + (temelRenk.R - 255) * t);
                    int g = (int)Math.Round(255 + (temelRenk.G - 255) * t);
                    int b = (int)Math.Round(255 + (temelRenk.B - 255) * t);
                    tonRengi = Color.FromArgb(Math.Clamp(r, 0, 255), Math.Clamp(g, 0, 255), Math.Clamp(b, 0, 255));
                }
                else
                {
                    double factor = 1.0 - ((y - yari) / Math.Max(1.0, h - yari));
                    int r = (int)Math.Round(temelRenk.R * factor);
                    int g = (int)Math.Round(temelRenk.G * factor);
                    int b = (int)Math.Round(temelRenk.B * factor);
                    tonRengi = Color.FromArgb(Math.Clamp(r, 0, 255), Math.Clamp(g, 0, 255), Math.Clamp(b, 0, 255));
                }

                for (int x = 0; x < w; x++)
                {
                    bmpTonSkala.SetPixel(x, y, tonRengi);
                }
            }

            picTonSkala.Image = bmpTonSkala;
            picTonSkala.Invalidate();
        }

        private void PicAnaRenk_Paint(object sender, PaintEventArgs e)
        {
            if (bmpAnaRenk == null) return;
            int x = Math.Clamp(anaRenkNokta.X, 0, picAnaRenk.Width - 1);
            int y = Math.Clamp(anaRenkNokta.Y, 0, picAnaRenk.Height - 1);

            using (Pen dis = new Pen(Color.Black, 2f))
            using (Pen ic = new Pen(Color.White, 1.2f))
            {
                e.Graphics.DrawEllipse(dis, x - 6, y - 6, 12, 12);
                e.Graphics.DrawEllipse(ic, x - 5, y - 5, 10, 10);
            }
        }

        private void PicTonSkala_Paint(object sender, PaintEventArgs e)
        {
            if (bmpTonSkala == null) return;
            int y = Math.Clamp(tonSkalaY, 0, picTonSkala.Height - 1);

            Point[] ok =
            {
                new Point(0, y),
                new Point(8, y - 5),
                new Point(8, y + 5)
            };
            using (Brush f = new SolidBrush(Color.White))
            using (Pen p = new Pen(Color.Black, 1.5f))
            {
                e.Graphics.FillPolygon(f, ok);
                e.Graphics.DrawPolygon(p, ok);
            }
        }

        private void PicAnaRenk_MouseDown(object sender, MouseEventArgs e) => AnaRenkSec(e);

        private void PicAnaRenk_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) AnaRenkSec(e);
        }

        private void AnaRenkSec(MouseEventArgs e)
        {
            if (bmpAnaRenk == null || e.X < 0 || e.X >= bmpAnaRenk.Width || e.Y < 0 || e.Y >= bmpAnaRenk.Height) return;

            anaRenkNokta = new Point(e.X, e.Y);
            secilenTemelRenk = bmpAnaRenk.GetPixel(e.X, e.Y);
            TonSkalasiniCiz(secilenTemelRenk);
            RengiGuncelle(secilenTemelRenk);
            picAnaRenk.Invalidate();
        }

        private void PicTonSkala_MouseDown(object sender, MouseEventArgs e) => TonSec(e);

        private void PicTonSkala_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) TonSec(e);
        }

        private void TonSec(MouseEventArgs e)
        {
            if (bmpTonSkala == null || e.X < 0 || e.X >= bmpTonSkala.Width || e.Y < 0 || e.Y >= bmpTonSkala.Height) return;

            tonSkalaY = e.Y;
            Color sonRenk = bmpTonSkala.GetPixel(e.X, e.Y);
            RengiGuncelle(sonRenk);
            picTonSkala.Invalidate();
        }

        private void RengiGuncelle(Color c)
        {
            secilenSonRenk = c;

            if (picOnizleme != null) picOnizleme.BackColor = c;
            if (txtR != null) txtR.Text = c.R.ToString();
            if (txtG != null) txtG.Text = c.G.ToString();
            if (txtB != null) txtB.Text = c.B.ToString();
        }

        private void btnOzelEkle_Click(object sender, EventArgs e)
        {
            int hedefIndex = -1;

            if (secilenKutuIndex >= 0 && secilenKutuIndex < 48)
            {
                hedefIndex = secilenKutuIndex;
            }
            else
            {
                for (int i = 0; i < 48; i++)
                {
                    PictureBox pb = ozelRenkKutulari[i];
                    if (pb != null && !(pb.Tag is bool dolu && dolu))
                    {
                        hedefIndex = i;
                        break;
                    }
                }
            }

            if (hedefIndex == -1)
            {
                MessageBox.Show("Kişiye özel renk paletiniz tamamen dolu. Yeni renk eklemek için bir kutuyu sağ tık ile silebilir veya değiştirmek istediğiniz kutuya sol tıklayabilirsiniz.",
                                "Palet Dolu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (ozelRenkKutulari[hedefIndex] != null)
            {
                ozelRenkKutulari[hedefIndex].BackColor = secilenSonRenk;
                ozelRenkKutulari[hedefIndex].Tag = true;
                secilenKutuIndex = -1;
            }
        }

        private void btnPaletiTemizle_Click(object sender, EventArgs e)
        {
            DialogResult secim = MessageBox.Show("Özel renk paletini tamamen temizlemek istiyor musunuz?",
                                                 "Paleti Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (secim == DialogResult.Yes)
            {
                for (int i = 0; i < 48; i++)
                {
                    if (ozelRenkKutulari[i] != null)
                    {
                        ozelRenkKutulari[i].BackColor = Color.White;
                        ozelRenkKutulari[i].Tag = false;
                    }
                }
                secilenKutuIndex = -1;
            }
        }

        private Color HsvToRgb(double h, double s, double v)
        {
            int hi = (int)Math.Floor(h / 60.0) % 6;
            double f = (h / 60.0) - Math.Floor(h / 60.0);

            v = v * 255.0;
            byte vVal = (byte)v;
            byte p = (byte)(v * (1.0 - s));
            byte q = (byte)(v * (1.0 - (f * s)));
            byte t = (byte)(v * (1.0 - ((1.0 - f) * s)));

            switch (hi)
            {
                case 0: return Color.FromArgb(vVal, t, p);
                case 1: return Color.FromArgb(q, vVal, p);
                case 2: return Color.FromArgb(p, vVal, t);
                case 3: return Color.FromArgb(p, q, vVal);
                case 4: return Color.FromArgb(t, p, vVal);
                default: return Color.FromArgb(vVal, p, q);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            bmpAnaRenk?.Dispose();
            bmpTonSkala?.Dispose();
            base.OnFormClosed(e);
        }
    }
}