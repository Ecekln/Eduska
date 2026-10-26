using Eduska.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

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
    public IActionResult NewGoal(StudyGoal goal)
    {
        // Hata varsa formu girilen degerlerle tekrar goster.
        if (!ValidateGoal(goal))
        {
            FillCourseList();
            return View(goal);
        }

        StudyGoalStore.Add(goal);

        // TempData bir sonraki istekte (Dashboard) okunup silinir.
        TempData["Message"] = $"\"{goal.Title}\" hedefin kaydedildi.";
        return RedirectToAction(nameof(Dashboard));
    }

    // GET /Student/EditGoal/3 -> formu mevcut hedefin degerleriyle doldurur.
    // returnUrl: kaydettikten sonra kullanicinin geldigi sayfaya donmek icin.
    public IActionResult EditGoal(int id, string? returnUrl)
    {
        var goal = StudyGoalStore.Find(id);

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
    public IActionResult EditGoal(int id, StudyGoal goal, string? returnUrl)
    {
        goal.Id = id;

        if (!ValidateGoal(goal))
        {
            ViewBag.ReturnUrl = returnUrl;
            FillCourseList();
            return View(goal);
        }

        if (!StudyGoalStore.Update(goal))
        {
            return NotFound();
        }

        // Mesaj _Layout'ta gosterildigi icin hangi sayfaya donersek donelim gorunur.
        TempData["Message"] = $"\"{goal.Title}\" hedefin güncellendi.";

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
