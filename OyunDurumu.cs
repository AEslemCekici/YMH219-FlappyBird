namespace YMH219_FlappyBird
{
    // Oyunun hangi aşamada olduğunu belirtir
    public enum OyunAsamasi
    {
        Hazir,      // Başlangıç ekranı
        Oynaniyor,  // Oyun devam ediyor
        Bitti       // Game Over
    }

    // Skor, hız, seviye ve oyun aşaması bilgilerini yönetir
    public class OyunDurumu
    {
        public const float BaslangicHizi = 3f;
        public const float MaksimumHiz = 7.5f;
        public const float HizArtisi = 0.5f;
        public const int SeviyeBasinaSkor = 5;

        public int Skor { get; private set; }
        public int EnYuksekSkor { get; private set; }
        public float Hiz { get; private set; }
        public OyunAsamasi Asama { get; private set; }
        public bool YeniRekor { get; private set; }

        // Her 5 skorda bir seviye atlanır
        public int Seviye => Skor / SeviyeBasinaSkor + 1;

        public OyunDurumu(int enYuksekSkor)
        {
            EnYuksekSkor = enYuksekSkor;
            Hazirla();
        }

        public void Hazirla()
        {
            Sifirla();
            Asama = OyunAsamasi.Hazir;
        }

        public void Baslat()
        {
            Sifirla();
            Asama = OyunAsamasi.Oynaniyor;
        }

        // Skoru 1 artırır; seviye atlandıysa hızı artırır ve true döndürür
        public bool SkorArttir()
        {
            Skor++;
            bool seviyeAtlandi = Skor % SeviyeBasinaSkor == 0;
            if (seviyeAtlandi)
            {
                Hiz = Math.Min(Hiz + HizArtisi, MaksimumHiz);
            }
            return seviyeAtlandi;
        }

        public void Bitir()
        {
            Asama = OyunAsamasi.Bitti;
            if (Skor > EnYuksekSkor)
            {
                EnYuksekSkor = Skor;
                YeniRekor = true;
            }
        }

        private void Sifirla()
        {
            Skor = 0;
            Hiz = BaslangicHizi;
            YeniRekor = false;
        }
    }
}