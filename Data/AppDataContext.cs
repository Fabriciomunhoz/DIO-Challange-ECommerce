using ECommerceChallange.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerceChallange.Data
{
    public class AppDataContext : DbContext
    {
        public AppDataContext(DbContextOptions<AppDataContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }



    }
}
