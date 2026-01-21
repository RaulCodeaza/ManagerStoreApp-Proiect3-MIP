using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shop.data.Models;

namespace Shop.data
{
    public class ProductService
    {
        ShopDbContext db = new ShopDbContext();

        public async Task<List<Product>> GetAllAsync()
        {
            return await db.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task AddAsync(Product product)
        {
            db.Products.Add(product);
            await db.SaveChangesAsync();
        }
    }
}
