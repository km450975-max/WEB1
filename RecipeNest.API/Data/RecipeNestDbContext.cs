using Microsoft.EntityFrameworkCore;
using RecipeNest.API.Models;

namespace RecipeNest.API.Data;

public class RecipeNestDbContext : DbContext
{
    public RecipeNestDbContext(DbContextOptions<RecipeNestDbContext> options)
        : base(options)
    {
    }

    public DbSet<Chef> Chefs { get; set; }
    public DbSet<Recipe> Recipes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Chef)
            .WithMany(c => c.Recipes)
            .HasForeignKey(r => r.ChefId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

