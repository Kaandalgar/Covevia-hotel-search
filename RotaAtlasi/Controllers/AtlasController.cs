using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using RotaAtlasi.Atlas;

namespace RotaAtlasi.Controllers;

public class AtlasController : Controller
{
    public IActionResult Results([FromQuery] AtlasSearch search)
    {
        var matches = ModelState.IsValid && string.Equals(search.City?.Trim(), "Antalya", StringComparison.OrdinalIgnoreCase);
        return View(new AtlasResults(search, matches ? AntalyaCatalog.Hotels : Array.Empty<AtlasHotel>()));
    }

    public IActionResult Detail(int id, [FromQuery] AtlasSearch search)
    {
        var hotel = AntalyaCatalog.Hotels.FirstOrDefault(item => item.Id == id);
        if (hotel == null) return NotFound();
        if (!ModelState.IsValid) return RedirectToAction("Results");
        return View(new AtlasDetail(search, hotel));
    }
}
