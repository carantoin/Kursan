using Kursan.Services;
using Microsoft.EntityFrameworkCore;
using Kursan.Models;

namespace Kursan.Services
{
    public class CustomerService : IService<Customer>
    {
        private readonly AppDbContext db;

        public CustomerService(AppDbContext context)
        {
            db = context;
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            return await db.Customers.ToListAsync();
        }

        public async Task<Customer> GetById(int id)
        {
            return await db.Customers.FindAsync(id);
        }

        public async Task Create(Customer entity)
        {
            db.Customers.Add(entity);
            await db.SaveChangesAsync();
        }

        public async Task Update(Customer entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.Customers.Update(entity);
            await db.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var client = await db.Customers.FindAsync(id);
            if (client != null)
            {
                db.Customers.Remove(client);
                await db.SaveChangesAsync();
            }
        }
    }
}