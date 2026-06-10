using Microsoft.EntityFrameworkCore;
using Web_API.Models;

namespace Web_API.Data
{
   
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

            public DbSet<Product> Products { get; set; }
        }
}

