using _02_Migrations.Data;
using _02_Migrations.Models;
using Microsoft.EntityFrameworkCore;

using var db = new CityDbContext();
db.Database.Migrate();


//City city1 = new City()
//{
//    Name = "Kyiv",
//    Population = 2800000
//};
//db.Cities.Add(city1);
//db.SaveChanges();

//City city2 = new City()
//{
//    Name = "London",
//    Population = 9000000,
//    Country = "UK"
//};
//db.Cities.Add(city2);
//db.SaveChanges();

//Console.WriteLine("---- Cities ----");
//foreach (var city in db.Cities)
//{
//    Console.WriteLine($"#{city.Id}- {city.Name} ({city.Population ?? 0}) - {city.Country}");
//}
//db.Cities.ExecuteDelete();
//City city3 = new City()
//{
//    Name = "Berlin",
//    Population = 3500000,
//    Country = new Country()
//    {
//        Name = "Germany"
//    }
//};

//db.Cities.Add(city3);
//db.SaveChanges();

if (!db.Countries.Any() && !db.Cities.Any())
{
    Country country1 = new Country()
    { 
        Name = "Ukraine",
        Capital = new City()
        {
            Name = "Kyiv",
            Population = 2800000
        }
    };

    Country country2 = new Country()
    {
        Name = "England",
    };

    City city2 = new City()
    {
        Name = "London",
        Population = 9000000
    };
    country2.Capital = city2;

    db.Countries.Add(country1);
    db.Countries.Add(country2);

    db.SaveChanges();
}
//RemoveCountry(2, db);
//RemoveCity(5, db);

UpdateCountryName(11, "Germany Updated", db);
Console.WriteLine("\n---- Countries ----");
foreach (var country in db.Countries)
{
    Console.WriteLine($"#{country.Id}- {country.Name} -- ");
}

Console.WriteLine("\n---- Capitals ----");
foreach (var c in db.Cities)
{
    Console.WriteLine($"#{c.Id}- {c.Name, 15} ({c.Population ?? 0})");
}

Console.WriteLine("\n--- Countries with capitals ---");
foreach (var country in db.Countries.Include(x=> x.Capital))
{
    Console.WriteLine($"#{country.Id}- {country.Name} -- {country.Capital?.Name} ({country.Capital?.Population ?? 0})");
}

void UpdateCountryName(int id, string newName, CityDbContext db)
{
    var country = db.Countries.Find(id);
    if (country is null)
    {
        Console.WriteLine($">>>>> Update : country with Id '{id}' not found");
        return;
    }
    if (country.Name != newName)
    {
        country.Name = newName;
        Console.WriteLine($">>> Entry state {db.Entry(country)}");
        db.SaveChanges();
        Console.WriteLine($">>>>>>>>>> Country name is updated to {country.Name}");
    }
}

void UpdateCapitalForCountry(int countryId, City newCapital, CityDbContext db)
{
    var country = db.Countries.Include(x => x.Capital).FirstOrDefault(x => x.Id == countryId);
    if (country is null)
    {
        Console.WriteLine($">>>>> Update : country with Id '{countryId}' not found");
        return;
    }
    if (country.Capital is null)
    {
        country.Capital = newCapital;
        db.SaveChanges();
        Console.WriteLine($">>>>>>>>>> Capital for country '{country.Name}' is set to {newCapital.Name}");
    }
    else
    {
        country.Capital.Name = newCapital.Name;
        country.Capital.Population = newCapital.Population;
        db.SaveChanges();
        Console.WriteLine($">>>>>>>>>> Capital for country '{country.Name}' is updated to {newCapital.Name}");
    }
}

void RemoveCapitalForCountry(int countryId, CityDbContext db)
{
    var country = db.Countries.Include(x => x.Capital).FirstOrDefault(x => x.Id == countryId);
    if (country is null)
    {
        Console.WriteLine($">>>>> Remove Capital : country with Id '{countryId}' not found");
        return;
    }
    if (country.Capital is null)
    {
        Console.WriteLine($">>>>> Remove Capital : country '{country.Name}' has no capital to remove");
        return;
    }

    db.Cities.Remove(country.Capital);
    db.SaveChanges();
    Console.WriteLine($">>>>>>>>>> Capital for country '{country.Name}' is removed");
}

void RemoveCountry(int countryId, CityDbContext db)
{
    //var country = db.Countries.Include(x => x.Capital).FirstOrDefault(x => x.Id == countryId);
    var country = db.Countries.Find(countryId);
    if (country is null)
    {
        Console.WriteLine($">>>>> Remove Country : country with Id '{countryId}' not found");
        return;
    }
    db.Countries.Remove(country);
    db.SaveChanges();
    Console.WriteLine($">>>>>>>>>> Country '{country.Name}' is removed");
}
// коли видалиться Місто, автоматично видалиться і Країна, яка посилалася на це Місто як на столицю,
// бо по замовчуванню звязок встановило з Cascade Delete
void RemoveCity(int cityId, CityDbContext db)
{
    var city = db.Cities.Find(cityId);
    if (city is null)
    {
        Console.WriteLine($">>>>> Remove City : city with Id '{cityId}' not found");
        return;
    }
    db.Cities.Remove(city);
    db.SaveChanges();
    Console.WriteLine($">>>>>>>>>> City '{city.Name}' is removed");
}