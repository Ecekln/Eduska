namespace Eduska.Models;

// Model: Bir kursun hangi bilgileri tasidigini tanimlar.
public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Level { get; set; } = "";
    public string Instructor { get; set; } = "";
    public int Lessons { get; set; }
    public int Hours { get; set; }
    public string Description { get; set; } = "";
    public string Symbol { get; set; } = "";
    public string Color { get; set; } = "";

    // 0 ile 100 arasinda ornek ilerleme yuzdesi.
    public int Progress { get; set; }
}
