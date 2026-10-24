using Eduska.Models;
using Microsoft.AspNetCore.Mvc;

namespace Eduska.Controllers;

public class CoursesController : Controller
{
    // Formdaki name="q" ve name="category" degerleri bu parametrelere gelir.--- eğitim listesi--
    public IActionResult Index(string? q, string? category)
    {
        // 1. Tum kurslarla basla.
        var courses = CourseCatalog.All.AsEnumerable();

        // 2. Arama kelimesi varsa kurs adi veya egitmen adina gore filtrele.
        if (!string.IsNullOrWhiteSpace(q))
        {
            courses = courses.Where(course =>
                course.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                course.Instructor.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        // 3. Kategori secilmisse yalnizca o kategoriyi goster.
        if (!string.IsNullOrWhiteSpace(category))
        {
            courses = courses.Where(course => course.Category == category);
        }

        // 4. Arama sonrasi formdaki secimleri koru.
        ViewBag.Query = q;
        ViewBag.Category = category;
        ViewBag.Categories = CourseCatalog.All
            .Select(course => course.Category)
            .Distinct()
            .ToList();

        // 5. Listeyi Views/Courses/Index.cshtml dosyasina gonder.
        return View(courses);
    }

    // Ornek adres: /Courses/Details/1 -> id = 1 ---eğitim detayı---
    public IActionResult Details(int id)
    {
        var course = CourseCatalog.All.FirstOrDefault(course => course.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        // Tek kurs gonderdigimiz icin Details view'inda @model Course yazilir.
        return View(course);
    }
}

