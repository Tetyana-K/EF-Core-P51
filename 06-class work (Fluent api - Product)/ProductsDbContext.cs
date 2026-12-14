using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace _06_class_work__Fluent_api___Product_
{
    internal class ProductsDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EF_Products_FApi_P51;Trusted_Connection=True;");

        }
        // Fluent Api  у EF Core - для налаштування таблиці (ключі, тип та назву колонки, унікальність, зв'язки)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().ToTable("SuperProducts"); // налаштували назву таблиці
            modelBuilder.Entity<Product>().HasKey(e => e.Id); // налаштували первинний ключ

            modelBuilder.Entity<Product>().Property(e => e.Name)
                .HasColumnName("Title")
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Product>().HasIndex(e => e.Name).IsUnique(); // так налаштовуємо унікальність поля (Name - Title) у таблиці

            modelBuilder.Entity<Product>()
                .ToTable(t=>t.HasCheckConstraint(name: "CK_Quantity_IsNotNegative", sql: "[Quantity] >=0"));

            modelBuilder.Entity<Product>().Property(p => p.Price).HasDefaultValue(1);
            modelBuilder.Entity<Product>().Property(p => p.CreatedDate).HasDefaultValueSql("GETUTCDATE()");

            //base.OnModelCreating(modelBuilder);
        }
    }
}
