# YMH219-FlappyBird

Windows Forms ile geliştirilmiş, Flappy Bird benzeri bir masaüstü oyunudur. Oyuncu, klavye veya fare ile kuşu zıplatarak sağdan sola hareket eden boruların arasındaki boşluklardan geçirmeye çalışır. Her geçilen boru skoru artırır; skor yükseldikçe oyun hızlanır. Oyundaki tüm görseller (kuş, borular, zemin, bulutlar) harici resim dosyası kullanılmadan kodla çizilmiştir.

Bu proje, Nesne Tabanlı Programlama (YMH 219) dersi Ek Uygulama Ödevleri kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler

- C#
- .NET (LTS) — Windows Forms
- System.Drawing (GDI+) ile kodla çizim
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza indirin: **Code → Download ZIP** veya `git clone https://github.com/aeslemcekici/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.sln` dosyasını Visual Studio ile açın.
3. Gerekirse Visual Studio Installer üzerinden **.NET masaüstü geliştirme** iş yükünü yükleyin.
4. **F5** tuşuna basarak projeyi derleyip çalıştırın.

## Nasıl Oynanır

| Tuş / İşlem | Görev |
|---|---|
| Boşluk | Zıpla / Oyunu başlat |
| Yukarı Ok | Zıpla / Oyunu başlat |
| Farenin sol tuşu | Zıpla / Oyunu başlat |
| Yeni Oyun / Yeniden Başlat düğmesi | Oyunu baştan başlatır |

## Özellikler

- Kuş tuşa basınca yukarı zıplar, yer çekimi etkisiyle aşağı düşer; yükselirken burnu yukarı, düşerken aşağı döner ve kanat çırpar.
- Aynı anda 3 boru çifti sağdan sola hareket eder; ekrandan çıkan boru en sağdaki borunun arkasına taşınır ve boşluğun yüksekliği rastgele belirlenir.
- Kuş boruya veya zemine çarptığında oyun durur ve **GAME OVER** paneli skor bilgisiyle gösterilir.
- Geçilen her boru skoru 1 artırır.
- **Seviye sistemi:** Her 5 skorda bir seviye atlanır, oyunun hızı artar ve skor göstergesi kısa süreliğine turuncu yanar.
- **En yüksek skor dosyada saklanır** (`enyuksekskor.txt`); uygulama kapatılıp açılsa da korunur. Rekor kırıldığında "Yeni rekor!" mesajı gösterilir.
- Başlangıç ekranında kuş havada süzülür; bulutlar, çalılar ve zemin kayarak hareket hissi verir.
- Tuş basılı tutulduğunda kuş art arda zıplamaz; çarpışmanın hemen ardından yanlışlıkla yeniden başlamayı önleyen kısa bir bekleme vardır.
- Skor dosyası okunamaz veya yazılamazsa uygulama kapanmaz; hata yönetimi yapılır ve kullanıcı bilgilendirilir.

## Proje Yapısı

- **Form1.cs** — Oyun döngüsü (Timer), klavye ve fare olayları, çarpışma kontrolü, arka plan ve zemin çizimi, ekran mesajları
- **Kus.cs** — Kuşun yer çekimi, zıplama ve süzülme hareketi, çarpışma alanı ve kodla çizimi
- **Engel.cs** — Üst ve alt borudan oluşan engel çifti: hareket, yeniden konumlandırma, çarpışma kontrolü ve çizim
- **OyunDurumu.cs** — Skor, en yüksek skor, hız, seviye ve oyun aşaması (Hazır / Oynanıyor / Bitti) bilgileri
- **SkorDeposu.cs** — En yüksek skoru metin dosyasına kaydetme ve dosyadan okuma
- **Form1.Designer.cs** — Arayüz bileşenleri (skor etiketleri, mesaj paneli, Yeni Oyun düğmesi, zamanlayıcı)

## Ekran Görüntüleri

### Başlangıç Ekranı
Kuş havada süzülürken oyunun başlığı ve kontroller gösterilir.

![Başlangıç ekranı](screenshots/baslangic-ekrani.png)

### Oyun Sırası
Borular sağdan sola hareket eder; skor ve seviye sol üstte, en yüksek skor sağ üstte görünür.

![Oyun ekranı](screenshots/oyun-ekrani.png)

### Game Over
Çarpışma sonrası oyun durur; skor, en yüksek skor ve varsa yeni rekor bilgisi gösterilir.

![Game Over ekranı](screenshots/game-over.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Çarpışma kontrolü dikdörtgen alanlarla yapılır; kuşun yuvarlak şeklinin kenarlarında birkaç piksellik fark olabilir.
- Ses efekti ve oyun başında zorluk seviyesi seçimi (Kolay / Orta / Zor) henüz yoktur.
- Oyunu duraklatma özelliği yoktur.
- En yüksek skor, uygulamanın çalıştığı klasörde saklanır; farklı bir bilgisayarda skor sıfırdan başlar.
- Pencere boyutu sabittir, yalnızca Windows üzerinde çalışır.

## Geliştirici

- **Ad Soyad:** Ayşe Eslem Çekici
- **Öğrenci No:** 250541026