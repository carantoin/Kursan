using Kursan.Services;
using Microsoft.EntityFrameworkCore;
using Kursan.Models;

namespace Kursan.Services
{
    public class SaleService : IService<Sale>
    {
        private readonly AppDbContext db;

        public SaleService(AppDbContext context)
        {
            db = context;
        }

        public async Task<IEnumerable<Sale>> GetAll()
        {
            return await db.Sales.ToListAsync();
        }

        public async Task<Sale> GetById(int id)
        {
            return await db.Sales.FindAsync(id);
        }

        public async Task Create(Sale entity)
        {
            db.Sales.Add(entity);
            await db.SaveChangesAsync();
        }

        public async Task Update(Sale entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.Sales.Update(entity);
            await db.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var client = await db.Sales.FindAsync(id);
            if (client != null)
            {
                db.Sales.Remove(client);
                await db.SaveChangesAsync();
            }
        }
    }
}