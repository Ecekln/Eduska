using Eduska.Models;
using Microsoft.AspNetCore.Mvc;

namespace Eduska.Controllers;

public class HomeController : Controller
{
    // / veya /Home/Index adresi: ilk uc kursu ana sayfaya gonderir.
    public IActionResult Index()
    {
        var featuredCourses = CourseCatalog.All.Take(3);
        return View(featuredCourses);
    }

    // /Home/About adresi: veri gerektirmeyen hakkimizda sayfasi.
    public IActionResult About()
    {
        return View();
    }
}

