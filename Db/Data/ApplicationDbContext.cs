using Db.Models;
using Microsoft.EntityFrameworkCore;

namespace Db.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<WeatherForecast> WeatherForecasts { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Explicitly configure the primary key
            modelBuilder.Entity<WeatherForecast>().HasKey(w => w.Id);
        }
    }
}