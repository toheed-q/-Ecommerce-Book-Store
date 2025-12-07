using FableNest.FableNestModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace FableNest.FableNestModels.Data;

public class ApplicationDBContext : DbContext
{
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext>options) : base(options) 
    { 
        
    }
    public DbSet<Category> Category {  get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId=1, Name="Action",DisplayOrder=1},
            new Category { CategoryId = 2, Name = "Comedy", DisplayOrder = 2 },
            new Category { CategoryId = 3, Name = "Horror", DisplayOrder = 3 }
            );

    }

}
