using Microsoft.EntityFrameworkCore;
using One_To_Many.Data;
using One_To_Many.Models;

Console.WriteLine("-----One to Many-----");
ShopContext db = new ShopContext();
db.Database.Migrate(); // застосовуємо всі міграції до бази даних
DbSeeder();

//AddCategory("Fruits"); // спробуємо додати категорію з назвою, яка вже існує, щоб перевірити унікальний індекс
//ClearDatabase();

//AddProductToCategory("Fruits", "Grapes", 75);
AddProductToCategory2("Fruits", "Apricot", 140);

//RemoveCategory("Vegetables"); // видаляємо категорію "Vegetables" ( якщо вставновлено onDelete: ReferentialAction.Cascade, то разом з усіма продуктами, які до неї належать)

ShowCategoriesWithProducts();
//ShowProducts();

//UpdateProductPriceForCategory("Fruits", 1.1m); // збільшуємо ціну всіх продуктів категорії "Fruits" на 10%
//ShowProducts();

ShowFirst3CheapestProductForCategory("Fruits");
void ShowProducts()
{
    var products = db.Products.Include(p => p.Category).ToList();
    Console.WriteLine("\nProducts:");
    foreach (var p in products)
    {
        Console.WriteLine($"Product: {p.Name}, Price: {p.Price}, Category: {p.Category?.Name}, {p.TotalPrice}");
    }
}
void ShowCategoriesWithProducts()
{
    var categories = db.Categories.Include(c => c.Products).ToList();
    Console.WriteLine("\nCategories with Products:");
    foreach (var c in categories)
    {
        Console.WriteLine($"Category: {c.Name}");
        foreach (var product in c.Products)
        {
            Console.WriteLine($"\tProduct: {product.Name}, Price: {product.Price}");
        }
    }
}

void ClearDatabase()
{
    db.Products.ExecuteDelete();
    db.Categories.ExecuteDelete();
}
void DbSeeder()
{
    if (db.Categories.Any() || db.Products.Any())
    {
        return;
    }

    Category category1 = new Category()
    {
        Name = "Fruits",
        Products = new List<Product>()
        {
            new Product() { Name = "Apple", Price = 35 },
            new Product() { Name = "Banana", Price = 61.5m },
            new Product() { Name = "Orange", Price = 57 }
        }
    };

    Category category2 = new Category()
    {
        Name = "Vegetables",
        Products = new List<Product>()
        {
            new Product() { Name = "Potato", Price =17 },
            new Product() { Name = "Tomato", Price = 90 },
            new Product() { Name = "Cucumber", Price = 110 }
        }
    };

    db.Categories.AddRange(category1, category2);
    db.SaveChanges();

}

void AddCategory(string name)
{
    Category category = new Category { Name = name };
    try
    {
        db.Categories.Add(category);
        db.SaveChanges();
    }
    catch (DbUpdateException ex)
    {
        Console.WriteLine($"Error adding category '{name}': {ex.Message}\n{ex.InnerException?.Message}");
        db.Entry(category).State = EntityState.Detached;
    }
}

void AddProductToCategory(string categoryName, string productName, decimal price)
{
    var category = db.Categories.FirstOrDefault(c => c.Name == categoryName);
    if (category != null)
    {
        var product = new Product 
        {
            Name = productName, 
            Price = price, 
            CategoryId = category.Id // встановлюємо зовнішній ключ для зв'язку з категорією
        };
        db.Products.Add(product);
        db.SaveChanges();
    }
    else
    {
        Console.WriteLine($"Category '{categoryName}' not found.");
    }
}

void AddProductToCategory2(string categoryName, string productName, decimal price)
{
    var category = db.Categories.FirstOrDefault(c => c.Name == categoryName);
    if (category != null)
    {
        var product = new Product
        {
            Name = productName,
            Price = price,
  
        };
        category.Products.Add(product); // додаємо продукт до навігаційної властивості категорії
        db.SaveChanges();
    }
    else
    {
        Console.WriteLine($"Category '{categoryName}' not found.");
    }
}

void RemoveCategory(string categoryName)
{
    var category = db.Categories.Include(c => c.Products).FirstOrDefault(c => c.Name == categoryName);
    if (category != null)
    {
        db.Categories.Remove(category);
        db.SaveChanges();
    }
    else
    {
        Console.WriteLine($"Category '{categoryName}' not found.");
    }
}

void UpdateProductPriceForCategory(string categoryName, decimal coef)
{
    var category = db.Categories.Include(c => c.Products)
        .FirstOrDefault(c => c.Name == categoryName);
    if (category != null)
    {
        foreach (var product in category.Products)
        {
            product.Price = product.Price * coef;
        }
        db.SaveChanges();
    }
    else
    {
        Console.WriteLine($"Category '{categoryName}' not found.");
    }
}

void ShowFirst3CheapestProductForCategory(string categoryName)
{
    var category = db.Categories.Include(c => c.Products)
        .FirstOrDefault(c => c.Name == categoryName);
    if (category != null)
    {
        var cheapestProducts = category.Products.OrderBy(p => p.Price).Take(3);
        if (cheapestProducts.Any())
        {
            Console.WriteLine($"Cheapest products in category '{categoryName}':");
            foreach (var product in cheapestProducts)
            {
                Console.WriteLine($"  {product.Name}, Price: {product.Price}");
            }
        }
        else
        {
            Console.WriteLine($"No products found in category '{categoryName}'.");
        }
    }
    else
    {
        Console.WriteLine($"Category '{categoryName}' not found.");
    }
}