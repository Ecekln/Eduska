namespace Eduska.Models;

// Veritabani gelene kadar kurslari burada tutuyoruz.
// Yeni kurs eklemek icin bir new Course blogu eklemek yeterlidir.
public static class CourseCatalog
{
    public static IReadOnlyList<Course> All { get; } = new List<Course>
    {
        new Course
        {
            Id = 1,
            Title = "Sıfırdan Web Geliştirme",
            Category = "Yazılım",
            Level = "Başlangıç",
            Instructor = "Elif Yılmaz",
            Lessons = 24,
            Hours = 16,
            Description = "HTML, CSS ve JavaScript ile fikirlerini çalışan web sayfalarına dönüştür. Responsive tasarımın temellerini gerçek örneklerle öğren.",
            Symbol = "</>",
            Color = "purple",
            Progress = 45,
        },
        new Course
        {
            Id = 2,
            Title = "Python ile İlk Adım",
            Category = "Yazılım",
            Level = "Başlangıç",
            Instructor = "Emre Kaya",
            Lessons = 18,
            Hours = 12,
            Description = "Değişkenlerden fonksiyonlara, Python programlamaya sağlam bir başlangıç yap. Küçük uygulamalarla problem çözme becerini geliştir.",
            Symbol = "Py",
            Color = "blue",
            Progress = 20,
        },
        new Course
        {
            Id = 3,
            Title = "UI / UX Tasarım Temelleri",
            Category = "Tasarım",
            Level = "Başlangıç",
            Instructor = "Selin Demir",
            Lessons = 20,
            Hours = 14,
            Description = "Kullanıcı ihtiyaçlarını keşfet, arayüz tasarla ve anlaşılır dijital deneyimler oluştur. Tasarım sürecini adım adım keşfet.",
            Symbol = "✦",
            Color = "pink",
        },
        new Course
        {
            Id = 4,
            Title = "C# ve Nesne Yönelimli Programlama",
            Category = "Yazılım",
            Level = "Orta",
            Instructor = "Mert Aydın",
            Lessons = 28,
            Hours = 22,
            Description = "Sınıflar, kalıtım ve arayüzlerle sürdürülebilir uygulamalar geliştir. C# ile nesne yönelimli düşünmeyi öğren.",
            Symbol = "C#",
            Color = "mint",
            Progress = 65,
        },
        new Course
        {
            Id = 5,
            Title = "Dijital Pazarlamaya Giriş",
            Category = "İş & Kariyer",
            Level = "Başlangıç",
            Instructor = "Deniz Arslan",
            Lessons = 16,
            Hours = 10,
            Description = "Hedef kitleni tanı, içerik stratejisi geliştir ve dijital kanalların temellerini öğren.",
            Symbol = "↗",
            Color = "orange",
        },
        new Course
        {
            Id = 6,
            Title = "Veri Analizi Temelleri",
            Category = "Veri Bilimi",
            Level = "Orta",
            Instructor = "Ece Aksoy",
            Lessons = 22,
            Hours = 18,
            Description = "Verileri anlamlı bilgilere dönüştür. Veri temizleme, temel analiz ve görselleştirme yöntemlerini keşfet.",
            Symbol = "▥",
            Color = "teal",
        }

    };
    // Ornek ogrenci listesi: ilerleme degeri sifirdan buyuk olan kurslar.
    public static IEnumerable<Course> Enrolled
    {
        get
        {
            return All.Where(course => course.Progress > 0);
        }
    }
}
