using Microsoft.EntityFrameworkCore;
using FitTracker.Models;

namespace FitTracker.Data;

public class AppDbContext : DbContext
{
    public DbSet<Training> Trainings => Set<Training>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=FitTrackerDB;User Id=sa;Password=StrongPass123!;TrustServerCertificate=True;"
        );
    }
}