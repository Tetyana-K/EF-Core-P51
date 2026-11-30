using _02_Migrations.Models;
using Microsoft.EntityFrameworkCore;

namespace _02_Migrations.Data
{
    internal class CityDbContext : DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<Country> Countries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EFCityDb;Trusted_Connection=true;");
            optionsBuilder.UseSqlServer("Server=DESKTOP-TPR3U0H;Database=EFCityDb;Trusted_Connection=true;TrustServerCertificate=true;");
        }
    }
}
