using ConsoleApp2.Data;
using ConsoleApp2.Models;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("---Countries");

using var db = new CountryDbContext();
//db.Database.EnsureDeleted(); // видаляємо базу даних, якщо вона існує
//db.Database.EnsureCreated();

db.Database.Migrate(); // застосовуємо всі міграції до бази даних

if (!db.Countries.Any()) // якщо в таблиці немає жодного запису, то додаємо два записи
{
    Country country1 = new Country()
    {
        Name = "Ukraine",
        Area = 603628
    };

    Country country2 = new Country()
    {
        Name = "USA",
        Area = 9833517
    };

    db.Countries.Add(country1);
    db.Countries.Add(country2);
    db.SaveChanges();
}

//Country country3 = new Country()
//{
//    Name = "Germany",
//    Area = 357022
//};
//db.Countries.Add(country3);
//db.SaveChanges();

//Country country4 = new Country()
//{
//    Name = "France",
//    Area = 643801,
//    Continent = "Eurasia"
//};
//db.Countries.Add(country4);
//db.SaveChanges();

SetContinentForCountry("USA", "North America");

foreach (var country in db.Countries)
{
    Console.WriteLine($"{country.Id}. {country.Name} - {country.Area} km² - {country.Continent}");
}

void SetContinentForCountry(string countryName, string continent)
{
    var country = db.Countries.FirstOrDefault(c => c.Name == countryName); // шукаємо країні за назвою
    if (country != null) // якщо країна знайдена, то встановлюємо континент
    {
        country.Continent = continent;
        db.SaveChanges();
    }
}
