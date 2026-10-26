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
        var course = CourseCatalog.All.FirstOrDefault(course => course.Id == goal.CourseId);

        if (course == null)
        {
            ModelState.AddModelError(nameof(StudyGoal.CourseId), "Lütfen listeden bir eğitim seç.");
        }

        if (goal.TargetDate.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(StudyGoal.TargetDate), "Hedef tarihi bugünden önce olamaz.");
        }

        // Hata varsa formu girilen degerlerle tekrar goster.
        if (!ModelState.IsValid || course == null)
        {
            FillCourseList();
            return View(goal);
        }

        goal.CourseTitle = course.Title;
        goal.CourseColor = course.Color;
        goal.CourseSymbol = course.Symbol;
        StudyGoalStore.Add(goal);

        // TempData bir sonraki istekte (Dashboard) okunup silinir.
        TempData["Message"] = $"\"{goal.Title}\" hedefin kaydedildi.";
        return RedirectToAction(nameof(Dashboard));
    }

    // DropDownListFor icin kurs listesini hazirlar.
    private void FillCourseList()
    {
        ViewBag.Courses = new SelectList(CourseCatalog.All, nameof(Course.Id), nameof(Course.Title));
    }
}
