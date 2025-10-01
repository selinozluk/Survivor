using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Survivor.Data.Models;

namespace Survivor.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Competitor> Competitors => Set<Competitor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Competitor>()
            .HasOne(x => x.Category)
            .WithMany(c => c.Competitors)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Competitor>().HasQueryFilter(x => !x.IsDeleted);

        // Seed (örnek)
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Ünlüler", CreatedDate = DateTime.Parse("2024-01-01 10:00:00").ToUniversalTime() },
            new Category { Id = 2, Name = "Gönüllüler", CreatedDate = DateTime.Parse("2024-01-01 10:00:00").ToUniversalTime() }
        );
        modelBuilder.Entity<Competitor>().HasData(
            new Competitor { Id = 1, FirstName = "Acun", LastName = "Ilıcalı", CategoryId = 1, CreatedDate = DateTime.Parse("2024-01-01 10:00:00").ToUniversalTime() },
            new Competitor { Id = 2, FirstName = "Aleyna", LastName = "Açev", CategoryId = 1, CreatedDate = DateTime.Parse("2024-01-01 10:00:00").ToUniversalTime() },
            new Competitor { Id = 3, FirstName = "Hadise", LastName = "Açıkgöz", CategoryId = 2, CreatedDate = DateTime.Parse("2024-01-01 10:00:00").ToUniversalTime() }
        );
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var e in ChangeTracker.Entries<BaseEntity>().Where(e => e.State == EntityState.Modified))
            e.Entity.ModifiedDate = DateTime.UtcNow;
        return base.SaveChangesAsync(cancellationToken);
    }
}
