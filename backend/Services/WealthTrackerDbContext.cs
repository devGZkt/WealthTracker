using Microsoft.EntityFrameworkCore;

public class WealthTrackerDbContext : DbContext
{
    // Constructor passes configuration option
    public WealthTrackerDbContext(DbContextOptions<WealthTrackerDbContext> options)
    : base(options)
    {
    }

    // DbSet represent tables in db
    public DbSet<Asset> Assets { get; set; }

    // Model/Db Configuration (Fluent API)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //Asset
        modelBuilder.Entity<Asset>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Ticker)
            .HasMaxLength(20);

            entity.Property(a => a.Name)
            .HasMaxLength(20);

            entity.Property(a => a.Type)
            .HasMaxLength(20);

            entity.Property(a => a.Currency)
            .HasMaxLength(3);
        });

        //DailyWealth
        modelBuilder.Entity<DailyWealth>(entity =>
        {
            entity.HasKey(d => d.Id);
        });
    }
}
