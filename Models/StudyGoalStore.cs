namespace Eduska.Models;

// Veritabani gelene kadar formdan girilen hedefleri bellekte tutuyoruz.
// Uygulama yeniden baslatilinca liste sifirlanir.
public static class StudyGoalStore
{
    private static readonly List<StudyGoal> goals = new();
    private static readonly object locker = new();
    private static int nextId = 1;

    // En yeni hedef en ustte gelsin.
    public static IReadOnlyList<StudyGoal> All
    {
        get
        {
            lock (locker)
            {
                return goals.OrderByDescending(goal => goal.CreatedAt).ToList();
            }
        }
    }

    public static void Add(StudyGoal goal)
    {
        lock (locker)
        {
            goal.Id = nextId++;
            goal.CreatedAt = DateTime.Now;
            goals.Add(goal);
        }
    }

    public static StudyGoal? Find(int id)
    {
        lock (locker)
        {
            return goals.FirstOrDefault(goal => goal.Id == id);
        }
    }

    // Formdan gelen yeni degerleri mevcut hedefin uzerine yazar.
    // Bulunamazsa false doner.
    public static bool Update(StudyGoal updated)
    {
        lock (locker)
        {
            var goal = goals.FirstOrDefault(goal => goal.Id == updated.Id);

            if (goal == null)
            {
                return false;
            }

            goal.CourseId = updated.CourseId;
            goal.CourseTitle = updated.CourseTitle;
            goal.CourseColor = updated.CourseColor;
            goal.CourseSymbol = updated.CourseSymbol;
            goal.Title = updated.Title;
            goal.WeeklyHours = updated.WeeklyHours;
            goal.TargetDate = updated.TargetDate;
            goal.Note = updated.Note;
            return true;
        }
    }
}
