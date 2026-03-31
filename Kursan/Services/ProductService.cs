using Kursan.Services;
using Microsoft.EntityFrameworkCore;
using Kursan.Models;

namespace Kursan.Services
{
    public class ProductService : IService<Product>
    {
        private readonly AppDbContext db;

        public ProductService(AppDbContext context)
        {
            db = context;
        }

        public async Task<IEnumerable<Product>> GetAll()
        {
            return await db.Products.ToListAsync();
        }

        public async Task<Product> GetById(int id)
        {
            return await db.Products.FindAsync(id);
        }

        public async Task Create(Product entity)
        {
            db.Products.Add(entity);
            await db.SaveChangesAsync();
        }

        public async Task Update(Product entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.Products.Update(entity);
            await db.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var client = await db.Products.FindAsync(id);
            if (client != null)
            {
                db.Products.Remove(client);
                await db.SaveChangesAsync();
            }
        }
    }
}