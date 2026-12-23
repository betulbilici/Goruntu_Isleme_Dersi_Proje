using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    /// <summary>
    /// Yuvarlatılmış köşeli ve ince açık mavi kenarlıklı modern kart paneli.
    /// </summary>
    public class ModernKartPanel : Panel
    {
        public int KoseYaricapi { get; set; } = 14;
        public Color KenarlikRengi { get; set; } = Color.FromArgb(219, 234, 254); // #DBEAFE
        public Color KartArkaPlan { get; set; } = Color.White;

        public ModernKartPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
        }

        private Color DisZeminRengiBul()
        {
            Control p = Parent;
            while (p != null)
            {
                if (p.BackColor != Color.Transparent && p.BackColor.A == 255)
                    return p.BackColor;
                p = p.Parent;
            }
            return FormGezintiYardimcisi.TemaZemin;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Köşe dışındaki alanları ebeveyn zemin rengiyle temizle (köşe artığını önler)
            e.Graphics.Clear(DisZeminRengiBul());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using GraphicsPath yol = YuvarlakKoseYolu(rect, KoseYaricapi);
            using SolidBrush firca = new SolidBrush(KartArkaPlan);
            using Pen kalem = new Pen(KenarlikRengi, 1.3f);

            e.Graphics.FillPath(firca, yol);
            e.Graphics.DrawPath(kalem, yol);
        }

        public static GraphicsPath YuvarlakKoseYolu(Rectangle r, int yaricap)
        {
            GraphicsPath path = new GraphicsPath();
            int cap = Math.Min(yaricap * 2, Math.Min(r.Width, r.Height));
            if (cap <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, cap, cap, 180, 90);
            path.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            path.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            path.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Yuvarlak hap (pill) şeklinde modern bilgi rozeti (Badge).
    /// </summary>
    public class ModernHapRozet : Control
    {
        public Color RozetArkaPlan { get; set; } = Color.FromArgb(224, 242, 254); // #E0F2FE
        public Color RozetYaziRengi { get; set; } = Color.FromArgb(2, 132, 199);  // #0284C7

        public ModernHapRozet()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Font = new Font("Segoe UI Semibold", 8.8f, FontStyle.Bold);
            Height = 24;
            Width = 76;
        }

        private Color DisZeminRengiBul()
        {
            Control p = Parent;
            while (p != null)
            {
                if (p is ModernKartPanel mkp) return mkp.KartArkaPlan;
                if (p.BackColor != Color.Transparent && p.BackColor.A == 255) return p.BackColor;
                p = p.Parent;
            }
            return Color.White;
        }

        public void MetinGuncelle(string yeniMetin)
        {
            Text = yeniMetin;
            Size boyut = TextRenderer.MeasureText(yeniMetin, Font);
            int yeniGenislik = Math.Max(52, boyut.Width + 18);
            if (Parent != null && (Anchor & AnchorStyles.Right) == AnchorStyles.Right)
            {
                Location = new Point(Parent.Width - yeniGenislik - 2, Top);
            }
            Width = yeniGenislik;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(DisZeminRengiBul());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using GraphicsPath yol = ModernKartPanel.YuvarlakKoseYolu(rect, rect.Height / 2);
            using SolidBrush arkaFirca = new SolidBrush(RozetArkaPlan);
            e.Graphics.FillPath(arkaFirca, yol);

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                rect,
                RozetYaziRengi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>
    /// Windows'un standart Button köşe izlerini tamamen ortadan kaldıran,
    /// Control tabanlı pürüzsüz yuvarlak hap (pill) buton.
    /// </summary>
    public class ModernHapButon : Control
    {
        public Color NormalArkaPlan { get; set; } = Color.FromArgb(14, 165, 233); // #0EA5E9
        public Color HoverArkaPlan { get; set; } = Color.FromArgb(2, 132, 199);   // #0284C7
        public Color YaziRengi { get; set; } = Color.White;
        public Color KenarlikRengi { get; set; } = Color.Transparent;
        private bool uzerindeMi = false;

        public ModernHapButon()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Font = new Font("Segoe UI Semibold", 9.2f, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Size = new Size(120, 36);
        }

        private Color DisZeminRengiBul()
        {
            Control p = Parent;
            while (p != null)
            {
                if (p is ModernKartPanel mkp) return mkp.KartArkaPlan;
                if (p.BackColor != Color.Transparent && p.BackColor.A == 255) return p.BackColor;
                p = p.Parent;
            }
            return Color.White;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            uzerindeMi = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            uzerindeMi = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Köşelerde hiçbir siyah/mavi dikdörtgen artığı kalmaması için dış zemini temizle
            e.Graphics.Clear(DisZeminRengiBul());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using GraphicsPath yol = ModernKartPanel.YuvarlakKoseYolu(rect, rect.Height / 2);
            using SolidBrush firca = new SolidBrush(uzerindeMi ? HoverArkaPlan : NormalArkaPlan);
            e.Graphics.FillPath(firca, yol);

            if (KenarlikRengi != Color.Transparent)
            {
                using Pen kalem = new Pen(KenarlikRengi, 1.3f);
                e.Graphics.DrawPath(kalem, yol);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                rect,
                YaziRengi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>
    /// Windows'un eski TrackBar kontrolü yerine geçen, GDI+ ile çizilmiş
    /// ince yuvarlak hap izli ve beyaz halkalı mavi tutamaçlı modern sürgü.
    /// </summary>
    public class ModernSurgu : Control
    {
        private int minDeger = 0;
        private int maxDeger = 100;
        private int deger = 50;
        private bool surukleniyor = false;

        public Color IzArkaRengi { get; set; } = Color.FromArgb(224, 242, 254); // #E0F2FE
        public Color DolguRengi { get; set; } = Color.FromArgb(14, 165, 233);   // #0EA5E9
        public Color TutamacRengi { get; set; } = Color.FromArgb(2, 132, 199);  // #0284C7
        public int TickFrequency { get; set; } = 10;

        public event EventHandler Scroll;
        public event EventHandler ValueChanged;

        public int Minimum
        {
            get => minDeger;
            set
            {
                minDeger = value;
                if (maxDeger <= minDeger) maxDeger = minDeger + 1;
                if (deger < minDeger) deger = minDeger;
                Invalidate();
            }
        }

        public int Maximum
        {
            get => maxDeger;
            set
            {
                maxDeger = value;
                if (minDeger >= maxDeger) minDeger = maxDeger - 1;
                if (deger > maxDeger) deger = maxDeger;
                Invalidate();
            }
        }

        public int Value
        {
            get => deger;
            set
            {
                int alt = Math.Min(minDeger, maxDeger);
                int ust = Math.Max(minDeger, maxDeger);
                int yeni = Math.Clamp(value, alt, ust);
                if (deger != yeni)
                {
                    deger = yeni;
                    Invalidate();
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public ModernSurgu()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Height = 26;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                surukleniyor = true;
                KonumdanDegerGuncelle(e.X);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (surukleniyor)
            {
                KonumdanDegerGuncelle(e.X);
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            surukleniyor = false;
            base.OnMouseUp(e);
        }

        private void KonumdanDegerGuncelle(int mouseX)
        {
            int kenarBosluk = 10;
            int kullanilabilirGenislik = Math.Max(1, Width - kenarBosluk * 2);
            double oran = Math.Clamp((double)(mouseX - kenarBosluk) / kullanilabilirGenislik, 0.0, 1.0);
            int yeniDeger = minDeger + (int)Math.Round(oran * (maxDeger - minDeger));
            if (yeniDeger != deger)
            {
                deger = yeniDeger;
                Invalidate();
                Scroll?.Invoke(this, EventArgs.Empty);
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color zemin = Parent?.BackColor ?? Color.White;
            if (zemin == Color.Transparent) zemin = Color.White;
            e.Graphics.Clear(zemin);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int kenarBosluk = 10;
            int izYukseklik = 6;
            int izY = (Height - izYukseklik) / 2;
            int izGenislik = Math.Max(4, Width - kenarBosluk * 2);

            Rectangle izRect = new Rectangle(kenarBosluk, izY, izGenislik, izYukseklik);
            using (GraphicsPath izYol = ModernKartPanel.YuvarlakKoseYolu(izRect, 3))
            using (SolidBrush izFirca = new SolidBrush(IzArkaRengi))
            {
                e.Graphics.FillPath(izFirca, izYol);
            }

            double oran = (double)(deger - minDeger) / Math.Max(1, maxDeger - minDeger);
            int dolguGenislik = Math.Max(4, (int)(izGenislik * oran));
            Rectangle dolguRect = new Rectangle(kenarBosluk, izY, dolguGenislik, izYukseklik);
            using (GraphicsPath dolguYol = ModernKartPanel.YuvarlakKoseYolu(dolguRect, 3))
            using (SolidBrush dolguFirca = new SolidBrush(DolguRengi))
            {
                e.Graphics.FillPath(dolguFirca, dolguYol);
            }

            int thumbX = kenarBosluk + (int)(izGenislik * oran);
            int thumbY = Height / 2;
            int r = 8;

            Rectangle thumbRect = new Rectangle(thumbX - r, thumbY - r, r * 2, r * 2);
            using (SolidBrush tutamacFirca = new SolidBrush(TutamacRengi))
            using (Pen beyazHalka = new Pen(Color.White, 2.5f))
            {
                e.Graphics.FillEllipse(tutamacFirca, thumbRect);
                e.Graphics.DrawEllipse(beyazHalka, thumbRect);
            }
        }
    }

    public static class FormGezintiYardimcisi
    {
        // Profesyonel Açık Mavi Tema Paleti
        public static readonly Color TemaZemin = Color.FromArgb(244, 248, 253);       // #F4F8FD yumuşak buz mavisi-beyaz
        public static readonly Color AcikMaviZemin = Color.FromArgb(240, 249, 255);   // #F0F9FF açık mavi kart/banner zemini
        public static readonly Color AcikMaviKenar = Color.FromArgb(186, 230, 253);   // #BAE6FD zarif açık mavi kenarlık
        public static readonly Color KartKenar = Color.FromArgb(219, 234, 254);       // #DBEAFE
        public static readonly Color BirincilMavi = Color.FromArgb(14, 165, 233);     // #0EA5E9 profesyonel gökyüzü mavisi
        public static readonly Color KoyuMaviYazi = Color.FromArgb(3, 105, 161);      // #0369A1
        public static readonly Color KoyuYazi = Color.FromArgb(15, 23, 42);           // #0F172A
        public static readonly Color AcikYazi = Color.FromArgb(100, 116, 139);        // #64748B
        public static readonly Color IkincilGri = Color.FromArgb(240, 249, 255);

        // "X" ile kapatıldığında ana menüye dönme davranışı bağlanmış formlar
        private static readonly HashSet<Form> _anaMenuyeDonenFormlar = new HashSet<Form>();
        // Program tarafından (geçiş / Ana Menü butonu) kapatılmakta olan formlar
        private static readonly HashSet<Form> _kapanmaktaOlanFormlar = new HashSet<Form>();

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_TRANSITIONS_FORCEDISABLED = 3;

        /// <summary>
        /// Windows DWM pencere açılış/kapanış animasyonunu kapatarak formlar arası geçişin
        /// aynı pencere içinde sekme/sayfa değiştirir gibi anlık olmasını sağlar.
        /// </summary>
        private static void PencereAnimasyonunuKapat(Form form)
        {
            if (form == null || form.IsDisposed) return;

            void Uygula()
            {
                try
                {
                    if (form.IsHandleCreated && !form.IsDisposed)
                    {
                        int devreDisi = 1;
                        _ = DwmSetWindowAttribute(form.Handle, DWMWA_TRANSITIONS_FORCEDISABLED, ref devreDisi, sizeof(int));
                    }
                }
                catch
                {
                    // DWM desteklemeyen ortamlarda sessizce devam et
                }
            }

            if (form.IsHandleCreated)
                Uygula();
            else
                form.HandleCreated += (s, e) => Uygula();
        }

        public static void FormuHazirla(Form form)
        {
            form.AutoScaleMode = AutoScaleMode.None;

            Rectangle alan = Screen.FromControl(form).WorkingArea;
            int cerceveW = SystemInformation.FrameBorderSize.Width * 2 + 8;
            int cerceveH = SystemInformation.CaptionHeight + SystemInformation.FrameBorderSize.Height * 2 + 8;

            int minW = Math.Min(960, Math.Max(640, alan.Width - 20));
            int minH = Math.Min(580, Math.Max(480, alan.Height - 20));
            form.MinimumSize = new Size(minW, minH);

            int hedefClientW = Math.Min(1250, Math.Max(minW - cerceveW, alan.Width - cerceveW - 12));
            int hedefClientH = Math.Min(750, Math.Max(minH - cerceveH, alan.Height - cerceveH - 12));
            form.ClientSize = new Size(hedefClientW, hedefClientH);

            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackColor = TemaZemin;

            PencereAnimasyonunuKapat(form);
            AnaMenuyeDonusBagla(form);
        }

        /// <summary>
        /// Forma, sağ üstteki "X" ile kapatıldığında ana menüye (Form1) dönme davranışını bağlar.
        /// Aynı forma birden fazla kez çağrılsa bile yalnızca bir kez bağlanır.
        /// </summary>
        private static void AnaMenuyeDonusBagla(Form form)
        {
            if (form is Form1 || !_anaMenuyeDonenFormlar.Add(form)) return;

            form.FormClosing += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing && !_kapanmaktaOlanFormlar.Contains(form))
                {
                    _kapanmaktaOlanFormlar.Add(form);
                    AnaFormaDon(form);
                }
            };
            form.FormClosed += (s, e) =>
            {
                _anaMenuyeDonenFormlar.Remove(form);
                _kapanmaktaOlanFormlar.Remove(form);
            };
        }

        /// <summary>
        /// Açık olan (gizli olsa bile) ana menü formunu bulur.
        /// </summary>
        private static Form1 AnaFormuBul(Form haric = null)
        {
            return Application.OpenForms.OfType<Form1>()
                .FirstOrDefault(f => f != haric && !f.IsDisposed);
        }

        /// <summary>
        /// Geçiş sırasında bırakılan formu kapatır. Ana menü yalnızca gizlenir; ödev formları
        /// ise kapatılarak bellekteki Bitmap / kamera kaynakları serbest bırakılır.
        /// </summary>
        private static void GecisteFormuKapat(Form form)
        {
            if (form == null || form.IsDisposed) return;

            if (form is Form1 || _kapanmaktaOlanFormlar.Contains(form))
            {
                form.Hide();
                return;
            }

            _kapanmaktaOlanFormlar.Add(form);
            form.Close();
        }

        public static Panel UstBarOlustur(
            Form form,
            string baslik,
            string oncekiYazi,
            Action oncekiTikla,
            string sonrakiYazi,
            Action sonrakiTikla,
            bool sonrakiYesil = false,
            string haftaRozetMetni = null)
        {
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.White
            };

            pnlUst.Paint += (s, e) =>
            {
                using Pen altCizgi = new Pen(KartKenar, 1.2f);
                e.Graphics.DrawLine(altCizgi, 0, pnlUst.Height - 1, pnlUst.Width, pnlUst.Height - 1);
            };

            string rozetYazi = haftaRozetMetni;
            string temizBaslik = baslik;
            if (rozetYazi == null && baslik.Contains("|"))
            {
                string[] parcalar = baslik.Split('|', 2);
                rozetYazi = parcalar[0].Trim().Replace("-", "•");
                temizBaslik = parcalar[1].Trim();
            }

            int baslikX = 22;
            if (!string.IsNullOrEmpty(rozetYazi))
            {
                ModernHapRozet rozet = new ModernHapRozet
                {
                    Location = new Point(20, 19),
                    Height = 25
                };
                rozet.MetinGuncelle(rozetYazi);
                pnlUst.Controls.Add(rozet);
                baslikX = rozet.Right + 12;
            }

            Label lblBaslik = new Label
            {
                Text = temizBaslik,
                UseMnemonic = false,
                ForeColor = KoyuYazi,
                Font = new Font("Segoe UI Semibold", 11.5f, FontStyle.Bold),
                AutoSize = false,
                AutoEllipsis = true,
                Height = 26,
                Location = new Point(baslikX, 19)
            };

            FlowLayoutPanel pnlButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 14, 18, 0),
                BackColor = Color.White
            };

            if (!string.IsNullOrEmpty(oncekiYazi) && oncekiTikla != null)
            {
                ModernHapButon btnOnceki = UstHapButonOlustur(oncekiYazi.Replace("<", "←"), Color.White, Color.FromArgb(51, 65, 85), KartKenar);
                btnOnceki.Click += (s, e) => oncekiTikla();
                pnlButonlar.Controls.Add(btnOnceki);
            }

            ModernHapButon btnOdevler = UstHapButonOlustur("Ödevler ▾", Color.White, KoyuMaviYazi, AcikMaviKenar);
            btnOdevler.Width = 102;
            btnOdevler.Click += (s, e) =>
            {
                int aktifHafta = FormdanHaftaNoBul(form);
                ContextMenuStrip menu = aktifHafta > 0
                    ? HaftaOdevMenusuOlustur(form, aktifHafta, tumHaftalariEkle: true)
                    : TumHaftalarMenusuOlustur(form);
                menu.Show(btnOdevler, new Point(0, btnOdevler.Height + 2));
            };
            pnlButonlar.Controls.Add(btnOdevler);

            ModernHapButon btnAnaMenu = UstHapButonOlustur("Ana Menü", AcikMaviZemin, KoyuMaviYazi, AcikMaviKenar);
            btnAnaMenu.Click += (s, e) => AnaFormaDon(form);
            pnlButonlar.Controls.Add(btnAnaMenu);

            if (!string.IsNullOrEmpty(sonrakiYazi) && sonrakiTikla != null)
            {
                ModernHapButon btnSonraki = UstHapButonOlustur(sonrakiYazi.Replace(">", "→"), BirincilMavi, Color.White, Color.Transparent);
                btnSonraki.HoverArkaPlan = Color.FromArgb(2, 132, 199);
                btnSonraki.Click += (s, e) => sonrakiTikla();
                pnlButonlar.Controls.Add(btnSonraki);
            }

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(pnlButonlar);
            void BaslikGenisliginiAyarla()
            {
                lblBaslik.Width = Math.Max(120, pnlUst.ClientSize.Width - baslikX - pnlButonlar.Width - 12);
            }
            pnlUst.Resize += (s, e) => BaslikGenisliginiAyarla();
            pnlButonlar.SizeChanged += (s, e) => BaslikGenisliginiAyarla();
            form.Controls.Add(pnlUst);
            BaslikGenisliginiAyarla();
            return pnlUst;
        }

        public static Panel SagKontrolPaneliOlustur(Form form, int genislik = 290)
        {
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = genislik,
                BackColor = Color.White,
                Padding = new Padding(18),
                AutoScroll = true
            };
            pnlSag.Paint += (s, e) =>
            {
                using Pen solCizgi = new Pen(KartKenar, 1.2f);
                e.Graphics.DrawLine(solCizgi, 0, 0, 0, pnlSag.Height);
            };
            form.Controls.Add(pnlSag);
            return pnlSag;
        }

        public static ModernKartPanel AcikMaviBilgiKartiOlustur(Point konum, Size boyut, out Label icerikEtiketi)
        {
            ModernKartPanel kart = new ModernKartPanel
            {
                Location = konum,
                Size = boyut,
                KartArkaPlan = AcikMaviZemin,
                KenarlikRengi = AcikMaviKenar,
                Padding = new Padding(14)
            };

            icerikEtiketi = new Label
            {
                Dock = DockStyle.Fill,
                BackColor = AcikMaviZemin,
                ForeColor = KoyuYazi,
                Font = new Font("Segoe UI", 9.3f),
                UseMnemonic = false
            };
            kart.Controls.Add(icerikEtiketi);
            return kart;
        }

        public static Panel KartAltSurguPaneliOlustur(string solEtiket, string sagAralik, int min, int max, int deger, out ModernSurgu surgu, out Label solLabel)
        {
            Panel pnl = new Panel { Height = 56, Padding = new Padding(2, 6, 2, 0), BackColor = Color.White };
            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 20, BackColor = Color.White };
            solLabel = new Label
            {
                Text = solEtiket,
                Location = new Point(0, 1),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = AcikYazi,
                BackColor = Color.White
            };
            Label sagLabel = new Label
            {
                Text = sagAralik,
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = AcikYazi,
                BackColor = Color.White
            };
            pnlUst.Controls.Add(solLabel);
            pnlUst.Controls.Add(sagLabel);

            surgu = new ModernSurgu { Dock = DockStyle.Top, Minimum = min, Maximum = max, Value = deger };
            pnl.Controls.Add(surgu);
            pnl.Controls.Add(pnlUst);
            return pnl;
        }

        public static ModernKartPanel AltAnalizSeridiOlustur(string metin, out Label metinLabel, string durumMetni = "Aktif")
        {
            ModernKartPanel kart = new ModernKartPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 4, 8, 6),
                Padding = new Padding(16, 10, 16, 10),
                KartArkaPlan = AcikMaviZemin,
                KenarlikRengi = AcikMaviKenar
            };

            ModernHapRozet rozetAktif = new ModernHapRozet
            {
                Dock = DockStyle.Right,
                RozetArkaPlan = Color.White,
                RozetYaziRengi = BirincilMavi
            };
            rozetAktif.MetinGuncelle(durumMetni);

            metinLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = AcikMaviZemin,
                ForeColor = KoyuMaviYazi,
                Font = new Font("Segoe UI Semibold", 9.3f),
                UseMnemonic = false,
                Text = metin
            };
            kart.Controls.Add(metinLabel);
            kart.Controls.Add(rozetAktif);
            return kart;
        }

        public static ModernHapButon ModernButonOlustur(string yazi, bool birincilMi, int genislik = 250, int yukseklik = 38)
        {
            return new ModernHapButon
            {
                Text = yazi,
                Size = new Size(genislik, yukseklik),
                NormalArkaPlan = birincilMi ? Color.FromArgb(30, 58, 95) : AcikMaviZemin,
                HoverArkaPlan = birincilMi ? BirincilMavi : Color.FromArgb(224, 242, 254),
                YaziRengi = birincilMi ? Color.White : KoyuMaviYazi,
                KenarlikRengi = birincilMi ? Color.Transparent : AcikMaviKenar
            };
        }

        private static ModernHapButon UstHapButonOlustur(string yazi, Color arka, Color yaziRenk, Color kenarRenk)
        {
            return new ModernHapButon
            {
                Text = yazi,
                Size = new Size(108, 34),
                Margin = new Padding(8, 0, 0, 0),
                NormalArkaPlan = arka,
                HoverArkaPlan = arka == Color.White ? AcikMaviZemin : Color.FromArgb(224, 242, 254),
                YaziRengi = yaziRenk,
                KenarlikRengi = kenarRenk
            };
        }

        public static void YerlesimiDuzenle(Form form, Panel pnlUst, Panel pnlYan, Control pnlOrta)
        {
            pnlOrta.BringToFront();
            pnlUst.SendToBack();
        }

        public static PictureBox KartliPictureBoxOlustur(
            TableLayoutPanel tablo,
            int sutun,
            int satir,
            string baslik,
            Color? arkaRenk = null,
            Control altKontrolAlani = null,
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
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold),
                ForeColor = KoyuYazi,
                BackColor = Color.White
            };
            pnlKartUst.Controls.Add(lbl);

            if (sagUstRozet != null)
            {
                sagUstRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                sagUstRozet.Location = new Point(pnlKartUst.Width - sagUstRozet.Width - 2, 2);
                pnlKartUst.Resize += (s, e) =>
                {
                    sagUstRozet.Location = new Point(pnlKartUst.Width - sagUstRozet.Width - 2, 2);
                };
                pnlKartUst.Controls.Add(sagUstRozet);
            }

            PictureBox pb = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = arkaRenk ?? Color.FromArgb(244, 248, 253)
            };

            if (altKontrolAlani != null)
            {
                altKontrolAlani.Dock = DockStyle.Bottom;
                altKontrolAlani.BackColor = Color.White;
                kart.Controls.Add(altKontrolAlani);
            }

            kart.Controls.Add(pb);
            kart.Controls.Add(pnlKartUst);
            tablo.Controls.Add(kart, sutun, satir);
            return pb;
        }

        public static void FormGecisYap(Form mevcutForm, Form hedefForm)
        {
            // Bazı formlar "Ana Menü" için new Form1() gönderiyor: yeni kopya açmak yerine
            // mevcut ana menüye dön ve gereksiz oluşturulan kopyayı at.
            if (hedefForm is Form1 && AnaFormuBul(hedefForm) != null)
            {
                hedefForm.Dispose();
                AnaFormaDon(mevcutForm);
                return;
            }

            AnaMenuyeDonusBagla(hedefForm);
            PencereAnimasyonunuKapat(mevcutForm);
            PencereAnimasyonunuKapat(hedefForm);

            hedefForm.FormBorderStyle = FormBorderStyle.Sizable;
            hedefForm.MaximizeBox = true;
            hedefForm.StartPosition = FormStartPosition.Manual;
            hedefForm.Bounds = mevcutForm.WindowState == FormWindowState.Normal
                ? mevcutForm.Bounds
                : mevcutForm.RestoreBounds;
            hedefForm.WindowState = mevcutForm.WindowState;

            hedefForm.Show();
            hedefForm.Update();

            GecisteFormuKapat(mevcutForm);
        }
        public static Button OvalNavButonOlustur(string metin, bool doluMavi, int genislik = 115, int yukseklik = 36)
        {
            Color arkaPlan = doluMavi ? Color.FromArgb(2, 132, 199) : Color.FromArgb(240, 249, 255);
            Color yaziRengi = doluMavi ? Color.White : Color.FromArgb(3, 105, 161);
            Color cerceveRengi = doluMavi ? Color.FromArgb(2, 132, 199) : Color.FromArgb(186, 230, 253);

            Button btn = new Button
            {
                Text = metin,
                Size = new Size(genislik, yukseklik),
                BackColor = arkaPlan,
                ForeColor = yaziRengi,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            GraphicsPath KapsulYoluOlustur()
            {
                Rectangle rect = new Rectangle(1, 1, btn.Width - 3, btn.Height - 3);
                int r = Math.Max(1, rect.Height);
                GraphicsPath path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, r, r, 90, 180);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 180);
                path.CloseFigure();
                return path;
            }

            void RegionGuncelle()
            {
                if (btn.Width <= 4 || btn.Height <= 4) return;

                using GraphicsPath path = KapsulYoluOlustur();
                Region eskiRegion = btn.Region;
                btn.Region = new Region(path);
                eskiRegion?.Dispose();
            }

            RegionGuncelle();
            btn.SizeChanged += (s, e) => RegionGuncelle();

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using GraphicsPath path = KapsulYoluOlustur();
                using SolidBrush bgBrush = new SolidBrush(arkaPlan);
                e.Graphics.FillPath(bgBrush, path);

                if (!doluMavi)
                {
                    using Pen borderPen = new Pen(cerceveRengi, 1.5f);
                    e.Graphics.DrawPath(borderPen, path);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    btn.Text,
                    btn.Font,
                    btn.ClientRectangle,
                    yaziRengi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            };

            btn.Disposed += (s, e) =>
            {
                btn.Region?.Dispose();
                btn.Region = null;
            };

            return btn;
        }

        /// <summary>
        /// İstenen arka plan rengine sahip pürüzsüz yuvarlak kapsül (pill) Button üretir.
        /// </summary>
        public static Button YuvarlakButonOlustur(string metin, Color arkaPlan, Color yaziRengi, int genislik = 120, int yukseklik = 36)
        {
            bool acikZemin = arkaPlan == Color.White || (arkaPlan.R > 225 && arkaPlan.G > 235 && arkaPlan.B > 245);
            Color gercekArka = arkaPlan == Color.White ? AcikMaviZemin : arkaPlan;
            Color gercekYazi = arkaPlan == Color.White ? KoyuMaviYazi : yaziRengi;
            Color cerceveRengi = acikZemin ? AcikMaviKenar : Color.Transparent;

            Button btn = new Button
            {
                Text = metin,
                Size = new Size(genislik, yukseklik),
                BackColor = gercekArka,
                ForeColor = gercekYazi,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.3f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            GraphicsPath KapsulYolu()
            {
                Rectangle rect = new Rectangle(1, 1, Math.Max(2, btn.Width - 3), Math.Max(2, btn.Height - 3));
                return ModernKartPanel.YuvarlakKoseYolu(rect, rect.Height / 2);
            }

            void BolgeYenile()
            {
                if (btn.Width <= 4 || btn.Height <= 4) return;
                using GraphicsPath yol = ModernKartPanel.YuvarlakKoseYolu(new Rectangle(0, 0, btn.Width, btn.Height), btn.Height / 2);
                Region eski = btn.Region;
                btn.Region = new Region(yol);
                eski?.Dispose();
            }

            BolgeYenile();
            btn.SizeChanged += (s, e) => BolgeYenile();

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using GraphicsPath yol = KapsulYolu();
                using SolidBrush firca = new SolidBrush(btn.BackColor);
                e.Graphics.FillPath(firca, yol);

                if (cerceveRengi != Color.Transparent)
                {
                    using Pen kalem = new Pen(cerceveRengi, 1.3f);
                    e.Graphics.DrawPath(kalem, yol);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    btn.Text,
                    btn.Font,
                    btn.ClientRectangle,
                    btn.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            };

            btn.Disposed += (s, e) =>
            {
                btn.Region?.Dispose();
                btn.Region = null;
            };

            return btn;
        }

        /// <summary>
        /// Yuvarlatılmış köşeli ModernKartPanel içinde başlık etiketi, hap rozet ve PictureBox üretir.
        /// </summary>
        public static ModernKartPanel ModernResimKartiOlustur(
            string baslik,
            string rozetMetin,
            Color rozetArka,
            Color rozetYazi,
            out PictureBox pb,
            out Label lblBaslikOut,
            out Label lblRozet)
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
            kart.Controls.Add(pnlKartUst);

            lblRozet = new Label
            {
                Text = rozetMetin,
                Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
                ForeColor = rozetYazi,
                BackColor = rozetArka,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(10, 3, 10, 3),
                TextAlign = ContentAlignment.MiddleCenter
            };
            void RozetYuvarlat(Label rLbl)
            {
                if (rLbl.Width <= 4 || rLbl.Height <= 4) return;
                using var yol = ModernKartPanel.YuvarlakKoseYolu(new Rectangle(0, 0, rLbl.Width, rLbl.Height), rLbl.Height / 2);
                Region eski = rLbl.Region;
                rLbl.Region = new Region(yol);
                eski?.Dispose();
            }
            lblRozet.SizeChanged += (s, e) => RozetYuvarlat((Label)s);
            lblRozet.Disposed += (s, e) => { ((Label)s).Region?.Dispose(); ((Label)s).Region = null; };
            pnlKartUst.Controls.Add(lblRozet);

            lblBaslikOut = new Label
            {
                Text = baslik,
                UseMnemonic = false,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold),
                ForeColor = KoyuYazi,
                BackColor = Color.White,
                Dock = DockStyle.Left,
                AutoSize = true,
                Padding = new Padding(0, 3, 0, 0)
            };
            pnlKartUst.Controls.Add(lblBaslikOut);

            pb = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = TemaZemin
            };
            kart.Controls.Add(pb);
            pb.BringToFront();

            return kart;
        }

        public static ModernKartPanel ModernOzetPaneliOlustur(Point konum, Size boyut)
        {
            return new ModernKartPanel
            {
                Location = konum,
                Size = boyut,
                KartArkaPlan = AcikMaviZemin,
                KenarlikRengi = AcikMaviKenar,
                Padding = new Padding(12)
            };
        }

        public static Panel ModernAltDurumCubuguOlustur(Form form, string rozetMetin, out Label lblDurum, out Label lblAltRozet)
        {
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                BackColor = AcikMaviZemin,
                Padding = new Padding(18, 8, 18, 8)
            };
            pnlAlt.Paint += (s, e) =>
            {
                using Pen ustCizgi = new Pen(AcikMaviKenar, 1.2f);
                e.Graphics.DrawLine(ustCizgi, 0, 0, pnlAlt.Width, 0);
            };

            lblAltRozet = new Label
            {
                Text = rozetMetin,
                Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold),
                ForeColor = BirincilMavi,
                BackColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(12, 4, 12, 4),
                TextAlign = ContentAlignment.MiddleCenter
            };
            lblAltRozet.SizeChanged += (s, e) =>
            {
                Label l = (Label)s;
                if (l.Width <= 4 || l.Height <= 4) return;
                using var yol = ModernKartPanel.YuvarlakKoseYolu(new Rectangle(0, 0, l.Width, l.Height), l.Height / 2);
                Region eski = l.Region;
                l.Region = new Region(yol);
                eski?.Dispose();
            };
            lblAltRozet.Disposed += (s, e) => { ((Label)s).Region?.Dispose(); ((Label)s).Region = null; };
            pnlAlt.Controls.Add(lblAltRozet);

            lblDurum = new Label
            {
                Text = "Hazır.",
                UseMnemonic = false,
                Font = new Font("Segoe UI Semibold", 9.1f),
                ForeColor = KoyuMaviYazi,
                BackColor = AcikMaviZemin,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlAlt.Controls.Add(lblDurum);
            lblDurum.BringToFront();

            form.Controls.Add(pnlAlt);
            return pnlAlt;
        }

        public static void AnaFormaDon(Form mevcutForm)
        {
            Form1 anaForm = AnaFormuBul(mevcutForm) ?? new Form1();
            PencereAnimasyonunuKapat(mevcutForm);
            PencereAnimasyonunuKapat(anaForm);

            anaForm.StartPosition = FormStartPosition.Manual;
            anaForm.Bounds = mevcutForm.WindowState == FormWindowState.Normal
                ? mevcutForm.Bounds
                : mevcutForm.RestoreBounds;
            anaForm.WindowState = mevcutForm.WindowState;

            anaForm.Show();
            anaForm.BringToFront();
            anaForm.Update();

            if (mevcutForm != anaForm)
                GecisteFormuKapat(mevcutForm);
        }

        public static string ResimDosyasiSec(string baslik = "Resim Seçiniz")
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = baslik,
                Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.tif"
            };
            return ofd.ShowDialog() == DialogResult.OK ? ofd.FileName : null;
        }

        private static int FormdanHaftaNoBul(Form form)
        {
            if (form == null) return 0;
            string ad = form.GetType().Name;
            if (!ad.StartsWith("Hafta", StringComparison.Ordinal)) return 0;
            int i = 5;
            while (i < ad.Length && char.IsDigit(ad[i])) i++;
            return int.TryParse(ad.Substring(5, i - 5), out int h) ? h : 0;
        }

        public static (string Baslik, string FormAdi, Func<Form> Olustur)[] HaftaninOdevleriniGetir(int haftaNo)
        {
            return haftaNo switch
            {
                1 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Gri Ton Geçişli Matris", nameof(Hafta1Odev1), () => new Hafta1Odev1()),
                    ("Ödev 2 • İkili Daire Görüntüsü", nameof(Hafta1Odev2), () => new Hafta1Odev2()),
                    ("Ödev 3 • Örnekleme ve Nicemleme", nameof(Hafta1Odev3), () => new Hafta1Odev3()),
                    ("Ödev 4 • Mozaik ve Piksel Okuma", nameof(Hafta1Odev4), () => new Hafta1Odev4()),
                    ("Ödev 5 • Yapay Renklendirme (R00/0G0/00B)", nameof(Hafta1Odev5), () => new Hafta1Odev5()),
                    ("Ödev 6 • Bantların Gri Gösterimi", nameof(Hafta1Odev6), () => new Hafta1Odev6()),
                    ("Ödev 7 • RGB Kanal Sıralama", nameof(Hafta1Odev7), () => new Hafta1Odev7()),
                    ("Ödev 8 • Bit Derinliği (8→1 Bit)", nameof(Hafta1Odev8), () => new Hafta1Odev8())
                },
                2 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Dinamik Parlaklık", nameof(Hafta2Odev1), () => new Hafta2Odev1()),
                    ("Ödev 2 • Çift Sürgülü Eşikleme", nameof(Hafta2Odev2), () => new Hafta2Odev2()),
                    ("Ödev 3 • Histogram Sıkıştırma", nameof(Hafta2Odev3), () => new Hafta2Odev3()),
                    ("Ödev 4 • Histogramla Kontrast Germe", nameof(Hafta2Odev4), () => new Hafta2Odev4()),
                    ("Ödev 5 • Renkli Kontrast Karşılaştırma", nameof(Hafta2Odev5), () => new Hafta2Odev5()),
                    ("Ödev 6 • Poligon ROI İşlemleri", nameof(Hafta2Odev6), () => new Hafta2Odev6()),
                    ("Ödev 7 • Kanal Histogramları ve Yorum", nameof(Hafta2Odev7), () => new Hafta2Odev7()),
                    ("Ödev 8 • 10 Nokta ile Renklendirme", nameof(Hafta2Odev8), () => new Hafta2Odev8()),
                    ("Ödev 9 • Gece Görüş Algoritması", nameof(Hafta2Odev9), () => new Hafta2Odev9()),
                    ("Ödev 10 • 16M Renk Spektrumu ve Palet", nameof(Hafta2Odev10), () => new Hafta2Odev10())
                },
                3 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Taşıma ve Açılı Aynalama", nameof(Hafta3Odev1), () => new Hafta3Odev1()),
                    ("Ödev 2 • 4 Kenardan Kaydırma (Shear)", nameof(Hafta3Odev2), () => new Hafta3Odev2()),
                    ("Ödev 3 • İki Nokta Ekseniyle Aynalama", nameof(Hafta3Odev3), () => new Hafta3Odev3()),
                    ("Ödev 4 • Büyütme ve Alias Çözümü", nameof(Hafta3Odev4), () => new Hafta3Odev4()),
                    ("Ödev 5 • İki Nokta Arası Kırpma", nameof(Hafta3Odev5), () => new Hafta3Odev5()),
                    ("Ödev 6 • Yüzdelik Küçültme", nameof(Hafta3Odev6), () => new Hafta3Odev6()),
                    ("Ödev 7 • Seçilen Nokta Etrafında Döndürme", nameof(Hafta3Odev7), () => new Hafta3Odev7()),
                    ("Ödev 8 • Tutamaçlarla Ölçekleme", nameof(Hafta3Odev8), () => new Hafta3Odev8()),
                    ("Ödev 9 • Piksel Değiştirme vs İnterpolasyon", nameof(Hafta3Odev9), () => new Hafta3Odev9()),
                    ("Ödev 10 • Çerçeveli Döndürme", nameof(Hafta3Odev10), () => new Hafta3Odev10()),
                    ("Ödev 11 • 50 px Shear ile Döndürme", nameof(Hafta3Odev11), () => new Hafta3Odev11()),
                    ("Ödev 12 • Alias Giderme ve Shear Döndürme", nameof(Hafta3Odev12), () => new Hafta3Odev12()),
                    ("Ödev 13 • Fare Çizgisiyle Kırpma", nameof(Hafta3Odev13), () => new Hafta3Odev13())
                },
                4 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Perspektif Düzeltme (Gauss-Jordan)", nameof(Hafta4Odev1), () => new Hafta4Odev1())
                },
                5 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Mean / Median / Gauss Karşılaştırma", nameof(Hafta5Odev1), () => new Hafta5Odev1()),
                    ("Ödev 2 • Conservative & Crimmins Filtreleri", nameof(Hafta5Odev2), () => new Hafta5Odev2()),
                    ("Ödev 3a • Tabelayı Buzlu Cama Çevirme", nameof(Hafta5Odev3a), () => new Hafta5Odev3a()),
                    ("Ödev 3b/4 • Gauss Standart Sapma (σ) Etkisi", nameof(Hafta5Odev4), () => new Hafta5Odev4()),
                    ("Ödev 5 • Çoklu Noktayla Dış Alan Bulanıklaştırma", nameof(Hafta5Odev5), () => new Hafta5Odev5()),
                    ("Ödev 6 • Fare Takip Eden Blur Tool", nameof(Hafta5Odev6), () => new Hafta5Odev6()),
                    ("Ödev 7 • Mod Filtresi ve Karşılaştırma", nameof(Hafta5Odev7), () => new Hafta5Odev7()),
                    ("Ödev 8 • Piramit Ağırlıklı Bulanıklaştırma", nameof(Hafta5Odev8), () => new Hafta5Odev8())
                },
                6 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Mean / Median / Gauss ile Netleştirme", nameof(Hafta6Odev1), () => new Hafta6Odev1()),
                    ("Ödev 2 • Kademeli Matris Boyutuyla Netleştirme", nameof(Hafta6Odev2), () => new Hafta6Odev2()),
                    ("Ödev 3 • Normalizasyonlu Netleştirme", nameof(Hafta6Odev3), () => new Hafta6Odev3()),
                    ("Ödev 4 • Çokgen Seçimli İç Net / Dış Bulanık", nameof(Hafta6Odev4), () => new Hafta6Odev4()),
                    ("Ödev 5 • Fare Takip Eden Sharpen Aracı", nameof(Hafta6Odev5), () => new Hafta6Odev5()),
                    ("Ödev 6 • Otomatik Bölge Netleştirme", nameof(Hafta6Odev6), () => new Hafta6Odev6())
                },
                7 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • 5 Kenar Bulma Algoritması", nameof(Hafta7Odev1), () => new Hafta7Odev1()),
                    ("Ödev 2 • Çelik Çizgi Açısı ve 360° Skala", nameof(Hafta7Odev2), () => new Hafta7Odev2()),
                    ("Ödev 3 • W6–W7 Hazır Kodlu Algoritmalar", nameof(Hafta7Odev3), () => new Hafta7Odev3()),
                    ("Ödev 4 • 3 Farklı Compass Matris Türü", nameof(Hafta7Odev4), () => new Hafta7Odev4()),
                    ("Ödev 5 • Düz ve Dağınık Çizgide Açı Hesabı", nameof(Hafta7Odev5), () => new Hafta7Odev5()),
                    ("Ödev 6 • Kirsch & List<int[,]> Uygulaması", nameof(Hafta7Odev6), () => new Hafta7Odev6()),
                    ("Ödev 7 (Araştırma) • Sobel Seam Carving", nameof(Hafta7Odev7), () => new Hafta7Odev7())
                },
                8 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Ceviz ve Fındık Ayırma / Sayma", nameof(Hafta8Odev1), () => new Hafta8Odev1()),
                    ("Ödev 2 • Arka Plan Çıkarma ve Montaj", nameof(Hafta8Odev2), () => new Hafta8Odev2()),
                    ("Ödev 3 • 9'luk Kare vs 5'lik Artı Morfoloji", nameof(Hafta8Odev3), () => new Hafta8Odev3()),
                    ("Ödev 4 • Madeni Para Sayma ve Yazı/Tura", nameof(Hafta8Odev4), () => new Hafta8Odev4())
                },
                9 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Gece Görüş Kamerası (+ Gamma)", nameof(Hafta9Odev1), () => new Hafta9Odev1()),
                    ("Ödev 2 • Gölgeli Kağıtta Yazı/Resim Okuma", nameof(Hafta9Odev2), () => new Hafta9Odev2()),
                    ("Araştırma 2 • HIPR2 Operatörleri (FFT/Log/HistEq)", nameof(Hafta9Arastirma2), () => new Hafta9Arastirma2()),
                    ("Ödev 3 • İki Resmi Ölçekli Toplama", nameof(Hafta9Odev3), () => new Hafta9Odev3()),
                    ("Ödev 4 • Bantta YSA İçin Siyah-Beyaz Ayırma", nameof(Hafta9Odev4), () => new Hafta9Odev4()),
                    ("Ödev 5 • Hareket Sensörü ve Eksen Dönüşü", nameof(Hafta9Odev5), () => new Hafta9Odev5()),
                    ("Ödev 6 • Ağaç / İnsan Ayrımı ve Artikel (+)", nameof(Hafta9Odev6), () => new Hafta9Odev6()),
                    ("Ödev 7 • Değişken Işıkta Konveyör Bant", nameof(Hafta9Odev7), () => new Hafta9Odev7()),
                    ("Ödev 8 • Açılı ve Yarı Saydam Yazı", nameof(Hafta9Odev8), () => new Hafta9Odev8()),
                    ("Ödev 9 • Gölgeli Belgede Gelişmiş İyileştirme", nameof(Hafta9Odev9), () => new Hafta9Odev9()),
                    ("Ödev 10 • Foto-Kapan ve Otomatik Zoom", nameof(Hafta9Odev10), () => new Hafta9Odev10()),
                    ("Ödev 11 • Gece Cam Yansıması Giderme", nameof(Hafta9Odev11), () => new Hafta9Odev11()),
                    ("Ödev 12 • Küçük Hareket/Gölge Eleyen Foto-Kapan", nameof(Hafta9Odev12), () => new Hafta9Odev12())
                },
                10 => new (string, string, Func<Form>)[]
                {
                    ("Ödev 1 • Mantıksal Operatörlerle Arka Plan", nameof(Hafta10Odev1), () => new Hafta10Odev1()),
                    ("Ödev 2 • Bit 0 ve Bit 5 Toplama/Çıkarma", nameof(Hafta10Odev2), () => new Hafta10Odev2()),
                    ("Ödev 3 • Bit 0'ı Sıfırlama, 7 Biti Koruma", nameof(Hafta10Odev3), () => new Hafta10Odev3()),
                    ("Ödev 4 • Bit Kaydırma (Bit Shift)", nameof(Hafta10Odev4), () => new Hafta10Odev4())
                },
                _ => Array.Empty<(string, string, Func<Form>)>()
            };
        }

        private sealed class ModernMenuRenkTablosu : ProfessionalColorTable
        {
            public override Color MenuBorder => AcikMaviKenar;
            public override Color MenuItemBorder => AcikMaviKenar;
            public override Color MenuItemSelected => Color.FromArgb(224, 242, 254);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(224, 242, 254);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(224, 242, 254);
            public override Color MenuItemPressedGradientBegin => AcikMaviZemin;
            public override Color MenuItemPressedGradientEnd => AcikMaviZemin;
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
            public override Color SeparatorDark => KartKenar;
            public override Color SeparatorLight => Color.White;
        }

        private static ContextMenuStrip ModernMenuTemeliOlustur()
        {
            return new ContextMenuStrip
            {
                Font = new Font("Segoe UI", 9.3f),
                BackColor = Color.White,
                ForeColor = KoyuYazi,
                ShowImageMargin = false,
                Renderer = new ToolStripProfessionalRenderer(new ModernMenuRenkTablosu())
            };
        }

        public static ContextMenuStrip HaftaOdevMenusuOlustur(Form mevcutForm, int haftaNo, bool tumHaftalariEkle = false)
        {
            ContextMenuStrip menu = ModernMenuTemeliOlustur();

            string aktifAd = mevcutForm?.GetType().Name ?? string.Empty;
            var odevler = HaftaninOdevleriniGetir(haftaNo);
            foreach (var (baslik, formAdi, olustur) in odevler)
            {
                bool aktifMi = string.Equals(aktifAd, formAdi, StringComparison.Ordinal);
                ToolStripMenuItem oge = new ToolStripMenuItem((aktifMi ? "✓  " : "    ") + baslik)
                {
                    Font = aktifMi ? new Font("Segoe UI Semibold", 9.3f, FontStyle.Bold) : menu.Font,
                    ForeColor = aktifMi ? KoyuMaviYazi : KoyuYazi,
                    Padding = new Padding(6, 3, 10, 3)
                };
                oge.Click += (s, e) =>
                {
                    if (!aktifMi) FormGecisYap(mevcutForm, olustur());
                };
                menu.Items.Add(oge);
            }

            if (tumHaftalariEkle)
            {
                menu.Items.Add(new ToolStripSeparator());
                ToolStripMenuItem tumu = new ToolStripMenuItem("    Tüm Haftalar (1–10)")
                {
                    Padding = new Padding(6, 3, 10, 3)
                };
                if (tumu.DropDown is ToolStripDropDownMenu tumuAcilir)
                    tumuAcilir.ShowImageMargin = false;

                for (int h = 1; h <= 10; h++)
                {
                    ToolStripMenuItem haftaAlt = new ToolStripMenuItem($"Hafta {h}")
                    {
                        Padding = new Padding(6, 3, 10, 3)
                    };
                    if (haftaAlt.DropDown is ToolStripDropDownMenu haftaAcilir)
                        haftaAcilir.ShowImageMargin = false;

                    foreach (var (baslik, formAdi, olustur) in HaftaninOdevleriniGetir(h))
                    {
                        bool aktifMi = string.Equals(aktifAd, formAdi, StringComparison.Ordinal);
                        ToolStripMenuItem altOge = new ToolStripMenuItem((aktifMi ? "✓  " : "    ") + baslik)
                        {
                            Font = aktifMi ? new Font("Segoe UI Semibold", 9.3f, FontStyle.Bold) : menu.Font,
                            ForeColor = aktifMi ? KoyuMaviYazi : KoyuYazi,
                            Padding = new Padding(6, 3, 10, 3)
                        };
                        altOge.Click += (s, e) =>
                        {
                            if (!aktifMi) FormGecisYap(mevcutForm, olustur());
                        };
                        haftaAlt.DropDownItems.Add(altOge);
                    }
                    tumu.DropDownItems.Add(haftaAlt);
                }
                menu.Items.Add(tumu);
            }

            return menu;
        }

        public static ContextMenuStrip TumHaftalarMenusuOlustur(Form mevcutForm)
        {
            ContextMenuStrip menu = ModernMenuTemeliOlustur();
            for (int h = 1; h <= 10; h++)
            {
                ToolStripMenuItem haftaAlt = new ToolStripMenuItem($"Hafta {h}")
                {
                    Padding = new Padding(6, 3, 10, 3)
                };
                if (haftaAlt.DropDown is ToolStripDropDownMenu haftaAcilir)
                    haftaAcilir.ShowImageMargin = false;

                foreach (var (baslik, _, olustur) in HaftaninOdevleriniGetir(h))
                {
                    ToolStripMenuItem altOge = new ToolStripMenuItem(baslik)
                    {
                        Padding = new Padding(6, 3, 10, 3)
                    };
                    altOge.Click += (s, e) => FormGecisYap(mevcutForm, olustur());
                    haftaAlt.DropDownItems.Add(altOge);
                }
                menu.Items.Add(haftaAlt);
            }
            return menu;
        }
    }
}
