using Microsoft.EntityFrameworkCore;

namespace Belchikov_453501.Persistense.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        Database.EnsureCreated();
    }
    public DbSet<SushiSet> SushiSets { get; set; }
    public DbSet<SushiSetItem> SushiSetItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SushiSetItem>()
            .OwnsOne<Sushi>(s => s.SushiType);

        modelBuilder.Entity<SushiSet>()
            .HasMany(s => s.SushiSetItems)
            .WithOne(i => i.SushiSet)
            .HasForeignKey(s => s.SushiSetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}   