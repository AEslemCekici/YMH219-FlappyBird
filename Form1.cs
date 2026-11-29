using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        private const int EngelSayisi = 3;
        private const int EngelAraligi = 220;
        private const int BoslukYuksekligi = 150;
        private const int SeritGenisligi = 24;

        private readonly OyunDurumu oyun;
        private readonly Kus kus;
        private readonly List<Engel> engeller = new List<Engel>();

        private float kusBaslangicY;
        private float zeminKaymasi;
        private float arkaPlanKaymasi;
        private int sayac;
        private int seviyeVurgusu;
        private bool ziplamaTusuBasili;
        private DateTime bitisZamani;

        private static readonly PointF[] bulutKonumlari =
        {
            new PointF(30, 90), new PointF(200, 170),
            new PointF(340, 70), new PointF(110, 280)
        };

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.DoubleBuffered = true;

            oyun = new OyunDurumu(SkorDeposu.Yukle());
            kus = new Kus(picKus);

            // Olay bağlantıları
            this.Load += Form1_Load;
            this.Paint += Form1_Paint;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            this.PreviewKeyDown += Tus_PreviewKeyDown;
            this.MouseDown += Oyun_MouseDown;
            this.Deactivate += Form1_Deactivate;
            picKus.MouseDown += Oyun_MouseDown;
            btnYeniOyun.PreviewKeyDown += Tus_PreviewKeyDown;
            btnYeniOyun.Click += BtnYeniOyun_Click;
            picZemin.Paint += PicZemin_Paint;
            tmrOyun.Tick += TmrOyun_Tick;
        }

        // Zeminin üst kenarına kadar olan alan oyun alanıdır
        private int OyunAlaniYuksekligi => picZemin.Top;

        private void Form1_Load(object? sender, EventArgs e)
        {
            pnlMesaj.Left = (ClientSize.Width - pnlMesaj.Width) / 2;
            pnlMesaj.Top = OyunAlaniYuksekligi - pnlMesaj.Height - 40;
            kusBaslangicY = pnlMesaj.Top / 2f - picKus.Height / 2f;
            OyunuHazirla();
        }

        // ---------------- Oyun akışı ----------------

        private void OyunuHazirla()
        {
            oyun.Hazirla();
            EngelleriYerlestir();
            kus.Sifirla(kusBaslangicY);
            SkorlariGuncelle();
            MesajGoster("FLAPPY BIRD",
                "Zıplamak için Boşluk, Yukarı Ok\nveya fare tıklaması",
                "Başla", Color.OrangeRed);
            tmrOyun.Start();
        }

        private void OyunuBaslat()
        {
            oyun.Baslat();
            EngelleriYerlestir();
            kus.Sifirla(kusBaslangicY);
            kus.Zipla();

            seviyeVurgusu = 0;
            lblSkor.BackColor = Color.DarkSlateGray;
            pnlMesaj.Visible = false;
            this.ActiveControl = null;

            SkorlariGuncelle();
            tmrOyun.Start();
        }

        private void OyunuBitir()
        {
            tmrOyun.Stop();
            oyun.Bitir();
            bitisZamani = DateTime.Now;

            seviyeVurgusu = 0;
            lblSkor.BackColor = Color.DarkSlateGray;

            string detay = $"Skor: {oyun.Skor}     En Yüksek: {oyun.EnYuksekSkor}";
            if (oyun.YeniRekor)
            {
                detay += "\nYeni rekor!";
                if (!SkorDeposu.Kaydet(oyun.EnYuksekSkor))
                {
                    detay += " (Dosyaya kaydedilemedi)";
                }
            }

            SkorlariGuncelle();
            MesajGoster("GAME OVER", detay, "Yeniden Başlat", Color.Firebrick);
        }

        private void MesajGoster(string baslik, string detay, string butonMetni, Color baslikRengi)
        {
            lblBaslik.Text = baslik;
            lblBaslik.ForeColor = baslikRengi;
            lblDetay.Text = detay;
            btnYeniOyun.Text = butonMetni;
            pnlMesaj.Visible = true;
            pnlMesaj.BringToFront();
            this.ActiveControl = null;
        }

        private void SkorlariGuncelle()
        {
            lblSkor.Text = $"Skor: {oyun.Skor}   Seviye: {oyun.Seviye}";
            lblEnYuksek.Text = $"En Yüksek: {oyun.EnYuksekSkor}";
            lblEnYuksek.Left = ClientSize.Width - lblEnYuksek.Width - 12;
        }

        // ---------------- Oyun döngüsü ----------------

        private void TmrOyun_Tick(object? sender, EventArgs e)
        {
            sayac++;
            float hiz = oyun.Asama == OyunAsamasi.Oynaniyor ? oyun.Hiz : 2f;
            zeminKaymasi = (zeminKaymasi + hiz) % SeritGenisligi;
            arkaPlanKaymasi += hiz * 0.25f;

            if (oyun.Asama == OyunAsamasi.Hazir)
            {
                kus.Suzul(kusBaslangicY, sayac);
            }
            else if (oyun.Asama == OyunAsamasi.Oynaniyor)
            {
                kus.Guncelle();
                EngelleriGuncelle();
                CarpismaKontrolEt();
            }

            // Seviye atlayınca skor etiketi kısa süre turuncu yanar
            if (seviyeVurgusu > 0)
            {
                seviyeVurgusu--;
                if (seviyeVurgusu == 0)
                {
                    lblSkor.BackColor = Color.DarkSlateGray;
                }
            }

            this.Invalidate();
            picZemin.Invalidate();
        }

        private void EngelleriYerlestir()
        {
            engeller.Clear();
            for (int i = 0; i < EngelSayisi; i++)
            {
                float x = ClientSize.Width + 60 + i * EngelAraligi;
                engeller.Add(new Engel(x, BoslukYuksekligi, OyunAlaniYuksekligi));
            }
        }

        private void EngelleriGuncelle()
        {
            int kusSol = kus.Sinirlar.Left;

            foreach (Engel engel in engeller)
            {
                engel.HareketEt(oyun.Hiz);

                // Engel kuşun arkasında kaldıysa skor artar
                if (!engel.Gecildi && engel.X + Engel.Genislik < kusSol)
                {
                    engel.Gecildi = true;
                    if (oyun.SkorArttir())
                    {
                        seviyeVurgusu = 50;
                        lblSkor.BackColor = Color.DarkOrange;
                    }
                    SkorlariGuncelle();
                }
            }

            // Ekrandan çıkan engel en sağdaki engelin arkasına taşınır
            foreach (Engel engel in engeller)
            {
                if (engel.EkranDisinda)
                {
                    float enSagX = engeller.Max(en => en.X);
                    engel.YenidenKonumlandir(enSagX + EngelAraligi);
                }
            }
        }

        private void CarpismaKontrolEt()
        {
            Rectangle kusAlani = kus.Sinirlar;
            bool engeleCarpti = engeller.Any(engel => engel.CarptiMi(kusAlani));
            bool zemineCarpti = kusAlani.Bottom >= OyunAlaniYuksekligi;

            if (engeleCarpti || zemineCarpti)
            {
                OyunuBitir();
            }
        }

        // ---------------- Klavye ve fare ----------------

        // Boşluk ve Yukarı Ok tuşlarının düğmeye gitmeden forma ulaşmasını sağlar
        private void Tus_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                e.IsInputKey = true;
            }
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space && e.KeyCode != Keys.Up)
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;

            // Tuş basılı tutulursa tekrar tekrar zıplamaz
            if (ziplamaTusuBasili)
            {
                return;
            }
            ziplamaTusuBasili = true;
            ZiplaVeyaBaslat();
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                ziplamaTusuBasili = false;
                e.Handled = true;
            }
        }

        private void Form1_Deactivate(object? sender, EventArgs e)
        {
            ziplamaTusuBasili = false;
        }

        private void Oyun_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ZiplaVeyaBaslat();
            }
        }

        private void BtnYeniOyun_Click(object? sender, EventArgs e)
        {
            OyunuBaslat();
        }

        private void ZiplaVeyaBaslat()
        {
            switch (oyun.Asama)
            {
                case OyunAsamasi.Hazir:
                    OyunuBaslat();
                    break;
                case OyunAsamasi.Oynaniyor:
                    kus.Zipla();
                    break;
                case OyunAsamasi.Bitti:
                    // Çarpar çarpmaz yanlışlıkla yeniden başlamasın
                    if ((DateTime.Now - bitisZamani).TotalMilliseconds > 600)
                    {
                        OyunuBaslat();
                    }
                    break;
            }
        }

        // ---------------- Çizim ----------------

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle gokyuzu = new Rectangle(0, 0, ClientSize.Width, OyunAlaniYuksekligi);
            if (gokyuzu.Width <= 0 || gokyuzu.Height <= 0)
            {
                return;
            }

            using (LinearGradientBrush firca = new LinearGradientBrush(
                gokyuzu, Color.FromArgb(100, 185, 240), Color.FromArgb(205, 238, 252), 90f))
            {
                g.FillRectangle(firca, gokyuzu);
            }

            BulutlariCiz(g);
            CalilariCiz(g);

            foreach (Engel engel in engeller)
            {
                engel.Ciz(g);
            }
        }

        private void BulutlariCiz(Graphics g)
        {
            using SolidBrush firca = new SolidBrush(Color.FromArgb(230, 255, 255, 255));
            float dongu = ClientSize.Width + 120;

            foreach (PointF konum in bulutKonumlari)
            {
                float x = konum.X - arkaPlanKaymasi * 0.5f;
                x = ((x % dongu) + dongu) % dongu - 100;

                g.FillEllipse(firca, x, konum.Y + 10, 46, 26);
                g.FillEllipse(firca, x + 20, konum.Y, 44, 36);
                g.FillEllipse(firca, x + 46, konum.Y + 8, 40, 28);
            }
        }

        private void CalilariCiz(Graphics g)
        {
            using SolidBrush firca = new SolidBrush(Color.FromArgb(120, 200, 105));
            int taban = OyunAlaniYuksekligi;
            float kayma = (arkaPlanKaymasi * 2f) % 60;

            for (float x = -kayma - 60; x < ClientSize.Width + 60; x += 60)
            {
                g.FillEllipse(firca, x, taban - 34, 70, 60);
            }
        }

        private void PicZemin_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int genislik = picZemin.Width;
            int yukseklik = picZemin.Height;
            const int cimYuksekligi = 14;

            // Toprak
            using (SolidBrush toprak = new SolidBrush(Color.FromArgb(222, 205, 145)))
            {
                g.FillRectangle(toprak, 0, 0, genislik, yukseklik);
            }

            // Çim şeridi
            using (SolidBrush acikCim = new SolidBrush(Color.FromArgb(125, 205, 70)))
            {
                g.FillRectangle(acikCim, 0, 0, genislik, cimYuksekligi);
            }

            // Kayan çapraz çizgiler (hareket hissi)
            using (SolidBrush koyuCim = new SolidBrush(Color.FromArgb(90, 170, 45)))
            {
                for (float x = -zeminKaymasi - SeritGenisligi; x < genislik + SeritGenisligi; x += SeritGenisligi)
                {
                    PointF[] serit =
                    {
                        new PointF(x, 0), new PointF(x + 12, 0),
                        new PointF(x + 4, cimYuksekligi), new PointF(x - 8, cimYuksekligi)
                    };
                    g.FillPolygon(koyuCim, serit);
                }
            }

            using (Pen cizgi = new Pen(Color.FromArgb(80, 120, 40), 2f))
            {
                g.DrawLine(cizgi, 0, 1, genislik, 1);
                g.DrawLine(cizgi, 0, cimYuksekligi, genislik, cimYuksekligi);
            }

            // Çimin altındaki gölge
            using (SolidBrush golge = new SolidBrush(Color.FromArgb(200, 180, 120)))
            {
                g.FillRectangle(golge, 0, cimYuksekligi + 1, genislik, 6);
            }
        }
    }
}