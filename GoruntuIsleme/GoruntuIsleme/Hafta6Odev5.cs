using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    public class Hafta6Odev5 : Form
    {
        private PictureBox pbTuval;
        private Label lblBoyut, lblYaricapDeger, lblSiddetDeger, lblKoordinat;
        private TrackBar trkYaricap, trkSiddet;
        private RadioButton rbModHover, rbModBoya;
        private ComboBox cmbAlgoritma;

        private Bitmap _orijinalBitmap;
        private Bitmap _netTamBitmap;
        private Bitmap _calismaBitmap;

        private Point _mouseKonum = new Point(-1, -1);
        private bool _mouseIceride = false;
        private bool _cizimYapiliyor = false;
        private int _yaricap = 45;
        private double _siddet = 1.2;

        private readonly Color RenkArkaPlan = Color.FromArgb(244, 247, 251);
        private readonly Color RenkLacivert = Color.FromArgb(26, 54, 93);
        private readonly Color RenkMavi = Color.FromArgb(14, 165, 233);
        private readonly Color RenkAcikMavi = Color.FromArgb(224, 242, 254);
        private readonly Color RenkMetinKoyu = Color.FromArgb(30, 41, 59);
        private readonly Color RenkMetinGri = Color.FromArgb(100, 116, 139);

        public Hafta6Odev5()
        {
            Text = "Hafta 6 - Ödev 5 | Mouse Takip Eden Netleştirme Fırçası";
            Size = new Size(1280, 780);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = RenkArkaPlan;
            Font = new Font("Segoe UI", 9.5f);

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            // 1. SAĞ KONTROL PANELİ
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 315,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Controls.Add(pnlSag);

            // 2. ÜST BAŞLIK BARI
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = RenkArkaPlan,
                Padding = new Padding(16, 14, 16, 10)
            };
            Controls.Add(pnlUst);

            FlowLayoutPanel pnlNavButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 395,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 0)
            };
            pnlUst.Controls.Add(pnlNavButonlar);

            Button btnSonraki = StilButon("Ödev 6 →", RenkMavi, Color.White, 115, 36);
            btnSonraki.Margin = new Padding(8, 0, 0, 0);
            btnSonraki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev6());
            pnlNavButonlar.Controls.Add(btnSonraki);

            Button btnAnaMenu = StilButon("Ana Menü", Color.White, RenkMavi, 115, 36);
            btnAnaMenu.Margin = new Padding(8, 0, 0, 0);
            btnAnaMenu.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Form1());
            pnlNavButonlar.Controls.Add(btnAnaMenu);

            Button btnOnceki = StilButon("← Ödev 4", Color.White, RenkMavi, 115, 36);
            btnOnceki.Click += (s, e) => FormGezintiYardimcisi.FormGecisYap(this, new Hafta6Odev4());
            pnlNavButonlar.Controls.Add(btnOnceki);

            Label lblRozet = new Label
            {
                Text = "Hafta 6 • Ödev 5",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                Location = new Point(20, 20),
                Padding = new Padding(8, 4, 8, 4)
            };
            pnlUst.Controls.Add(lblRozet);

            Label lblBaslik = new Label
            {
                Text = "İnteraktif Mouse Netleştirme (Sharpen) Aracı",
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Location = new Point(215, 19)
            };
            pnlUst.Controls.Add(lblBaslik);

            // SAĞ KONTROL PANELİ İÇERİĞİ
            Label lblPanelBaslik = new Label
            {
                Text = "FIRÇA VE NETLEŞTİRME AYARLARI",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 14),
                AutoSize = true
            };
            pnlSag.Controls.Add(lblPanelBaslik);

            Button btnFotoSec = StilButon("Fotoğraf Seç", RenkLacivert, Color.White, 182, 36);
            btnFotoSec.Location = new Point(16, 42);
            btnFotoSec.Click += BtnFotoSec_Click;
            pnlSag.Controls.Add(btnFotoSec);

            Button btnSifirla = StilButon("Sıfırla", Color.White, RenkMavi, 90, 36);
            btnSifirla.Location = new Point(206, 42);
            btnSifirla.FlatAppearance.BorderSize = 1;
            btnSifirla.FlatAppearance.BorderColor = Color.FromArgb(186, 230, 253);
            btnSifirla.Click += (s, e) =>
            {
                if (_orijinalBitmap == null) return;
                _calismaBitmap?.Dispose();
                _calismaBitmap = (Bitmap)_orijinalBitmap.Clone();
                pbTuval.Image = _calismaBitmap;
                pbTuval.Invalidate();
            };
            pnlSag.Controls.Add(btnSifirla);

            // Fırça Yarıçapı
            lblYaricapDeger = new Label { Text = "Fırça Yarıçapı: 45 px", ForeColor = RenkMetinKoyu, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(16, 90), AutoSize = true };
            pnlSag.Controls.Add(lblYaricapDeger);

            trkYaricap = new TrackBar { Location = new Point(16, 112), Width = 280, Height = 36, AutoSize = false, Minimum = 15, Maximum = 130, Value = 45, TickFrequency = 10 };
            trkYaricap.Scroll += (s, e) =>
            {
                _yaricap = trkYaricap.Value;
                lblYaricapDeger.Text = $"Fırça Yarıçapı: {_yaricap} px";
                pbTuval.Invalidate();
            };
            pnlSag.Controls.Add(trkYaricap);

            // Netleştirme Şiddeti
            lblSiddetDeger = new Label { Text = "Netleştirme Şiddeti: 1.2x", ForeColor = RenkMetinKoyu, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(16, 156), AutoSize = true };
            pnlSag.Controls.Add(lblSiddetDeger);

            trkSiddet = new TrackBar { Location = new Point(16, 178), Width = 280, Height = 36, AutoSize = false, Minimum = 5, Maximum = 30, Value = 12, TickFrequency = 3 };
            trkSiddet.Scroll += (s, e) =>
            {
                _siddet = trkSiddet.Value / 10.0;
                lblSiddetDeger.Text = $"Netleştirme Şiddeti: {_siddet:F1}x";
                NetOnbellegiGuncelle();
                pbTuval.Invalidate();
            };
            pnlSag.Controls.Add(trkSiddet);

            // Algoritma Seçimi
            Label lblAlg = new Label { Text = "Netleştirme Algoritması:", ForeColor = RenkMetinGri, Location = new Point(16, 224), AutoSize = true };
            pnlSag.Controls.Add(lblAlg);

            cmbAlgoritma = new ComboBox { Location = new Point(16, 246), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAlgoritma.Items.AddRange(new object[] { "Unsharp Mask (Kenar Güçlendirme)", "Çekirdek Matris (Konvolüsyon)" });
            cmbAlgoritma.SelectedIndex = 0;
            cmbAlgoritma.SelectedIndexChanged += (s, e) => { NetOnbellegiGuncelle(); pbTuval.Invalidate(); };
            pnlSag.Controls.Add(cmbAlgoritma);

            // Çalışma Modu
            GroupBox grpMod = new GroupBox
            {
                Text = "Fırça Çalışma Modu",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(16, 294),
                Size = new Size(280, 84)
            };
            pnlSag.Controls.Add(grpMod);

            rbModHover = new RadioButton { Text = "Canlı Mercek (Mouse Gezdirdikçe)", Location = new Point(12, 24), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbModBoya = new RadioButton { Text = "Kalıcı Fırça (Sol Tıkla Boya)", Location = new Point(12, 50), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = RenkMetinKoyu };
            rbModHover.CheckedChanged += (s, e) => pbTuval.Invalidate();
            grpMod.Controls.AddRange(new Control[] { rbModHover, rbModBoya });

            // Bilgilendirme Kartı
            Panel pnlOzet = new Panel
            {
                Location = new Point(16, 392),
                Size = new Size(280, 260),
                BackColor = Color.FromArgb(241, 248, 255),
                Padding = new Padding(12)
            };
            pnlSag.Controls.Add(pnlOzet);

            Label lblOzetBaslik = new Label
            {
                Text = "İNTERAKTİF KULLANIM",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkLacivert,
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlOzet.Controls.Add(lblOzetBaslik);

            lblKoordinat = new Label
            {
                Text = "İmleç Konumu: (-, -)\n\n" +
                       "• 'Canlı Mercek' modunda mouse resim üzerinde gezdikçe imlecin altındaki dairesel alan anlık netleşir.\n" +
                       "• 'Kalıcı Fırça' modunda sol tuşa basılı tutarak istediğiniz bölgeleri kalıcı netleştirebilirsiniz.\n" +
                       "• Mouse tekerleği ile fırça boyutunu hızlıca değiştirebilirsiniz.",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = RenkMetinKoyu,
                Location = new Point(12, 38),
                Size = new Size(256, 210)
            };
            pnlOzet.Controls.Add(lblKoordinat);

            // SOL ANA TUVAL KARTI
            Panel pnlSol = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 4, 16, 16) };
            Controls.Add(pnlSol);
            pnlSol.BringToFront();

            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(8), Padding = new Padding(12) };
            pnlSol.Controls.Add(kart);

            Panel pnlKartUst = new Panel { Dock = DockStyle.Top, Height = 28, BackColor = Color.Transparent };
            kart.Controls.Add(pnlKartUst);

            lblBoyut = new Label
            {
                Text = "0×0",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = RenkMavi,
                BackColor = RenkAcikMavi,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(6, 3, 6, 3)
            };
            pnlKartUst.Controls.Add(lblBoyut);

            Label lblKartBaslik = new Label
            {
                Text = "Etkileşimli Netleştirme Alanı (Mouse'u Resim Üzerinde Gezdirin)",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = RenkMetinKoyu,
                Dock = DockStyle.Left,
                AutoSize = true
            };
            pnlKartUst.Controls.Add(lblKartBaslik);

            pbTuval = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                Cursor = Cursors.Cross
            };
            pbTuval.MouseEnter += (s, e) => { _mouseIceride = true; pbTuval.Invalidate(); };
            pbTuval.MouseLeave += (s, e) => { _mouseIceride = false; pbTuval.Invalidate(); };
            pbTuval.MouseMove += PbTuval_MouseMove;
            pbTuval.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { _cizimYapiliyor = true; KaliciFircaUygula(e.Location); } };
            pbTuval.MouseUp += (s, e) => _cizimYapiliyor = false;
            pbTuval.MouseWheel += (s, e) =>
            {
                int yeni = Math.Min(130, Math.Max(15, _yaricap + (e.Delta > 0 ? 5 : -5)));
                _yaricap = yeni;
                trkYaricap.Value = yeni;
                lblYaricapDeger.Text = $"Fırça Yarıçapı: {_yaricap} px";
                pbTuval.Invalidate();
            };
            pbTuval.Paint += PbTuval_Paint;
            kart.Controls.Add(pbTuval);
            pbTuval.BringToFront();
        }

        private Button StilButon(string metin, Color arkaPlan, Color yaziRengi, int genislik, int yukseklik)
        {
            bool doluMavi = (arkaPlan == RenkMavi);
            if (arkaPlan == RenkMavi || arkaPlan == Color.White)
            {
                return FormGezintiYardimcisi.OvalNavButonOlustur(metin, doluMavi, genislik, yukseklik);
            }

            Button btn = new Button
            {
                Text = metin,
                Size = new Size(genislik, yukseklik),
                BackColor = arkaPlan,
                ForeColor = yaziRengi,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void BtnFotoSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap yuklenen = new Bitmap(ofd.FileName))
                    {
                        _orijinalBitmap?.Dispose();
                        _orijinalBitmap = new Bitmap(yuklenen.Width, yuklenen.Height, PixelFormat.Format24bppRgb);
                        using (Graphics g = Graphics.FromImage(_orijinalBitmap))
                            g.DrawImage(yuklenen, 0, 0, yuklenen.Width, yuklenen.Height);
                    }

                    _calismaBitmap?.Dispose();
                    _calismaBitmap = (Bitmap)_orijinalBitmap.Clone();
                    pbTuval.Image = _calismaBitmap;
                    lblBoyut.Text = $"{_orijinalBitmap.Width}×{_orijinalBitmap.Height}";
                    NetOnbellegiGuncelle();
                }
            }
        }

        private void NetOnbellegiGuncelle()
        {
            if (_orijinalBitmap == null) return;
            _netTamBitmap?.Dispose();

            int w = _orijinalBitmap.Width, h = _orijinalBitmap.Height;
            BitmapData srcData = _orijinalBitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            int stride = srcData.Stride;
            byte[] src = new byte[stride * h];
            Marshal.Copy(srcData.Scan0, src, 0, src.Length);
            _orijinalBitmap.UnlockBits(srcData);

            byte[] dst = new byte[src.Length];

            if (cmbAlgoritma.SelectedIndex == 1)
            {
                // Çekirdek Matris Konvolüsyon
                int[] matris = { 0, -2, 0, -2, 11, -2, 0, -2, 0 };
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int idx = y * stride + x * 3;
                        if (x == 0 || y == 0 || x == w - 1 || y == h - 1)
                        {
                            dst[idx] = src[idx]; dst[idx + 1] = src[idx + 1]; dst[idx + 2] = src[idx + 2];
                            continue;
                        }
                        int tB = 0, tG = 0, tR = 0, mIdx = 0;
                        for (int j = -1; j <= 1; j++)
                            for (int i = -1; i <= 1; i++)
                            {
                                int nIdx = (y + j) * stride + (x + i) * 3;
                                int wVal = matris[mIdx++];
                                tB += src[nIdx] * wVal; tG += src[nIdx + 1] * wVal; tR += src[nIdx + 2] * wVal;
                            }
                        dst[idx] = ClampByte((int)Math.Round(src[idx] + _siddet * ((tB / 3) - src[idx])));
                        dst[idx + 1] = ClampByte((int)Math.Round(src[idx + 1] + _siddet * ((tG / 3) - src[idx + 1])));
                        dst[idx + 2] = ClampByte((int)Math.Round(src[idx + 2] + _siddet * ((tR / 3) - src[idx + 2])));
                    }
                }
            }
            else
            {
                // 3x3 Mean Bulanık + Unsharp Mask
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int idx = y * stride + x * 3;
                        int tB = 0, tG = 0, tR = 0;
                        for (int j = -1; j <= 1; j++)
                        {
                            int ny = Math.Min(h - 1, Math.Max(0, y + j));
                            int rowOff = ny * stride;
                            for (int i = -1; i <= 1; i++)
                            {
                                int nx = Math.Min(w - 1, Math.Max(0, x + i));
                                int nIdx = rowOff + nx * 3;
                                tB += src[nIdx]; tG += src[nIdx + 1]; tR += src[nIdx + 2];
                            }
                        }
                        int bB = tB / 9, bG = tG / 9, bR = tR / 9;
                        dst[idx] = ClampByte((int)Math.Round(src[idx] + _siddet * (src[idx] - bB)));
                        dst[idx + 1] = ClampByte((int)Math.Round(src[idx + 1] + _siddet * (src[idx + 1] - bG)));
                        dst[idx + 2] = ClampByte((int)Math.Round(src[idx + 2] + _siddet * (src[idx + 2] - bR)));
                    }
                }
            }

            _netTamBitmap = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData dstData = _netTamBitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            _netTamBitmap.UnlockBits(dstData);
        }

        private void PbTuval_MouseMove(object sender, MouseEventArgs e)
        {
            _mouseKonum = e.Location;
            if (_orijinalBitmap == null) return;

            Point resimNokta = EkranToResim(e.Location, out float oran, out _, out _);
            lblKoordinat.Text = $"İmleç Konumu: ({resimNokta.X}, {resimNokta.Y})\n\n" +
                                "• 'Canlı Mercek' modunda mouse resim üzerinde gezdikçe imlecin altındaki dairesel alan anlık netleşir.\n" +
                                "• 'Kalıcı Fırça' modunda sol tuşa basılı tutarak istediğiniz bölgeleri kalıcı netleştirebilirsiniz.\n" +
                                "• Mouse tekerleği ile fırça boyutunu hızlıca değiştirebilirsiniz.";

            if (rbModBoya.Checked && _cizimYapiliyor)
                KaliciFircaUygula(e.Location);

            pbTuval.Invalidate();
        }

        private void KaliciFircaUygula(Point ekranNokta)
        {
            if (_calismaBitmap == null || _netTamBitmap == null) return;
            Point merkez = EkranToResim(ekranNokta, out float oran, out _, out _);
            int resimYaricap = Math.Max(2, (int)Math.Round(_yaricap / oran));

            using (Graphics g = Graphics.FromImage(_calismaBitmap))
            using (GraphicsPath yol = new GraphicsPath())
            {
                yol.AddEllipse(merkez.X - resimYaricap, merkez.Y - resimYaricap, resimYaricap * 2, resimYaricap * 2);
                g.SetClip(yol);
                g.DrawImage(_netTamBitmap, 0, 0, _calismaBitmap.Width, _calismaBitmap.Height);
            }
        }

        private void PbTuval_Paint(object sender, PaintEventArgs e)
        {
            if (_orijinalBitmap == null || _netTamBitmap == null || !_mouseIceride) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Canlı mercek modundaysa imlecin dairesel bölgesine netleştirilmiş görüntüyü anlık çiz
            if (rbModHover.Checked)
            {
                EkranToResim(_mouseKonum, out float oran, out float offsetX, out float offsetY);
                float cizilenW = _orijinalBitmap.Width * oran;
                float cizilenH = _orijinalBitmap.Height * oran;

                GraphicsState durum = e.Graphics.Save();
                using (GraphicsPath daire = new GraphicsPath())
                {
                    daire.AddEllipse(_mouseKonum.X - _yaricap, _mouseKonum.Y - _yaricap, _yaricap * 2, _yaricap * 2);
                    e.Graphics.SetClip(daire);
                    e.Graphics.DrawImage(_netTamBitmap, offsetX, offsetY, cizilenW, cizilenH);
                }
                e.Graphics.Restore(durum);
            }

            // İmleç etrafındaki fırça halkası
            using (Pen disHalka = new Pen(Color.FromArgb(14, 165, 233), 2f))
            using (Pen icHalka = new Pen(Color.White, 1f) { DashStyle = DashStyle.Dash })
            {
                e.Graphics.DrawEllipse(disHalka, _mouseKonum.X - _yaricap, _mouseKonum.Y - _yaricap, _yaricap * 2, _yaricap * 2);
                e.Graphics.DrawEllipse(icHalka, _mouseKonum.X - _yaricap + 2, _mouseKonum.Y - _yaricap + 2, (_yaricap - 2) * 2, (_yaricap - 2) * 2);
            }
        }

        private Point EkranToResim(Point ekran, out float oran, out float offsetX, out float offsetY)
        {
            int imgW = _orijinalBitmap.Width, imgH = _orijinalBitmap.Height;
            int boxW = pbTuval.ClientSize.Width, boxH = pbTuval.ClientSize.Height;

            oran = Math.Min((float)boxW / imgW, (float)boxH / imgH);
            offsetX = (boxW - imgW * oran) / 2f;
            offsetY = (boxH - imgH * oran) / 2f;

            int rx = Math.Min(imgW - 1, Math.Max(0, (int)Math.Round((ekran.X - offsetX) / oran)));
            int ry = Math.Min(imgH - 1, Math.Max(0, (int)Math.Round((ekran.Y - offsetY) / oran)));
            return new Point(rx, ry);
        }

        private byte ClampByte(int v) => (byte)(v < 0 ? 0 : (v > 255 ? 255 : v));
    }
}