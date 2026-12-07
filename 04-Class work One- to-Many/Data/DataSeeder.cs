using _04_Class_work_One__to_Many.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _04_Class_work_One__to_Many.Data
{
    internal static class DataSeeder
    {
        public static void SeedData(ProductsDbContext db)
        {
            if (!db.Categories.Any()) //якщо немає категорій, то додаємо їх у базу даних
            {
                var categories = new List<Category> // створюємо список категорій у пам'яті, які будемо додавати у базу даних
                {
                    new Category { Name = "Electronics", Description = "Electronic devices and gadgets" },
                    new Category { Name = "Clothing", Description = "Apparel and fashion items" },
                    new Category { Name = "Books", Description = "Books and literature" }
                };
                db.Categories.AddRange(categories); // додаємо список категорій у контекст бд
                db.SaveChanges(); // зберігаємо зміни у базі даних, щоб категорії були додані у таблицю Categories
            }
            if (!db.Products.Any())
            {
                var products = new List<Product>
                {
                    // db.Categories.First(c => c.Name == "Electronics").Id - отримуємо Id категорії Electronics з таблиці Categories, щоб встановити CategoryId для продукту

                    new Product { Name = "Smartphone", Price = 699.99m, Quantity = 50, CategoryId = db.Categories.First(c => c.Name == "Electronics").Id },
                    new Product { Name = "Laptop", Price = 999.99m, Quantity = 30, CategoryId = db.Categories.First(c => c.Name == "Electronics").Id },
                    new Product { Name = "T-Shirt", Price = 19.99m, Quantity = 100, CategoryId = db.Categories.First(c => c.Name == "Clothing").Id },
                    new Product { Name = "Jeans", Price = 49.99m, Quantity = 80, CategoryId = db.Categories.First(c => c.Name == "Clothing").Id },
                    new Product { Name = "Novel", Price = 14.99m, Quantity = 200, CategoryId = db.Categories.First(c => c.Name == "Books").Id }
                };
                db.Products.AddRange(products);
                db.SaveChanges();
            }
        }
    }
}
