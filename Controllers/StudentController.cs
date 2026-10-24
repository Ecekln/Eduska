using Eduska.Models;
using Microsoft.AspNetCore.Mvc;

namespace Eduska.Controllers;

public class StudentController : Controller
{
    // Gercek oturum yerine simdilik ornek kayitli kurslari kullaniyoruz.öğrenci paneli
    public IActionResult Dashboard()
    {
        var enrolledCourses = CourseCatalog.Enrolled;
        return View(enrolledCourses);
    }
    //eğitimler
    public IActionResult MyCourses()
    {
        var enrolledCourses = CourseCatalog.Enrolled;
        return View(enrolledCourses);
    }
}

