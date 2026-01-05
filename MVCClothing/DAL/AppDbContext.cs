using Microsoft.EntityFrameworkCore;
using MVCClothing.Models;

namespace MVCClothing.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> optionsBuilder) : base(optionsBuilder)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Slide> Sliders { get; set; }

    }
}
