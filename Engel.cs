using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird
{
    // Üst ve alt borudan oluşan engel çifti
    public class Engel
    {
        public const int Genislik = 64;
        private const int BaslikYuksekligi = 26;
        private const int BaslikTasmasi = 4;
        private const int KenarPayi = 60;

        private static readonly Random rastgele = new Random();
        private readonly int oyunAlaniYuksekligi;

        public float X { get; private set; }
        public int BoslukY { get; private set; }
        public int BoslukYuksekligi { get; }
        public bool Gecildi { get; set; }

        public Engel(float x, int boslukYuksekligi, int oyunAlaniYuksekligi)
        {
            BoslukYuksekligi = boslukYuksekligi;
            this.oyunAlaniYuksekligi = oyunAlaniYuksekligi;
            YenidenKonumlandir(x);
        }

        // Engel tamamen ekranın solundan çıktı mı?
        public bool EkranDisinda => X + Genislik + BaslikTasmasi < 0;

        public void HareketEt(float hiz)
        {
            X -= hiz;
        }

        // Engeli yeni konuma taşır ve boşluğun yüksekliğini rastgele seçer
        public void YenidenKonumlandir(float yeniX)
        {
            X = yeniX;
            int enAz = KenarPayi;
            int enCok = Math.Max(enAz, oyunAlaniYuksekligi - BoslukYuksekligi - KenarPayi);
            BoslukY = rastgele.Next(enAz, enCok + 1);
            Gecildi = false;
        }

        private Rectangle UstGovde => new Rectangle(
            (int)X, 0, Genislik, BoslukY);

        private Rectangle UstBaslik => new Rectangle(
            (int)X - BaslikTasmasi, BoslukY - BaslikYuksekligi,
            Genislik + 2 * BaslikTasmasi, BaslikYuksekligi);

        private Rectangle AltGovde => new Rectangle(
            (int)X, BoslukY + BoslukYuksekligi,
            Genislik, oyunAlaniYuksekligi - BoslukY - BoslukYuksekligi);

        private Rectangle AltBaslik => new Rectangle(
            (int)X - BaslikTasmasi, BoslukY + BoslukYuksekligi,
            Genislik + 2 * BaslikTasmasi, BaslikYuksekligi);

        public bool CarptiMi(Rectangle alan)
        {
            return alan.IntersectsWith(UstGovde) || alan.IntersectsWith(UstBaslik)
                || alan.IntersectsWith(AltGovde) || alan.IntersectsWith(AltBaslik);
        }

        public void Ciz(Graphics g)
        {
            BoruParcasiCiz(g, UstGovde);
            BoruParcasiCiz(g, AltGovde);
            BoruParcasiCiz(g, UstBaslik);
            BoruParcasiCiz(g, AltBaslik);
        }

        // Işık yansımalı yeşil boru parçası çizer
        private static void BoruParcasiCiz(Graphics g, Rectangle alan)
        {
            if (alan.Width <= 0 || alan.Height <= 0)
            {
                return;
            }

            using LinearGradientBrush firca = new LinearGradientBrush(
                alan, Color.Black, Color.Black, LinearGradientMode.Horizontal);
            firca.InterpolationColors = new ColorBlend
            {
                Colors = new[]
                {
                    Color.FromArgb(70, 150, 45), Color.FromArgb(165, 232, 115),
                    Color.FromArgb(95, 180, 60), Color.FromArgb(45, 115, 30)
                },
                Positions = new[] { 0f, 0.3f, 0.7f, 1f }
            };
            g.FillRectangle(firca, alan);

            using Pen kontur = new Pen(Color.FromArgb(35, 80, 25), 2f);
            g.DrawRectangle(kontur, alan);
        }
    }
}