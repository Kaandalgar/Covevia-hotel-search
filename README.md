# Covevia

Covevia, farklı şehirlerdeki konaklama seçeneklerini keşfetmek için geliştirilmiş bir otel arama uygulamasıdır. Şehir, seyahat tarihleri ve misafir bilgileriyle arama yapabilir, seçenekleri fiyat ve puanlarına göre inceleyebilir ve seçtiğiniz otelin detaylarına geçebilirsiniz.

**ASP.NET Core MVC · .NET 8 · C# · Razor · HTML/CSS · JavaScript · RapidAPI**

## Özellikler

- Dünya genelinde şehir arama ve birden fazla eşleşme olduğunda şehir seçimi.
- Giriş ve çıkış tarihi, yetişkin sayısı, çocuk yaşı ve para birimiyle canlı otel arama.
- Otel kartlarında fotoğraf, misafir puanı, konaklama bedeli ve sağlayıcının bildirdiği ek ücretler.
- Detay sayfasında fotoğraf galerisi, olanaklar, oda bilgileri, yıldız sınıfı, misafir puanı ve konum.
- Otelin rezervasyon ve yorum sayfasına dış bağlantılar.
- Mobil uyumlu form, sonuç listesi ve detay görünümü.
- Tarih ve çocuk yaşı doğrulaması, API hata mesajları ve tekrarlanan istekler için önbellek.

## Ekran görüntüleri

### Ana sayfa

![Covevia ana sayfası ve otel arama formu](docs/images/ana-sayfa.png)

### Otel arama sonuçları

![Covevia Antalya otel arama sonuçları](docs/images/otel-listesi.png)

### Otel detayı

![Porto Bello otel detayı, fotoğraf galerisi ve konaklama özeti](docs/images/otel-detayi.png)

> Liste ve detay ekranları kaydedilmiş demo verileriyle alınmıştır. Görsellerdeki fiyat ve oda bilgileri güncel müsaitlik veya rezervasyon teklifi olarak kullanılmamalıdır.

## Kurulum

.NET 8 SDK gerekir. Canlı arama için RapidAPI’de **DataCrawler tarafından sunulan Booking COM** servisine erişiminiz ve bir API anahtarınız olmalıdır.

1. Depoyu klonlayın ve `RotaAtlasi.csproj` dosyasının bulunduğu klasörde terminal açın.
2. Anahtarı yerel User Secrets ayarına ekleyin.

   ```powershell
   dotnet user-secrets set "RapidApi:Key" "KENDI_RAPIDAPI_ANAHTARINIZ"
   ```

3. Projeyi çalıştırın.

   ```powershell
   dotnet run --launch-profile Covevia
   ```

4. Tarayıcıda [http://localhost:5158](http://localhost:5158) adresini açın. Visual Studio 2022’de projeyi `Covevia` profiliyle **F5** kullanarak da başlatabilirsiniz.

API anahtarını kaynak koda, `appsettings.json` dosyasına veya depoya eklemeyin.

### Demo modu

RapidAPI kotası kullanmadan kayıtlı arama ve detay örneğini görmek için:

```powershell
dotnet user-secrets set "Booking:ScreenshotMode" "true"
```

Uygulamayı yeniden başlatıp **Antalya**, **2 yetişkin**, **2 çocuk** (yaş alanına `0,17`), **TRY** ve **iki gecelik ileri tarih aralığı** seçin. Demo, seçilen tarihler için yeni sonuç hesaplamak yerine kayıtlı listeyi gösterir. Detay örneği için **Porto Bello Hotel Resort & Spa** kartını açın. Görseller uzaktaki görsel sunucusundan yüklendiği için internet bağlantısı gerekir.

Canlı aramaya dönmek için:

```powershell
dotnet user-secrets set "Booking:ScreenshotMode" "false"
```

### Harita

Porto Bello için Google Haritalar’dan kopyalanan `iframe` adresini `GoogleMaps:Embed:13309` ayarıyla tanımlayabilirsiniz. Birden fazla otel için dinamik gömme kullanılacaksa `GoogleMaps:EmbedKey` ayarı eklenebilir. Koordinat bilgisi bulunan otellerde **Haritada aç** bağlantısı bu ayarlar olmadan da kullanılabilir.

## Proje yapısı

| Klasör | İçerik |
|---|---|
| `Controllers/` | Arama, şehir seçimi, otel detayları ve rehber sayfaları |
| `Services/` | Booking COM istekleri, önbellek ve demo yanıtları |
| `Models/` | Arama kriterleri ve otel verileri |
| `Views/` | Razor sayfaları ve ortak yerleşim |
| `wwwroot/` | CSS, JavaScript ve site görselleri |
| `docs/images/` | README ekran görüntüleri |

## Geliştirici

Kaan Dalgar  
[GitHub](https://github.com/Kaandalgar)
