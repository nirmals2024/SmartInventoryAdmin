using Microsoft.EntityFrameworkCore;
using SmartInventory.Admin.Models;

namespace SmartInventory.Admin.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Product> products { get; set; }
    }
}

