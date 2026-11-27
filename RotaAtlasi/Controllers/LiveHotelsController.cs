using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RotaAtlasi.Atlas;
using RotaAtlasi.Services;

namespace RotaAtlasi.Controllers;

public class LiveHotelsController : Controller
{
    public async Task<IActionResult> Results([FromQuery] AtlasSearch search, string? childAges, string? destinationId,
        [FromServices] BookingApiService booking, CancellationToken cancellationToken)
    {
        IActionResult Empty(string message) => View(new LiveResults(search, Array.Empty<BookingOffer>(), message));
        if (!ModelState.IsValid) return Empty("Arama alanlarını kontrol et.");
        var ages = new List<int>();
        if (search.Children > 0)
        {
            foreach (var item in (childAges ?? "").Split(','))
            {
                if (!int.TryParse(item.Trim(), out var age) || age < 0 || age > 17)
                    return Empty("Her çocuk için 0–17 arasında bir yaş gir.");
                ages.Add(age);
            }
            if (ages.Count != search.Children) return Empty("Yaş sayısı çocuk sayısıyla eşleşmeli.");
        }
        try
        {
            var cities = await booking.FindCitiesAsync(search.City, cancellationToken);
            if (cities.Length == 0) return Empty("Bu adla bir şehir bulunamadı.");
            var city = cities.FirstOrDefault(c => c.DestinationId == destinationId);
            if (city == null && cities.Length == 1) city = cities[0];
            if (city == null) return View("ChooseCity", new CityChoices(search, childAges, cities));
            ViewData["ResolvedCity"] = city.Label ?? city.Name;
            ViewData["DestinationId"] = city.DestinationId;
            var hotels = await booking.SearchHotelsAsync(city, search, ages.ToArray(), cancellationToken);
            return View(new LiveResults(search, hotels, hotels.Length == 0 ? "Bu tarihlerde otel bulunamadı." : null));
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.TooManyRequests)
        { return Empty("RapidAPI istek sınırına ulaşıldı."); }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        { return Empty("RapidAPI erişimi reddetti. Anahtar ve aboneliği kontrol et."); }
        catch (HttpRequestException) { return Empty("Otel sağlayıcısından sonuç alınamadı."); }
        catch (JsonException) { return Empty("Otel sağlayıcısından beklenmeyen veri geldi."); }
        catch (InvalidOperationException) { return Empty("RapidAPI yapılandırmasını kontrol et."); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return Empty("Otel araması zaman aşımına uğradı."); }
    }

    [HttpGet]
    public async Task<IActionResult> Detail(long id, [FromQuery] AtlasSearch search, string? childAges,
        [FromServices] BookingApiService booking, CancellationToken cancellationToken)
    {
        IActionResult Message(string message) => View(new LiveHotelPage(search, null, message));
        if (id <= 0 || !ModelState.IsValid) return Message("Otel veya arama bilgileri geçersiz.");
        var ages = search.Children == 0 ? Array.Empty<string>() : (childAges ?? "").Split(',', StringSplitOptions.TrimEntries);
        if (ages.Length != search.Children || ages.Any(a => !int.TryParse(a, out var age) || age < 0 || age > 17))
            return Message("Aramadaki çocuk yaşlarını kontrol et.");
        try
        {
            var hotel = await booking.GetHotelDetailsAsync(id, search, string.Join(",", ages), cancellationToken);
            var destinationId = Request.Query["destinationId"].ToString();

            if (!string.IsNullOrWhiteSpace(destinationId))
            {
                var property = booking.GetCachedListProperty(
                    id, destinationId, search, ages.Select(age => int.Parse(age)).ToArray());

                ViewData["ListPrice"] = property?.PriceBreakdown;
                ViewData["ListProperty"] = property;
            }
            return hotel == null ? Message("Seçilen otel için detay bulunamadı.") : View(new LiveHotelPage(search, hotel, null));
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.TooManyRequests)
        { return Message("İstek kotası doldu. Daha sonra tekrar dene."); }
        catch (HttpRequestException) { return Message("Otel detayları şu anda alınamıyor."); }
        catch (JsonException) { return Message("Sağlayıcıdan beklenmeyen detay verisi geldi."); }
        catch (InvalidOperationException) { return Message("RapidAPI yapılandırmasını kontrol et."); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return Message("Otel detay isteği zaman aşımına uğradı."); }
    }
    [HttpGet("/oteller")]
    public IActionResult Index(string? city)
    {
        var search = new AtlasSearch
        {
            City = city?.Trim() ?? string.Empty
        };

        return View(search);
    }
}

public sealed record CityChoices(AtlasSearch Search, string? ChildAges, BookingCity[] Cities);
