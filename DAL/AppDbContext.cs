using Microsoft.EntityFrameworkCore;
using MVC_SIXTEEN_CLOTHING.Models;

namespace MVC_SIXTEEN_CLOTHING.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
    }
}
