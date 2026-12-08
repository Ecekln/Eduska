using Eduska.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Eduska.Controllers;

public class StudentController(EduskaDbContext database) : Controller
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

    // GET /Student/NewGoal veya /Student/NewGoal?courseId=2 -> bos hedef formu
    public IActionResult NewGoal(int? courseId)
    {
        var goal = new StudyGoal { CourseId = courseId ?? 0 };
        FillCourseList();
        return View(goal);
    }

    // POST: Formdaki alanlar model binding ile StudyGoal nesnesine dolar.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NewGoal(StudyGoal goal)
    {
        // Hata varsa formu girilen degerlerle tekrar goster.
        if (!ValidateGoal(goal))
        {
            FillCourseList();
            return View(goal);
        }

        goal.Id = 0;
        goal.CreatedAt = DateTime.Now;
        database.StudyGoals.Add(goal);
        await database.SaveChangesAsync();

        // TempData bir sonraki istekte (Dashboard) okunup silinir.
        TempData["Message"] = $"\"{goal.Title}\" hedefin kaydedildi.";
        return RedirectToAction(nameof(Dashboard));
    }

    // GET /Student/EditGoal/3 -> formu mevcut hedefin degerleriyle doldurur.
    // returnUrl: kaydettikten sonra kullanicinin geldigi sayfaya donmek icin.
    public async Task<IActionResult> EditGoal(int id, string? returnUrl)
    {
        var goal = await database.StudyGoals.FindAsync(id);

        if (goal == null)
        {
            return NotFound();
        }

        ViewBag.ReturnUrl = returnUrl;
        FillCourseList();
        return View(goal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditGoal(int id, StudyGoal goal, string? returnUrl)
    {
        goal.Id = id;

        if (!ValidateGoal(goal))
        {
            ViewBag.ReturnUrl = returnUrl;
            FillCourseList();
            return View(goal);
        }

        var updated = await database.StudyGoals.Where(existing => existing.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(existing => existing.CourseId, goal.CourseId)
                .SetProperty(existing => existing.CourseTitle, goal.CourseTitle)
                .SetProperty(existing => existing.CourseColor, goal.CourseColor)
                .SetProperty(existing => existing.CourseSymbol, goal.CourseSymbol)
                .SetProperty(existing => existing.Title, goal.Title)
                .SetProperty(existing => existing.WeeklyHours, goal.WeeklyHours)
                .SetProperty(existing => existing.TargetDate, goal.TargetDate)
                .SetProperty(existing => existing.Note, goal.Note));

        if (updated == 0)
        {
            return NotFound();
        }

        // Mesaj _Layout'ta gosterildigi icin hangi sayfaya donersek donelim gorunur.
        TempData["Message"] = $"\"{goal.Title}\" hedefin güncellendi.";
        return ReturnToGoals(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGoal(int id, string? returnUrl)
    {
        var deleted = await database.StudyGoals.Where(goal => goal.Id == id).ExecuteDeleteAsync();
        if (deleted == 0)
        {
            return NotFound();
        }

        TempData["Message"] = "Çalışma hedefin silindi.";
        return ReturnToGoals(returnUrl);
    }

    private IActionResult ReturnToGoals(string? returnUrl)
    {
        // Sadece site ici adreslere don; disaridan gelen adresleri yok say.
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Dashboard));
    }

    // Ekleme ve duzenleme icin ortak kontroller.
    // Gecerliyse kurs bilgilerini hedefe kopyalar ve true doner.
    private bool ValidateGoal(StudyGoal goal)
    {
        var course = CourseCatalog.All.FirstOrDefault(course => course.Id == goal.CourseId);

        if (course == null)
        {
            ModelState.AddModelError(nameof(StudyGoal.CourseId), "Lütfen listeden bir eğitim seç.");
        }

        if (goal.TargetDate.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(StudyGoal.TargetDate), "Hedef tarihi bugünden önce olamaz.");
        }

        if (!ModelState.IsValid || course == null)
        {
            return false;
        }

        goal.CourseTitle = course.Title;
        goal.CourseColor = course.Color;
        goal.CourseSymbol = course.Symbol;
        return true;
    }

    // DropDownListFor icin kurs listesini hazirlar.
    private void FillCourseList()
    {
        ViewBag.Courses = new SelectList(CourseCatalog.All, nameof(Course.Id), nameof(Course.Title));
    }
}
