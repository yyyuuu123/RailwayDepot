using Microsoft.AspNetCore.Mvc;

namespace RailwayDepot.Controllers
{
    [Route("img/[action]")]
    public class ImgController : Controller
    {
        [HttpGet]
        public IActionResult Tank()
        {
            // путь к картинке в ПРОЕКТЕ (не в wwwroot)
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "tank_nnk_1.png");
            if (!System.IO.File.Exists(path))
                return NotFound("Картинка не найдена на сервере");

            return PhysicalFile(path, "image/png");
        }
    }
}
