using Kule_Oyunu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D; // Grafik kütüphanesi
using System.Media; // Ses için gerekli kütüphane
using System.IO;    // Dosya kontrolü için

namespace Kule_Oyunu
{
    public partial class Form1 : Form
    {
        // --- UI & SİSTEM ---
        private Panel pnlUstBilgi, pnlAltButonlar;
        private Label lblAltin, lblCan, lblDalga, lblSkor;
        private Timer oyunTimer;
        private SoundPlayer muzikCalar;
        private Button btnSes;

        // --- OYUN DURUMLARI ---
        private bool oyunBasladiMi = false;
        private bool oyunBittiMi = false;
        private bool muzikAcik = true;

        // --- OYUN VERİLERİ ---
        private List<Dusman> dusmanlar = new List<Dusman>();
        private List<Kule> kuleler = new List<Kule>();
        private List<Point> yolNoktalari = new List<Point>();

        private int altin = 300;
        private int can = 20;
        private int dalga = 1;
        private int skor = 0;

        // --- SEÇİM VE BİLDİRİM ---
        private Type seciliKuleTipi = null;
        private int seciliKuleFiyati = 0;
        private Kule haritadaSeciliKule = null;

        private string bildirimMesaji = "";
        private int bildirimSayaci = 0;

        // --- SPAWN ---
        private int spawnSayaci = 0;
        private int uretilenDusman = 0;
        private int dalgaDusmanLimiti = 10;

        // --- MENÜ BUTONU ---
        private Rectangle btnBaslaRect;

        public Form1()
        {
            this.Text = "Kule Savunma Oyunu";
            this.Size = new Size(1200, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(20, 20, 25);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // --- MÜZİK KISMI ---

            try
            {
                string dosyaYolu = "muzik.wav";
                if (File.Exists(dosyaYolu))
                {
                    muzikCalar = new SoundPlayer(dosyaYolu);
                    muzikCalar.Load();
                    MuzikBaslat();
                }
                else
                {
                    muzikAcik = false; 
                }
            }
            catch
            {
                muzikAcik = false;
            }

            ArayuzOlustur();
            YoluOlustur();

            btnBaslaRect = new Rectangle(width: 200, height: 80, x: (1200 - 200) / 2, y: (850 - 80) / 2);

            oyunTimer = new Timer();
            oyunTimer.Interval = 16;
            oyunTimer.Tick += OyunDongusu;
            oyunTimer.Start();

            this.MouseClick += Form1_MouseClick;
            this.Paint += Form1_Paint;
            this.MouseMove += (s, e) => { if (seciliKuleTipi != null) this.Invalidate(); };
            this.MouseUp += (s, e) => { if (e.Button == MouseButtons.Right) { SecimiIptalEt(); haritadaSeciliKule = null; } };
        }

        private void MuzikBaslat()
        {
            if (muzikCalar == null || !muzikAcik) return;
            try { muzikCalar.PlayLooping(); } catch { }
        }

        private void MuzikDurdur()
        {
            if (muzikCalar == null) return;
            try { muzikCalar.Stop(); } catch { }
        }

        private void ArayuzOlustur()
        {
            // SES BUTONU
            btnSes = new Button();
            btnSes.Text = "🔊 SES AÇIK";
            btnSes.Size = new Size(80, 40);
            btnSes.Location = new Point(1090, 10);
            btnSes.BackColor = Color.DarkSlateGray;
            btnSes.ForeColor = Color.White;
            btnSes.FlatStyle = FlatStyle.Flat;
            btnSes.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSes.Cursor = Cursors.Hand;
            btnSes.Click += (s, e) => {
                muzikAcik = !muzikAcik;
                if (muzikAcik)
                {
                    btnSes.Text = "🔊 SES AÇIK";
                    btnSes.BackColor = Color.DarkSlateGray;
                    MuzikBaslat();
                }
                else
                {
                    btnSes.Text = "🔇 SES KAPALI";
                    btnSes.BackColor = Color.Red;
                    MuzikDurdur();
                }
            };
            this.Controls.Add(btnSes);

            // ÜST PANEL
            pnlUstBilgi = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(35, 35, 40), Visible = false };
            lblAltin = CreateLabel("💰 300", 20, Color.Gold);
            lblCan = CreateLabel("❤️ 20", 200, Color.Crimson);
            lblDalga = CreateLabel("🌊 1", 350, Color.DeepSkyBlue);
            lblSkor = CreateLabel("🏆 0", 500, Color.LimeGreen);
            pnlUstBilgi.Controls.AddRange(new Control[] { lblAltin, lblCan, lblDalga, lblSkor });
            this.Controls.Add(pnlUstBilgi);

            // ALT PANEL
            pnlAltButonlar = new Panel { Dock = DockStyle.Bottom, Height = 140, BackColor = Color.FromArgb(35, 35, 40), Visible = false };

            pnlAltButonlar.Controls.Add(CreateButton("🏹 OK\n100 G", 20, Color.SeaGreen, typeof(OkKulesi), 100));
            pnlAltButonlar.Controls.Add(CreateButton("✨ BÜYÜ\n200 G", 140, Color.DarkViolet, typeof(BuyuKulesi), 200));
            pnlAltButonlar.Controls.Add(CreateButton("💣 TOP\n250 G", 260, Color.Firebrick, typeof(TopKulesi), 250));

            int sagBaslangic = 1200 - 420;
            pnlAltButonlar.Controls.Add(CreateSpecialButton("❄️ BUZ\n500 G", sagBaslangic, Color.Cyan, typeof(BuzKulesi), 500));
            pnlAltButonlar.Controls.Add(CreateSpecialButton("⚡ LAZER\n1000 G", sagBaslangic + 200, Color.DodgerBlue, typeof(IsinKulesi), 1000));

            this.Controls.Add(pnlAltButonlar);
        }

        private Button CreateButton(string text, int x, Color color, Type tip, int fiyat)
        {
            Button btn = new Button { Text = text, Location = new Point(x, 25), Size = new Size(110, 80), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.Click += (s, e) => KuleSec(tip, fiyat, text, btn);
            return btn;
        }

        private Button CreateSpecialButton(string text, int x, Color color, Type tip, int fiyat)
        {
            Button btn = new Button { Text = text, Location = new Point(x, 15), Size = new Size(180, 100), BackColor = Color.FromArgb(20, 20, 30), ForeColor = color, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.Paint += (s, e) => {
                Rectangle r = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
                e.Graphics.DrawRectangle(new Pen(Color.Gold, 2), r);
            };
            btn.Click += (s, e) => KuleSec(tip, fiyat, text, btn);
            return btn;
        }

        private Label CreateLabel(string text, int x, Color c)
        {
            return new Label { Text = text, Location = new Point(x, 25), AutoSize = true, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = c, BackColor = Color.Transparent };
        }

        private void KuleSec(Type tip, int fiyat, string ad, Button btn)
        {
            if (oyunBittiMi) return;

            haritadaSeciliKule = null;
            if (altin >= fiyat)
            {
                seciliKuleTipi = tip; seciliKuleFiyati = fiyat;
                BildirimGoster($"{ad.Split('\n')[0]} Seçildi.");
            }
            else
            {
                BildirimGoster("Yetersiz Altın!");
            }
        }

        private void SecimiIptalEt() { seciliKuleTipi = null; }

        private void BildirimGoster(string mesaj)
        {
            bildirimMesaji = mesaj;
            bildirimSayaci = 120;
        }

        private void YoluOlustur()
        {
            yolNoktalari.Add(new Point(0, 300)); yolNoktalari.Add(new Point(250, 300)); yolNoktalari.Add(new Point(250, 600));
            yolNoktalari.Add(new Point(700, 600)); yolNoktalari.Add(new Point(700, 250)); yolNoktalari.Add(new Point(1000, 250));
            yolNoktalari.Add(new Point(1000, 700));
        }

        private void OyunDongusu(object sender, EventArgs e)
        {
            if (!oyunBasladiMi)
            {
                this.Invalidate();
                return;
            }

            if (can <= 0)
            {
                if (!oyunBittiMi)
                {
                    oyunBittiMi = true;
                    oyunTimer.Stop();
                    MuzikDurdur();
                    MessageBox.Show($"OYUN BİTTİ!\n\nToplam Skorun: {skor}", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            if (uretilenDusman < dalgaDusmanLimiti)
            {
                spawnSayaci++;
                if (spawnSayaci >= 40)
                {
                    float yeniHiz = 1.5f + (dalga * 0.2f);
                    dusmanlar.Add(new Dusman(yolNoktalari[0], 50 + (dalga * 25), yeniHiz));
                    uretilenDusman++; spawnSayaci = 0;
                }
            }
            else if (dusmanlar.Count == 0) { dalga++; uretilenDusman = 0; dalgaDusmanLimiti += 5; BildirimGoster($"DALGA {dalga} BAŞLADI!"); }

            for (int i = dusmanlar.Count - 1; i >= 0; i--)
            {
                dusmanlar[i].HareketEt(yolNoktalari);
                if (dusmanlar[i].YolBittiMi) { can--; dusmanlar.RemoveAt(i); }
            }

            foreach (var k in kuleler) k.Saldir(dusmanlar);

            for (int i = dusmanlar.Count - 1; i >= 0; i--)
            {
                if (dusmanlar[i].Can <= 0) { altin += 15; skor += 10; dusmanlar.RemoveAt(i); }
            }

            if (bildirimSayaci > 0) bildirimSayaci--;

            lblAltin.Text = "💰 " + altin; lblCan.Text = "❤️ " + can;
            lblDalga.Text = "🌊 " + dalga; lblSkor.Text = "🏆 " + skor;
            this.Invalidate();
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            // MENÜ KONTROLÜ
            if (!oyunBasladiMi)
            {
                if (btnBaslaRect.Contains(e.Location))
                {
                    oyunBasladiMi = true;
                    pnlUstBilgi.Visible = true;
                    pnlAltButonlar.Visible = true;
                    if (muzikCalar != null && muzikAcik) MuzikBaslat();
                }
                return;
            }

            if (oyunBittiMi || e.Y < 80 || e.Y > Height - 140) return;

            bool kuleyeTiklandi = false;
            foreach (var k in kuleler)
            {
                if (Math.Abs(k.Konum.X - e.X) < 20 && Math.Abs(k.Konum.Y - e.Y) < 20)
                {
                    haritadaSeciliKule = k;
                    seciliKuleTipi = null;
                    BildirimGoster("Kule Seçildi");
                    kuleyeTiklandi = true;
                    break;
                }
            }

            if (!kuleyeTiklandi && seciliKuleTipi != null && e.Button == MouseButtons.Left)
            {
                if (altin >= seciliKuleFiyati)
                {
                    Kule k = (Kule)Activator.CreateInstance(seciliKuleTipi);
                    k.Konum = e.Location;
                    kuleler.Add(k);
                    altin -= seciliKuleFiyati;
                    BildirimGoster("Kule İnşa Edildi!");
                    seciliKuleTipi = null;
                }
            }
            else if (!kuleyeTiklandi)
            {
                haritadaSeciliKule = null;
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;

            if (!oyunBasladiMi)
            {
                g.FillRectangle(new SolidBrush(Color.FromArgb(20, 20, 25)), 0, 0, Width, Height);

                string baslik = "KULE SAVUNMA OYUNU";
                Font baslikFont = new Font("Arial", 48, FontStyle.Bold);
                SizeF baslikBoyut = g.MeasureString(baslik, baslikFont);
                g.DrawString(baslik, baslikFont, Brushes.Cyan, (Width - baslikBoyut.Width) / 2, 200);

                string altBaslik = "Developed by Agah Faruk Küçük";
                Font altFont = new Font("Italic", 20, FontStyle.Italic);
                SizeF altBoyut = g.MeasureString(altBaslik, altFont);
                g.DrawString(altBaslik, altFont, Brushes.Gold, (Width - altBoyut.Width) / 2, 280);

                g.FillRectangle(Brushes.DarkGreen, btnBaslaRect);
                g.DrawRectangle(new Pen(Color.Lime, 3), btnBaslaRect);

                string btnYazi = "OYUNA BAŞLA";
                Font btnFont = new Font("Arial", 16, FontStyle.Bold);
                SizeF btnYaziBoyut = g.MeasureString(btnYazi, btnFont);
                g.DrawString(btnYazi, btnFont, Brushes.White,
                    btnBaslaRect.X + (btnBaslaRect.Width - btnYaziBoyut.Width) / 2,
                    btnBaslaRect.Y + (btnBaslaRect.Height - btnYaziBoyut.Height) / 2);

                return;
            }

            // OYUN ALANI
            if (yolNoktalari.Count > 1)
            {
                using (Pen p = new Pen(Color.FromArgb(50, 50, 60), 40) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLines(p, yolNoktalari.ToArray());
                using (Pen p = new Pen(Color.Cyan, 1) { DashStyle = DashStyle.Dot }) g.DrawLines(p, yolNoktalari.ToArray());
            }

            foreach (var k in kuleler)
            {
                bool secili = (k == haritadaSeciliKule);
                int alpha = secili ? 100 : 20;

                if (k is BuzKulesi)
                {
                    using (SolidBrush buzFirca = new SolidBrush(Color.FromArgb(secili ? 120 : 60, 0, 0, 139)))
                    {
                        g.FillEllipse(buzFirca, k.Konum.X - k.Menzil, k.Konum.Y - k.Menzil, k.Menzil * 2, k.Menzil * 2);
                    }
                    g.DrawEllipse(Pens.Cyan, k.Konum.X - k.Menzil, k.Konum.Y - k.Menzil, k.Menzil * 2, k.Menzil * 2);
                }
                else
                {
                    using (SolidBrush menzilFirca = new SolidBrush(Color.FromArgb(alpha, k.Renk)))
                    {
                        g.FillEllipse(menzilFirca, k.Konum.X - k.Menzil, k.Konum.Y - k.Menzil, k.Menzil * 2, k.Menzil * 2);
                    }
                    if (secili) using (Pen p = new Pen(k.Renk, 1)) g.DrawEllipse(p, k.Konum.X - k.Menzil, k.Konum.Y - k.Menzil, k.Menzil * 2, k.Menzil * 2);
                }

                g.FillEllipse(Brushes.Black, k.Konum.X - 15, k.Konum.Y - 15, 30, 30);
                g.FillRectangle(new SolidBrush(k.Renk), k.Konum.X - 12, k.Konum.Y - 12, 24, 24);

                if (k is IsinKulesi && k.SonHedef != null && k.SonHedef.Can > 0)
                {
                    double mesafe = Math.Sqrt(Math.Pow(k.Konum.X - k.SonHedef.Konum.X, 2) + Math.Pow(k.Konum.Y - k.SonHedef.Konum.Y, 2));
                    if (mesafe <= k.Menzil)
                    {
                        using (Pen glow = new Pen(Color.FromArgb(150, Color.Blue), 5)) g.DrawLine(glow, k.Konum, k.SonHedef.Konum);
                        using (Pen core = new Pen(Color.White, 2)) g.DrawLine(core, k.Konum, k.SonHedef.Konum);
                    }
                }
            }

            foreach (var d in dusmanlar)
            {
                Brush dBrush = d.YavasladiMi ? Brushes.DeepSkyBlue : Brushes.WhiteSmoke;
                g.FillEllipse(dBrush, d.Konum.X - 12, d.Konum.Y - 12, 24, 24);

                float yuzde = d.Can / d.MaksCan;
                g.FillRectangle(Brushes.Red, d.Konum.X - 15, d.Konum.Y - 20, 30, 4);
                g.FillRectangle(Brushes.Lime, d.Konum.X - 15, d.Konum.Y - 20, 30 * yuzde, 4);
            }

            if (seciliKuleTipi != null)
            {
                Point imlec = this.PointToClient(Cursor.Position);
                int hayaletMenzil = 100;
                Color hayaletRenk = Color.White;

                if (seciliKuleTipi == typeof(OkKulesi)) { hayaletMenzil = 150; hayaletRenk = Color.SeaGreen; }
                else if (seciliKuleTipi == typeof(TopKulesi)) { hayaletMenzil = 120; hayaletRenk = Color.Firebrick; }
                else if (seciliKuleTipi == typeof(BuyuKulesi)) { hayaletMenzil = 130; hayaletRenk = Color.DarkViolet; }
                else if (seciliKuleTipi == typeof(BuzKulesi)) { hayaletMenzil = 140; hayaletRenk = Color.Cyan; }
                else if (seciliKuleTipi == typeof(IsinKulesi)) { hayaletMenzil = 220; hayaletRenk = Color.DodgerBlue; }

                if (seciliKuleTipi == typeof(BuzKulesi))
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(100, 0, 0, 139)))
                        g.FillEllipse(b, imlec.X - hayaletMenzil, imlec.Y - hayaletMenzil, hayaletMenzil * 2, hayaletMenzil * 2);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(50, hayaletRenk)))
                        g.FillEllipse(b, imlec.X - hayaletMenzil, imlec.Y - hayaletMenzil, hayaletMenzil * 2, hayaletMenzil * 2);
                }

                g.DrawEllipse(new Pen(hayaletRenk, 1) { DashStyle = DashStyle.Dash }, imlec.X - hayaletMenzil, imlec.Y - hayaletMenzil, hayaletMenzil * 2, hayaletMenzil * 2);
                g.FillRectangle(new SolidBrush(Color.FromArgb(150, hayaletRenk)), imlec.X - 15, imlec.Y - 15, 30, 30);
            }

            if (bildirimSayaci > 0)
            {
                string msg = bildirimMesaji;
                Font font = new Font("Arial", 16, FontStyle.Bold);
                SizeF size = g.MeasureString(msg, font);
                float x = (Width - size.Width) / 2;
                float y = 100;

                g.FillRectangle(new SolidBrush(Color.FromArgb(180, 0, 0, 0)), x - 10, y - 5, size.Width + 20, size.Height + 10);
                g.DrawString(msg, font, Brushes.Yellow, x, y);
            }
        }
    }
}