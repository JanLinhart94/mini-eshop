using Microsoft.EntityFrameworkCore;
using MiniEshop.Domain.Entities;

namespace MiniEshop.Infrastructure.Persistence;

public class MiniEshopDbContext : DbContext
{
  public MiniEshopDbContext(DbContextOptions<MiniEshopDbContext> options)
      : base(options)
  {
  }

  public DbSet<Product> Products => Set<Product>();
  public DbSet<Category> Categories => Set<Category>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Category>()
        .HasMany(c => c.Products)
        .WithOne(p => p.Category)
        .HasForeignKey(p => p.CategoryId);

    modelBuilder.Entity<Product>()
        .Property(p => p.Price)
        .HasPrecision(18, 2);

    modelBuilder.Entity<Product>()
        .HasQueryFilter(p => !p.IsDeleted);

    modelBuilder.Entity<Category>()
        .HasQueryFilter(c => !c.IsDeleted);
  }
}