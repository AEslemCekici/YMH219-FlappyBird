using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird
{
    // Oyuncunun kontrol ettiği kuş: yer çekimi, zıplama ve kendi çizimi
    public class Kus
    {
        private const float YerCekimi = 0.45f;
        private const float ZiplamaGucu = -7.5f;
        private const float MaksimumDusmeHizi = 10f;
        private const int CarpismaPayiX = 10;
        private const int CarpismaPayiY = 13;

        private int kanatSayaci;

        public PictureBox Gorsel { get; }
        public float Y { get; private set; }
        public float DikeyHiz { get; private set; }

        public Kus(PictureBox gorsel)
        {
            Gorsel = gorsel;
            Gorsel.Size = new Size(46, 46);
            Gorsel.BackColor = Color.Transparent;
            Gorsel.Paint += Gorsel_Paint;
        }

        // Çarpışma kontrolünde kullanılan alan (kuşun gövdesi)
        public Rectangle Sinirlar => new Rectangle(
            Gorsel.Left + CarpismaPayiX,
            Gorsel.Top + CarpismaPayiY,
            Gorsel.Width - 2 * CarpismaPayiX,
            Gorsel.Height - 2 * CarpismaPayiY);

        public void Sifirla(float y)
        {
            Y = y;
            DikeyHiz = 0;
            kanatSayaci = 0;
            KonumuUygula();
        }

        public void Zipla()
        {
            DikeyHiz = ZiplamaGucu;
        }

        // Her zamanlayıcı adımında yer çekimini uygular
        public void Guncelle()
        {
            DikeyHiz = Math.Min(DikeyHiz + YerCekimi, MaksimumDusmeHizi);
            Y += DikeyHiz;

            // Ekranın üstünden dışarı çıkamaz
            if (Y < -CarpismaPayiY)
            {
                Y = -CarpismaPayiY;
                DikeyHiz = 0;
            }

            kanatSayaci++;
            KonumuUygula();
        }

        // Başlangıç ekranında kuşun havada süzülmesi
        public void Suzul(float merkezY, int sayac)
        {
            Y = merkezY + (float)Math.Sin(sayac * 0.12) * 6f;
            DikeyHiz = 0;
            kanatSayaci++;
            KonumuUygula();
        }

        private void KonumuUygula()
        {
            Gorsel.Top = (int)Y;
            Gorsel.Invalidate();
        }

        private void Gorsel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Yükselirken burun yukarı, düşerken aşağı döner
            float aci = Math.Clamp(DikeyHiz * 4f, -25f, 70f);
            g.TranslateTransform(Gorsel.Width / 2f, Gorsel.Height / 2f);
            g.RotateTransform(aci);

            using Pen kontur = new Pen(Color.FromArgb(70, 45, 20), 1.6f);

            // Kuyruk
            PointF[] kuyruk =
            {
                new PointF(-13, -3), new PointF(-20, -8), new PointF(-18, 1),
                new PointF(-20, 7), new PointF(-12, 4)
            };
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(235, 140, 30)))
            {
                g.FillPolygon(firca, kuyruk);
            }
            g.DrawPolygon(kontur, kuyruk);

            // Gövde
            RectangleF govde = new RectangleF(-15, -12, 30, 24);
            using (LinearGradientBrush firca = new LinearGradientBrush(
                govde, Color.FromArgb(255, 228, 80), Color.FromArgb(245, 165, 20), 90f))
            {
                g.FillEllipse(firca, govde);
            }
            g.DrawEllipse(kontur, govde);

            // Karın
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(255, 242, 190)))
            {
                g.FillEllipse(firca, -6, 2, 16, 9);
            }

            // Kanat (çırpma animasyonu)
            bool kanatYukari = (kanatSayaci / 5) % 2 == 0;
            RectangleF kanat = new RectangleF(-14, kanatYukari ? -5 : 1, 14, 8);
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(255, 250, 225)))
            {
                g.FillEllipse(firca, kanat);
            }
            g.DrawEllipse(kontur, kanat);

            // Göz
            g.FillEllipse(Brushes.White, 3, -11, 11, 11);
            g.DrawEllipse(kontur, 3, -11, 11, 11);
            g.FillEllipse(Brushes.Black, 8.5f, -8, 4, 5);
            g.FillEllipse(Brushes.White, 9.5f, -7.5f, 1.6f, 1.6f);

            // Gaga
            PointF[] ustGaga = { new PointF(9, 0), new PointF(22, 2), new PointF(9, 5) };
            PointF[] altGaga = { new PointF(9, 5), new PointF(19, 5), new PointF(9, 9) };
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(250, 110, 40)))
            {
                g.FillPolygon(firca, ustGaga);
            }
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(225, 80, 30)))
            {
                g.FillPolygon(firca, altGaga);
            }
            g.DrawPolygon(kontur, ustGaga);
            g.DrawPolygon(kontur, altGaga);
        }
    }
}