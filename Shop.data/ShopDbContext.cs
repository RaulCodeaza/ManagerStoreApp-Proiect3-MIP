using Microsoft.EntityFrameworkCore;
using Shop.data.Models;

namespace Shop.data;

public class ShopDbContext : DbContext
{
    public ShopDbContext()
    {
        Database.EnsureCreated();
    }
    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=shop.db");
    }
}
