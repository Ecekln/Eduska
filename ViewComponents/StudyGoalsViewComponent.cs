using Eduska.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eduska.ViewComponents;

// ViewComponent: Ogrencinin hedeflerini kendi mantigiyla secip gosteren bagimsiz parca.
// Kullanim: @await Component.InvokeAsync("StudyGoals", new { courseId = 1 })
// courseId verilirse sadece o kursun hedefleri, verilmezse tum hedefler listelenir.
public class StudyGoalsViewComponent(EduskaDbContext database) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int? courseId = null, int max = 5)
    {
        var goals = database.StudyGoals.AsNoTracking();

        if (courseId.HasValue)
        {
            goals = goals.Where(goal => goal.CourseId == courseId.Value);
        }

        // Bos liste mesajinda ve "hedef ekle" linkinde kullanilir.
        ViewBag.CourseId = courseId;

        // Views/Shared/Components/StudyGoals/Default.cshtml dosyasini calistirir.
        return View(await goals.OrderByDescending(goal => goal.CreatedAt)
            .ThenByDescending(goal => goal.Id)
            .Take(max)
            .ToListAsync());
    }
}
