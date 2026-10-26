using System.ComponentModel.DataAnnotations;

namespace Eduska.Models;

// Model: Ogrencinin bir kurs icin belirledigi calisma hedefi.
// Display adlari HtmlHelper'larin (LabelFor) urettigi etiketlerde gorunur.
public class StudyGoal
{
    public int Id { get; set; }

    [Display(Name = "Eğitim")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir eğitim seç.")]
    public int CourseId { get; set; }

    [Display(Name = "Hedefin")]
    [Required(ErrorMessage = "Hedefini kısaca yazmalısın.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Hedef 3-80 karakter arasında olmalı.")]
    public string Title { get; set; } = "";

    [Display(Name = "Haftalık çalışma (saat)")]
    [Range(1, 40, ErrorMessage = "Haftalık süre 1 ile 40 saat arasında olmalı.")]
    public int WeeklyHours { get; set; } = 3;

    [Display(Name = "Hedef tarihi")]
    [DataType(DataType.Date)]
    public DateTime TargetDate { get; set; } = DateTime.Today.AddDays(14);

    [Display(Name = "Notun (isteğe bağlı)")]
    [StringLength(300, ErrorMessage = "Not en fazla 300 karakter olabilir.")]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    // Kaydederken kurs adini da tutuyoruz; listede tekrar aramaya gerek kalmaz.
    public string CourseTitle { get; set; } = "";
    public string CourseColor { get; set; } = "";
    public string CourseSymbol { get; set; } = "";

    public int DaysLeft => (TargetDate.Date - DateTime.Today).Days;
}
