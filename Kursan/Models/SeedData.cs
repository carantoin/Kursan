using Microsoft.EntityFrameworkCore;

namespace Kursan.Models
{
    public static class SeedData
    {
        public static void SeedDatabase(AppDbContext context)
        {
            context.Database.EnsureCreated();
            if (!context.Person.Any())
            {
                Person user = new Person { Email = "admin@gmail.com", Password = "1234" };
                user.Password = AuthOptions.GetHash(user.Password);
                context.Person.Add(user);
                context.SaveChanges();
            }
        }
    }
}