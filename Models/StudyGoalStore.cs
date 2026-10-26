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
}
