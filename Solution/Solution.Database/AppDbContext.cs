using Microsoft.EntityFrameworkCore;
using Solution.Database.Entities;

namespace Solution.DataBase;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CostEntity> Costs { get; set; }

    public DbSet<TalismanEntity> Talismans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }
}
