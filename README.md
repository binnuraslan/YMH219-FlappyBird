# YMH219 – Gece Uçuşu (Flappy Bird benzeri oyun)

Zamanlayıcı ve klavye olaylarıyla çalışan bir masaüstü oyunu. Oyuncu, gece ormanında bir ateş böceğini ağaç gövdelerinin arasındaki boşluklardan geçirir. Mekanik Flappy Bird türündedir; karakter, görseller ve tema bu proje için özgün olarak hazırlanmıştır.

**Öğrenci:** Binnur Aslan – 250541084

## Kullanılan teknolojiler

- C# / .NET 8, Avalonia UI 12.2.0
- JetBrains Rider
- NuGet: `Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`

## Kurulum ve çalıştırma

.NET 8 (veya daha yeni) SDK gerekir. Yalnızca daha yeni bir sürüm kuruluysa uygulama onunla çalışır. macOS üzerinde geliştirilmiştir; Avalonia sayesinde Windows'ta da çalışacak şekilde tasarlanmıştır.

1. Depoyu klonlayın.
2. `YMH219-FlappyBird.sln` dosyasını Rider veya Visual Studio ile açın.
3. `GeceUcusu` projesini çalıştırın.

Komut satırından:

```
dotnet run --project GeceUcusu
```

## Kontroller

| Tuş | İşlev |
|---|---|
| Boşluk / Yukarı Ok / W / fare tıklaması | Kanat çırp (ilk basışta oyun başlar) |
| P / Esc | Duraklat / devam et |
| Enter / R | Yeni oyun |

## Temel özellikler

- Yer çekimi ve tuşla yukarı hareket
- Sağdan sola kayan 3 engel; ekrandan çıkan engel yeni bir boşlukla tekrar kullanılır
- Engele veya zemine çarpınca oyun durur ve "Oyun Bitti" mesajı görünür
- Her geçilen engel 1 puan
- Yeni Oyun ve Duraklat butonları
- Her 5 puanda seviye atlanır ve hız artar
- Kolay / Normal / Zor zorluk seviyeleri
- Her zorluğun en yüksek skoru dosyada saklanır
- Pencere odağı kaybedince oyun kendiliğinden duraklar

## Sınıf yapısı

| Sınıf | Görevi |
|---|---|
| `GameObject` | Oyun nesnelerinin soyut temel sınıfı; konum, boyut ve çarpışma kontrolü |
| `Player` | Ateş böceği: hız, yer çekimi ve kanat çırpma |
| `ObstaclePair` | Arasında boşluk olan üst ve alt ağaç gövdesi |
| `Hitbox` | Çarpışma için dikdörtgen alan |
| `Difficulty` | Zorluk seviyesine göre yer çekimi, hız ve boşluk ayarları |
| `GameState` | Hazır, Oynanıyor, Duraklatıldı, Oyun Bitti |
| `GameEngine` | Oyun kuralları: hareket, skor, seviye, çarpışma ve durum |
| `HighScoreStore` | En yüksek skorları metin dosyasına yazar ve okur |
| `PlayerView`, `ObstacleView`, `SceneBuilder` | Nesnelerin ekrandaki görselleri |
| `MainWindow` | Zamanlayıcı döngüsü, klavye olayları ve arayüz güncellemesi |

`GameEngine` arayüzden bağımsızdır. Pencere her zamanlayıcı adımında `Update` metodunu çağırır, ardından görselleri yeni konumlara taşır.

En yüksek skor dosyası:

- Windows: `%APPDATA%\YMH219-GeceUcusu\en-yuksek-skor.txt`
- macOS: `~/Library/Application Support/YMH219-GeceUcusu/en-yuksek-skor.txt`

## Ekran görüntüleri

Oyun sırasında:

![Oynanış](docs/oynanis.png)

Engele çarpınca "Oyun Bitti" ekranı:

![Oyun Bitti ekranı](docs/oyun-bitti.png)

## Bilinen sınırlamalar

- Ses efekti yoktur.
- Skor dosyası okunamaz veya yazılamazsa oyun devam eder, hata mesajı oyun ekranında gösterilir.
- Zorluk seviyesi yalnızca oyun oynanmıyorken değiştirilebilir.
