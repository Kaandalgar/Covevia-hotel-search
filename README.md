<div align="center">

<h1>Covevia</h1>
<p><strong>Dünya genelinde otel arama ve keşif uygulaması</strong></p>

<img alt=".NET 8" src="https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&amp;logo=dotnet&amp;logoColor=white">
<img alt="ASP.NET Core MVC" src="https://img.shields.io/badge/ASP.NET_Core-MVC-0D5962?style=flat-square">
<img alt="Razor Views" src="https://img.shields.io/badge/Razor-Views-6F42C1?style=flat-square">
<img alt="RapidAPI" src="https://img.shields.io/badge/RapidAPI-Booking_COM-0D8277?style=flat-square">

<p>
  <a href="#ekran-görüntüleri">Ekran görüntüleri</a> ·
  <a href="#özellikler">Özellikler</a> ·
  <a href="#kurulum">Kurulum</a> ·
  <a href="#demo-modu">Demo modu</a>
</p>

</div>

## 📌 Proje hakkında

**Covevia**, bir seyahatin konaklama seçeneklerini tek akışta incelemeyi sağlar. Gitmek istediğiniz şehri, tarihleri ve misafir bilgilerini girin. Sonuçlarda otel fotoğraflarını, puanları ve konaklama bedellerini inceleyin. Detay sayfasında konuma ve olanaklara göz atıp rezervasyon için sağlayıcının sitesine geçin.

Canlı aramalar RapidAPI üzerinden **DataCrawler Booking COM** servisine bağlanır. Kayıtlı Antalya örneğini API anahtarı olmadan denemek için demo modu kullanılabilir.

## 🖼️ Ekran görüntüleri

### 1. Ana sayfa

Antalya panoraması, otel arama formu, popüler şehirler ve Antalya rehberi.

![Covevia ana sayfası, otel arama formu ve popüler şehirler](docs/images/ana-sayfa.png)

### 2. Otel arama sonuçları

Arama kriterleri, otel kartları, misafir puanları, konaklama bedelleri ve ek ücretler.

![Covevia Antalya otel arama sonuçları ve fiyat kartları](docs/images/otel-listesi.png)

### 3. Otel detayı

Porto Bello’nun fotoğraf galerisi, konaklama özeti, misafir değerlendirme özeti ve haritası.

![Porto Bello otel detay ekranı, galeri, konaklama özeti ve harita](docs/images/otel-detayi.png)

> Liste ve detay ekranları kayıtlı demo verileriyle alınmıştır. Oda bilgileri örnektir. Güncel fiyat ve müsaitlik rezervasyon sayfasından kontrol edilir.

## ✨ Özellikler

| Alan | Kullanıcıya sunulanlar |
| --- | --- |
| **Şehir keşfi** | Dünya genelinde şehir araması, popüler şehir kısayolları ve aynı adlı yerler için şehir seçimi |
| **Konaklama araması** | Giriş ve çıkış tarihleri, yetişkin sayısı, çocuk yaşları ve para birimi |
| **Otel listesi** | Fotoğraf, misafir puanı, seçilen süreye ait konaklama bedeli ve sağlayıcının ilettiği ek ücretler |
| **Otel detayı** | Fotoğraf galerisi, yıldız sınıfı, değerlendirme özeti, oda bilgileri ve olanaklar |
| **Konum ve rezervasyon** | Google Haritalar bağlantısı, yapılandırılabilir harita ve rezervasyon ile yorumlar için dış bağlantılar |
| **Mobil kullanım** | Küçük ekranlara uyarlanan arama formu, otel kartları ve detay görünümü |

Sunucu, şehir adını sağlayıcıdaki varış noktası kimliğine dönüştürür. Otel detayını seçilen kartın otel kimliğiyle alır. Tarih ve çocuk yaşı doğrulaması, uygun olmayan istekleri API’ye ulaşmadan durdurur. Tekrarlanan aramaların bir kısmı bellek önbelleğinden karşılanır.

## 🛠️ Kullanılan teknolojiler

| Teknoloji | Kullanım |
| --- | --- |
| .NET 8 ve ASP.NET Core MVC | Yönlendirme, form doğrulama ve sunucu tarafı uygulama akışı |
| Razor, HTML, CSS ve JavaScript | Görünümler, mobil yerleşim ve sayfa etkileşimleri |
| HttpClient ve RapidAPI | Şehir, otel listesi ve otel detayı istekleri |
| IMemoryCache | Şehir, sonuç listesi ve detay yanıtlarının önbelleğe alınması |
| .NET User Secrets | Geliştirme ortamında API anahtarının yerel yapılandırması |

## 🚀 Kurulum

Bilgisayarınızda **.NET 8 SDK** bulunmalıdır. Depoyu klonlayıp proje klasörüne geçin:

```powershell
git clone https://github.com/Kaandalgar/Covevia-hotel-search.git
cd Covevia-hotel-search/RotaAtlasi
```

### Canlı mod

RapidAPI’de **DataCrawler Booking COM** servisine erişim sağlayın ve anahtarınızı yerel ayarlara ekleyin:

```powershell
dotnet user-secrets set "RapidApi:Key" "KENDI_RAPIDAPI_ANAHTARINIZ"
dotnet user-secrets set "Booking:ScreenshotMode" "false"
dotnet run --launch-profile Covevia
```

[http://localhost:5158](http://localhost:5158) adresini açın. Visual Studio kullanıyorsanız kökteki `RotaAtlasi.sln` dosyasını açarak **Covevia** profiliyle de çalıştırabilirsiniz. API anahtarınızı yerel User Secrets ayarında tutun.

### Demo modu

`RotaAtlasi.csproj` dosyasının bulunduğu klasörde çalıştırın:

```powershell
dotnet user-secrets set "Booking:ScreenshotMode" "true"
dotnet run --launch-profile Covevia
```

**Antalya**, **2 yetişkin**, **2 çocuk**, **TRY** ve iki gecelik ileri bir tarih aralığı seçin. Çocuk yaşları alanına `0,17` yazın. Kayıtlı liste açıldığında **Porto Bello Hotel Resort & Spa** kartından detay sayfasına geçin. Fotoğrafların yüklenmesi için internet bağlantısı gerekir. Canlı moda dönmek için `Booking:ScreenshotMode` değerini `false` yapıp uygulamayı yeniden başlatın.

<details>
<summary>İsteğe bağlı Google Haritalar yapılandırması</summary>

Porto Bello için Google Haritalar’dan aldığınız gömme adresini `GoogleMaps:Embed:13309` ayarına ekleyebilirsiniz. Dinamik harita için `GoogleMaps:EmbedKey` kullanılabilir. Koordinat bilgisi bulunan otellerde **Haritada aç** bağlantısı bu ayarlara gerek duymadan çalışır.

</details>

## 📂 Proje yapısı

```text
Covevia-hotel-search/
├── RotaAtlasi.sln
├── RotaAtlasi/
│   ├── Controllers/    # Arama, detay ve rehber sayfaları
│   ├── Models/         # Arama formu ve sağlayıcı yanıtları
│   ├── Services/       # Booking COM istemcisi, önbellek ve demo verisi
│   ├── Views/          # Razor görünümleri
│   ├── wwwroot/        # Stiller, betikler ve site görselleri
│   └── RotaAtlasi.csproj
├── docs/
│   └── images/         # README ekran görüntüleri
└── README.md
```

## 👤 Geliştirici

**Kaan Dalgar** · [GitHub](https://github.com/Kaandalgar)
