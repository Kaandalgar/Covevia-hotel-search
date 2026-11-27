using Microsoft.AspNetCore.Mvc;

namespace RotaAtlasi.Controllers;

public class RehberController : Controller
{
    public IActionResult Hakkimizda() => View();
    public IActionResult Iletisim() => View();
}
