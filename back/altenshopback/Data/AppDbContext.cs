using altenshopback.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace altenshopback.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();
        public DbSet<User> Users => Set<User>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
    }

}
