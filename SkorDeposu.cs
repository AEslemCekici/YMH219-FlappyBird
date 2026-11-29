namespace YMH219_FlappyBird
{
    // En yüksek skoru metin dosyasında saklar ve okur
    public static class SkorDeposu
    {
        private static readonly string dosyaYolu =
            Path.Combine(Application.StartupPath, "enyuksekskor.txt");

        public static int Yukle()
        {
            try
            {
                if (!File.Exists(dosyaYolu))
                {
                    return 0;
                }

                string metin = File.ReadAllText(dosyaYolu).Trim();

                // Dosya bozuksa veya sayı değilse 0 kabul edilir
                if (int.TryParse(metin, out int skor) && skor >= 0)
                {
                    return skor;
                }
                return 0;
            }
            catch (IOException)
            {
                return 0;
            }
            catch (UnauthorizedAccessException)
            {
                return 0;
            }
        }

        // Kaydetme başarılıysa true, hata olursa false döndürür
        public static bool Kaydet(int skor)
        {
            try
            {
                File.WriteAllText(dosyaYolu, skor.ToString());
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}