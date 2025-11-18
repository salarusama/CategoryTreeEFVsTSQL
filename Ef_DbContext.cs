using Microsoft.EntityFrameworkCore;

namespace _4LvlCatTSQLvsEF;

public class Ef_DbContext: DbContext
{
    public Ef_DbContext(DbContextOptions<Ef_DbContext> options) : base(options)
    {
    }
    public DbSet<Category> Category { get; set; }
    public DbSet<CategoryDto> CategorySPDto { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { ID = 1, Title = "Electronics", ParentID = null },
            new Category { ID = 2, Title = "Apparel", ParentID = null },
            new Category { ID = 3, Title = "Home Goods", ParentID = null },
            
            new Category { ID = 4, Title = "Phones & Accessories", ParentID = 1 },
            new Category { ID = 5, Title = "TV & Home Theater", ParentID = 1 },
            new Category { ID = 6, Title = "Men Clothing", ParentID = 2 },
            new Category { ID = 7, Title = "Women Clothing", ParentID = 2 },
            new Category { ID = 8, Title = "Kitchen & Dining", ParentID = 3 },
            
            new Category { ID = 9, Title = "Smartphones", ParentID = 4 },            
            new Category { ID = 10, Title = "Cases & Protectors", ParentID = 4 },
            new Category { ID = 11, Title = "Shirts", ParentID = 6 },
            new Category { ID = 12, Title = "Pants", ParentID = 7 },
            new Category { ID = 13, Title = "Cookware", ParentID = 8 },

            new Category { ID = 14, Title = "iPhone 16", ParentID = 9 },
            new Category { ID = 15, Title = "Samsung Galaxy S25", ParentID = 9 },
            new Category { ID = 16, Title = "T-Shirts", ParentID = 11 },
            new Category { ID = 17, Title = "Dress Shirts", ParentID = 11 }

        );

        modelBuilder.Entity<Category>()
            .HasOne(c => c.ParentCategory)
            .WithMany()
            .HasForeignKey(c => c.ParentID);

        modelBuilder.Entity<CategoryDto>().HasNoKey();

        base.OnModelCreating(modelBuilder);
    }
    
}
