using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RotaAtlasi.Atlas;

public record HotelDetailsResponse(bool Status, HotelDetailsData? Data);

public record HotelDetailsData(
    [property: JsonPropertyName("hotel_id")] long Id,
    [property: JsonPropertyName("hotel_name")] string? Name,
    string? City,
    string? Address,
    string? District,
    decimal? Latitude,
    decimal? Longitude,
    [property: JsonPropertyName("review_nr")] int? Reviews,
    [property: JsonPropertyName("facilities_block")] FacilityList? Facilities,
    Dictionary<string, RoomDetail>? Rooms,
    RoomOffer[]? Block,
    [property: JsonPropertyName("min_room_distribution")] GuestDistribution? Distribution,
    [property: JsonPropertyName("product_price_breakdown")] DetailPrices? Prices,
    [property: JsonPropertyName("url")] string? BookingUrl = null);

public record FacilityList(FacilityItem[]? Facilities);

public record FacilityItem(string? Name);

public record RoomDetail(string? Description, RoomPhoto[]? Photos);

public record RoomPhoto(
    [property: JsonPropertyName("url_max750")] string? Url);

public record RoomOffer(
    [property: JsonPropertyName("room_id")] long? Id,
    [property: JsonPropertyName("room_name")] string? Name,
    [property: JsonPropertyName("room_surface_in_m2")]
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    decimal? SizeM2 = null,
    [property: JsonPropertyName("max_occupancy")]
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    int? MaxOccupancy = null);

public record GuestDistribution(int? Adults, JsonElement Children);

public record DetailPrices(
    [property: JsonPropertyName("gross_amount")] BookingAmount? Gross,
    [property: JsonPropertyName("excluded_amount")] BookingAmount? Extra);

public record LiveHotelPage(
    AtlasSearch Search,
    HotelDetailsData? Hotel,
    string? Message);