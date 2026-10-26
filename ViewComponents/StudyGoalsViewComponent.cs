using Eduska.Models;
using Microsoft.AspNetCore.Mvc;

namespace Eduska.ViewComponents;

// ViewComponent: Ogrencinin hedeflerini kendi mantigiyla secip gosteren bagimsiz parca.
// Kullanim: @await Component.InvokeAsync("StudyGoals", new { courseId = 1 })
// courseId verilirse sadece o kursun hedefleri, verilmezse tum hedefler listelenir.
public class StudyGoalsViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(int? courseId = null, int max = 5)
    {
        var goals = StudyGoalStore.All.AsEnumerable();

        if (courseId.HasValue)
        {
            goals = goals.Where(goal => goal.CourseId == courseId.Value);
        }

        // Bos liste mesajinda ve "hedef ekle" linkinde kullanilir.
        ViewBag.CourseId = courseId;

        // Views/Shared/Components/StudyGoals/Default.cshtml dosyasini calistirir.
        return View(goals.Take(max).ToList());
    }
}
