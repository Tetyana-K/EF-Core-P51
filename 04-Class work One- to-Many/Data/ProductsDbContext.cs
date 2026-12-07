using _04_Class_work_One__to_Many.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace _04_Class_work_One__to_Many.Data
{
    internal class ProductsDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EFProductsDbP51;Trusted_Connection=True;");

            base.OnConfiguring(optionsBuilder);
        }
    }
}
