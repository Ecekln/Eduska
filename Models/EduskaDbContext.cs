using Microsoft.EntityFrameworkCore;

namespace Eduska.Models;

public class EduskaDbContext(DbContextOptions<EduskaDbContext> options) : DbContext(options)
{
    public DbSet<StudyGoal> StudyGoals => Set<StudyGoal>();
}
