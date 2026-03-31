using Kursan.Services;
using Microsoft.EntityFrameworkCore;
using Kursan.Models;

namespace Kursan.Services
{
    public class SupplierService : IService<Supplier>
    {
        private readonly AppDbContext db;

        public SupplierService(AppDbContext context)
        {
            db = context;
        }

        public async Task<IEnumerable<Supplier>> GetAll()
        {
            return await db.Suppliers.ToListAsync();
        }

        public async Task<Supplier> GetById(int id)
        {
            return await db.Suppliers.FindAsync(id);
        }

        public async Task Create(Supplier entity)
        {
            db.Suppliers.Add(entity);
            await db.SaveChangesAsync();
        }

        public async Task Update(Supplier entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.Suppliers.Update(entity);
            await db.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var client = await db.Suppliers.FindAsync(id);
            if (client != null)
            {
                db.Suppliers.Remove(client);
                await db.SaveChangesAsync();
            }
        }
    }
}