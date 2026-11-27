using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RotaAtlasi.Services;

namespace RotaAtlasi.Controllers;

public sealed class BookingTestController : ControllerBase
{
    [HttpGet("/dev/booking/city")]
    public async Task<IActionResult> City([FromQuery] string? name,
        [FromServices] IWebHostEnvironment environment, [FromServices] BookingApiService booking,
        CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            return BadRequest("1–100 karakter arasında bir şehir adı gir.");
        try
        {
            var city = await booking.FindCityAsync(name, cancellationToken);
            if (city is null) return NotFound("Bu adla eşleşen şehir bulunamadı.");
            return Ok(city);
        }
        catch (InvalidOperationException ex) { return Problem(ex.Message); }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.TooManyRequests)
        { return StatusCode(429, "RapidAPI istek sınırına ulaşıldı."); }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized)
        { return StatusCode(502, "RapidAPI erişimi reddetti. Anahtarı ve aboneliği kontrol et."); }
        catch (HttpRequestException) { return StatusCode(502, "RapidAPI şehir araması başarısız oldu."); }
        catch (JsonException) { return StatusCode(502, "API beklenen JSON biçiminde yanıt vermedi."); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return StatusCode(504, "RapidAPI yanıtı zamanında alınamadı."); }
    }
}
