using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using One_To_Many.Models;
namespace One_To_Many.Data
{
    internal class ShopContext :DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EFShopDb_P51;Trusted_Connection=True;");
        }
    }
}
