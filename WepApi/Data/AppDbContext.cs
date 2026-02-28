using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WepApi.Helpers.EntityConfigurations;
using WepApi.Model;

namespace WepApi.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        {
            
        }
        public DbSet<Category>Categories { get; set; }

         public DbSet<Product> Products { get;  set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
