using _06_class_work__Fluent_api___Product_;

Console.WriteLine("__Fluent API for One table DB_____");
using var db = new ProductsDbContext();
db.Database.EnsureCreated();
