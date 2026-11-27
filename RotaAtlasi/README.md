# Covevia

Covevia, ASP.NET Core MVC ile geliştirilmiş Antalya temalı bir otel arama uygulamasıdır. Ana sayfadaki arama formu Booking COM sağlayıcısına RapidAPI üzerinden bağlanır. Şehir adı, tarihler, yetişkin ve çocuk sayıları, çocuk yaşları ve para birimi sunucuda işlenir.

## Çalıştırma

.NET 8 SDK ve DataCrawler / Booking COM erişimi olan bir RapidAPI hesabı gerekir. Bu klasörde terminal açın ve anahtarınızı kendi bilgisayarınızda kaydedin.

```powershell
dotnet user-secrets set "RapidApi:Key" "KENDI_ANAHTARINIZ"
dotnet build
dotnet run --launch-profile Covevia
```

Tarayıcıda http://localhost:5158 adresini açın. Visual Studio 2022 kullanıyorsanız RotaAtlasi.csproj dosyasını açıp Covevia profili ile Ctrl + F5 tuşlarına basabilirsiniz. Projeyi yeni klasörden çalıştırıyorsanız anahtarı bu proje için yeniden kaydedin. Anahtarı kaynak koda veya Git deposuna yazmayın.

## Canlı arama akışı

1. Ana sayfada bir şehir ve gelecek tarihler seçin. Çocuk varsa yaşlarını virgülle ayırarak girin.
2. Sunucu, şehir arama sonucundan şehir türündeki eşleşmenin kimliğini alır. Bu kimliği tarih, misafir ve para birimiyle otel arama isteğine ekler.
3. Liste seçilen süre için konaklama bedelini ve sağlayıcının bildirdiği ek ücretleri ayrı gösterir. Her tutarın yanında yanıttaki para birimi kullanılır.
4. **Oteli incele** seçili otelin kimliğiyle detay isteği gönderir. Fotoğraflar, oda açıklamaları, olanaklar ve konum, sağlayıcı bunları ilettiğinde gösterilir. Detayda misafir sayısı doğrulanamazsa fiyat için açıklama gösterilir.
5. **Otel sonuçlarına dön** arama kriterlerini korur.

Şehir eşleşmeleri 12 saat, aynı arama ve detay sonuçları 10 dakika uygulama belleğinde tutulur. Uygulama yeniden başlatıldığında önbellek sıfırlanır. Demo bölge bağlantıları ve ana sayfadaki üç örnek konaklama yerel katalogdan beslenir. Filtreleme, sıralama ve yan yana karşılaştırma bu örnek katalogda kullanılabilir. Canlı otel listesi için ana arama formunu kullanın.

## Kodun yerleşimi

| Dosya veya klasör | Görev |
|---|---|
| Services/BookingApiService.cs | RapidAPI istekleri, şehir eşleştirmesi ve önbellek |
| Controllers/LiveHotelsController.cs | Canlı arama, detay ve kullanıcıya gösterilen hata mesajları |
| Models/ | Form doğrulama, sağlayıcı yanıt modelleri ve örnek otel kataloğu |
| Views/LiveHotels/ | Canlı liste ve detay ekranları |
| Views/Home/ ve Views/Atlas/ | Ana sayfa ve örnek katalog |
| wwwroot/ | Görseller, stiller ve tarayıcı etkileşimleri |

## Çalıştırdıktan sonra kontrol

- Antalya için gelecek iki gecelik, iki yetişkinli arama yapın. Bir karttan detaya gidip geri dönün. Tarihlerin ve kişi sayılarının korunduğunu kontrol edin.
- Çıkış tarihini girişle aynı güne ayarlayın. Doğrulama mesajı görünmelidir. İki çocuk seçip tek yaş girildiğinde de istek gönderilmeden açıklama görünmelidir.
- Şehir eşleşmesi bulunamazsa şehir uyarısı, geçerli arama boş liste döndürürse tarihlere uygun otel bulunamadığı mesajı gösterilir. Sağlayıcının yanıtına bağlı bu durumlar ayrı ele alınır.
- Mobil görünümü 390 px genişlikte kontrol edin. Arama alanlarının, otel kartlarının ve detay özetinin kullanılabildiğini doğrulayın.

API erişim hatasında RapidAPI aboneliğini ve yerel anahtarı kontrol edin. HTTP 429 sağlayıcının kullanım sınırını bildirir.
