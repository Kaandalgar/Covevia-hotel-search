using Microsoft.Extensions.Caching.Memory;
using RotaAtlasi.Atlas;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace RotaAtlasi.Services;

public sealed record BookingCity(
    string Name,
    [property: JsonPropertyName("dest_id")] string DestinationId,
    [property: JsonPropertyName("search_type")] string SearchType,
    [property: JsonPropertyName("cc1")] string CountryCode,
    string? Label = null);

public sealed class BookingApiService
{
    private sealed record SearchResponse(bool Status, BookingCity[]? Data);

    private readonly HttpClient _client;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _settings;

    public BookingApiService(
        HttpClient client, IMemoryCache cache, IConfiguration settings)
    {
        _client = client;
        _cache = cache;
        _settings = settings;
    }

    public async Task<BookingCity[]> FindCitiesAsync(
        string cityName, CancellationToken token)
    {
        var name = cityName.Trim();
        var cacheKey = "destinations:" + name.ToUpperInvariant();

        if (_cache.TryGetValue<BookingCity[]>(cacheKey, out var cached) &&
            cached is not null)
        {
            return cached;
        }

        var result = await GetAsync<SearchResponse>(
            "searchDestination?query=" + Uri.EscapeDataString(name), token);

        if (result?.Status != true || result.Data is null)
            throw new HttpRequestException("Şehir araması başarısız oldu.");

        var cities = result.Data
            .Where(city =>
                string.Equals(city.SearchType, "city", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(city.DestinationId) &&
                !string.IsNullOrWhiteSpace(city.Name))
            .DistinctBy(city => city.DestinationId)
            .OrderByDescending(city =>
                string.Equals(city.Name, name, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        _cache.Set(
            cacheKey, cities,
            cities.Length == 0 ? TimeSpan.FromMinutes(5) : TimeSpan.FromHours(12));

        return cities;
    }

    public async Task<BookingCity?> FindCityAsync(
        string cityName, CancellationToken token)
    {
        var cities = await FindCitiesAsync(cityName, token);

        return cities.FirstOrDefault(city =>
            string.Equals(city.Name, cityName.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public async Task<BookingOffer[]> SearchHotelsAsync(
        BookingCity city, AtlasSearch search, int[] ages, CancellationToken token)
    {
        var query = HotelSearchPath(city.DestinationId, search, ages);

        if (_cache.TryGetValue<BookingOffer[]>(query, out var cached) &&
            cached is not null)
        {
            return cached;
        }

        var result = await GetAsync<BookingSearchResponse>(query, token);

        if (result?.Status != true || result.Data?.Hotels is null)
            throw new HttpRequestException("Otel listesi alınamadı.");

        var offers = result.Data.Hotels
            .Where(hotel => hotel.Property?.Name is not null)
            .ToArray();

        _cache.Set(query, offers, TimeSpan.FromMinutes(10));
        return offers;
    }

    public BookingProperty? GetCachedListProperty(
     long hotelId, string destinationId, AtlasSearch search, int[] ages)
    {
        var query = HotelSearchPath(destinationId, search, ages);

        return _cache.TryGetValue<BookingOffer[]>(query, out var hotels)
            ? hotels?.FirstOrDefault(hotel => hotel.Id == hotelId)?.Property
            : null;
    }

    private static string HotelSearchPath(
        string destinationId, AtlasSearch search, int[] ages)
    {
        var query = FormattableString.Invariant(
            $"searchHotels?dest_id={Uri.EscapeDataString(destinationId)}&search_type=city&arrival_date={search.Arrival:yyyy-MM-dd}&departure_date={search.Departure:yyyy-MM-dd}&adults={search.Adults}&room_qty=1&currency_code={search.Currency}");

        if (ages.Length > 0)
            query += "&children_age=" + string.Join(",", ages);

        return query;
    }

    public async Task<HotelDetailsData?> GetHotelDetailsAsync(
        long id, AtlasSearch search, string ages, CancellationToken token)
    {
        var path = FormattableString.Invariant(
            $"getHotelDetails?hotel_id={id}&arrival_date={search.Arrival:yyyy-MM-dd}&departure_date={search.Departure:yyyy-MM-dd}&adults={search.Adults}&room_qty=1&currency_code={search.Currency}&languagecode=tr");

        if (ages.Length > 0)
            path += "&children_age=" + Uri.EscapeDataString(ages);

        if (_cache.TryGetValue<HotelDetailsData>(path, out var cached))
            return cached;

        var response = await GetAsync<HotelDetailsResponse>(path, token);

        if (response?.Status != true)
            throw new HttpRequestException("Detay isteği başarısız oldu.");

        var hotel = response.Data;

        if (hotel is null || hotel.Id != id)
            return null;

        _cache.Set(path, hotel, TimeSpan.FromMinutes(10));
        return hotel;
    }

    private async Task<T?> GetAsync<T>(
        string path, CancellationToken cancellationToken) where T : class
    {
        if (_settings["Booking:ScreenshotMode"] == "true")
            return BookingScreenshotData.Read<T>(path);

        const string host = "booking-com15.p.rapidapi.com";
        var key = _settings["RapidApi:Key"];

        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException(
                "RapidApi:Key kullanıcı gizli dizisinde tanımlanmalı.");

        using var request = new HttpRequestMessage(
            HttpMethod.Get, $"https://{host}/api/v1/hotels/{path}");

        request.Headers.Add("X-RapidAPI-Key", key);
        request.Headers.Add("X-RapidAPI-Host", host);

        using var response = await _client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>(
            cancellationToken: cancellationToken);
    }
}