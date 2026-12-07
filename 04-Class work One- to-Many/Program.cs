using _04_Class_work_One__to_Many.Data;
using _04_Class_work_One__to_Many.Models;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("___One to Many_____________");
using var db = new ProductsDbContext();
db.Database.Migrate();

DataSeeder.SeedData(db); // заповнюємо базу даних тестовими даними, якщо їх ще немає

//AddCategory("Food", "Snacks, sweets...");

//AddProductToCategory("crips ABC", 30, 55, "Food");
AddProductToCategory("burger", 45, 30, "Food");

ShowCategories();
ShowCategoriesWithProducts();
ShowProductsWithCategories();




void AddCategory(string categoryName, string descCategory)
{
    Category category = new Category() { Name = categoryName, Description = descCategory };
    //Category category = new Category() {  Description = descCategory }; // Name required, забули залдати, тому помилка компіляції

    db.Categories.Add(category); // додали нову категорію у контекст БД
    db.SaveChanges();
}

void AddProductToCategory(string productName, decimal price, int quantity, string categoryName)
{
    var category = db.Categories.FirstOrDefault(c => c.Name.Contains(categoryName)); // шукаємо категорію за назвою
    if (category is null)
    {
        Console.WriteLine($"Adding product to category : not found category {categoryName}");
        return;
    }
    Product product = new()
    {
        Name = productName,
        Price = price,
        Quantity = quantity,
       // CategoryId = category.Id, // налаштували для товару категорію через CategoryId
        Category = category // можна виконати те саме (товар включити у категорію) через навігаційну властивістт
    };
    db.Products.Add(product);
    db.SaveChanges();
}
void ShowCategories()
{
    Console.WriteLine("\n______Categories____________________");
    foreach (var category in db.Categories)
    {
        Console.WriteLine($"ID: {category.Id}, CategoryName: {category.Name}, Description: {category.Description}");
    }
}

void ShowCategoriesWithProducts()
{
    
    Console.WriteLine("\n______Categories with products___________________");
    foreach (var category in db.Categories.Include(c => c.Products))
    {
        Console.WriteLine($"ID: {category.Id}, CategoryName: {category.Name}");
        foreach (var product in category.Products)
        {
            Console.WriteLine($"\tID: {product.Id}, Name: {product.Name}, Price: {product.Price}, Quantity: {product.Quantity}");
        }
    }
}

void ShowProductsWithCategories()
{
    Console.WriteLine("\n______Products with categories__________");
    foreach (var product in db.Products.Include(p => p.Category))
    {
        Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price}, Quantity: {product.Quantity}," +
            $" Category : {product.Category?.Name}");
    }
}


