using GroceryStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Infrastructure.Persistence;

public class GroceryStoreDbContext : DbContext
{
    public GroceryStoreDbContext(DbContextOptions<GroceryStoreDbContext> options) : base(options) { }

    public DbSet<Grocery> Groceries { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Grocery>(entity =>
        {
            entity.Property(p => p.Price).HasPrecision(18, 2);
            entity.HasOne(d => d.Category)
                  .WithMany(p => p.Groceries)
                  .HasForeignKey(d => d.CategoryId);
        });

        // Seeding Data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Fruits", Description = "Fresh seasonal fruits" },
            new Category { Id = 2, Name = "Vegetables", Description = "Organic green vegetables" },
            new Category { Id = 3, Name = "Dairy", Description = "Milk, Cheese, and Eggs" }
        );

        modelBuilder.Entity<Grocery>().HasData(
            new Grocery { Id = 1, Name = "Organic Apple", Price = 0.99m, Quantity = 100, CategoryId = 1 },
            new Grocery { Id = 2, Name = "Banana", Price = 0.50m, Quantity = 150, CategoryId = 1 },
            new Grocery { Id = 3, Name = "Spinach", Price = 1.99m, Quantity = 40, CategoryId = 2 }
        );
    }
}
