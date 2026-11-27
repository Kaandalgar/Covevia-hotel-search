using System.Text.Json.Serialization;

namespace RotaAtlasi.Atlas;

public sealed record BookingAmount(decimal? Value, string? Currency);
public sealed record BookingPrice(BookingAmount? GrossPrice, BookingAmount? ExcludedPrice);
public sealed record BookingProperty(string? Name, string[]? PhotoUrls, decimal? ReviewScore,
    int? ReviewCount, int? PropertyClass, BookingPrice? PriceBreakdown);
public sealed record BookingOffer([property: JsonPropertyName("hotel_id")] long Id, BookingProperty? Property);
public sealed record BookingPage(BookingOffer[]? Hotels);
public sealed record BookingSearchResponse(bool Status, BookingPage? Data);
public sealed record LiveResults(AtlasSearch Search, BookingOffer[] Hotels, string? Message);
