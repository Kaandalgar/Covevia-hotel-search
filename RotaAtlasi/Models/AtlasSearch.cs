using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RotaAtlasi.Atlas;

public class AtlasSearch : IValidatableObject
{
    [Required(ErrorMessage = "Bir şehir girin.")]
    public string City { get; set; } = "Antalya";
    public DateTime Arrival { get; set; } = DateTime.Today.AddDays(7);
    public DateTime Departure { get; set; } = DateTime.Today.AddDays(9);
    [Range(1, 12, ErrorMessage = "Yetişkin sayısı 1–12 arasında olmalı.")]
    public int Adults { get; set; } = 2;
    [Range(0, 6, ErrorMessage = "Çocuk sayısı 0–6 arasında olmalı.")]
    public int Children { get; set; }
    public string Currency { get; set; } = "TRY";

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Arrival.Date < DateTime.Today || Departure.Date <= Arrival.Date)
            yield return new ValidationResult("Giriş bugünden önce, çıkış da girişten önce veya girişle aynı gün olamaz.");
        if (Currency != "TRY" && Currency != "EUR" && Currency != "USD")
            yield return new ValidationResult("TRY, EUR veya USD seçin.");
    }
}

public record AtlasHotel(int Id, string Name, string District, string Image, string Description,
    string Address, string[] Amenities, decimal Score, int TryPrice, int EurPrice, int UsdPrice)
{
    public string Price(string currency) => currency switch
    {
        "EUR" => $"{EurPrice} €",
        "USD" => $"{UsdPrice} $",
        _ => TryPrice.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("tr-TR")) + " ₺"
    };
}

public record AtlasResults(AtlasSearch Search, AtlasHotel[] Hotels);
public record AtlasDetail(AtlasSearch Search, AtlasHotel Hotel);
