using Microsoft.EntityFrameworkCore;

namespace ProductCrud.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<ProductCrud.Models.Products> Product { get; set; }
        public DbSet<ProductCrud.Models.Roles> Role { get; set; }
        public DbSet<ProductCrud.Models.Users> users { get; set; }
    }
}
