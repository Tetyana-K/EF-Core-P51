using _01_Intro.Data;
using _01_Intro.Models;
using Microsoft.EntityFrameworkCore.Storage;
Console.WriteLine("EF Core Introduction");


using var db = new CarDbContext(); // створення екземпляру контектсу БД

db.Database.EnsureDeleted(); // видалення бази даних, якщо вона існує (для чистого старту при кожному запуску програми)
db.Database.EnsureCreated(); // створення бази даних, якщо вона ще не існує

Car car1 = new()
{
    Brand = "Audi",
    Year = 2024,
    Color = "Dark blue"
};

Car car2 = new()
{
    Brand = "Mercedes",
    Year = 2022,
    Color = "Navi"
};

Car car3 = new()
{
    Brand = "Toyota",
    Year = 2020,
    Color = "Gray"
};


db.Cars.Add(car1);// додавання нового авто до контексту бази даних, !!! але зміни ще не збережені в базі даних

db.Cars.AddRange(car2, car3); // додавання кількох авто до контексту бази даних,  але зміни ще не збережені в базі даних

db.SaveChanges(); // збереження змін у базі даних


Car car4 = new()
{
    Brand = "Honda",
    Year = 2021,
    Color = "Red"
};

AddCar(car4, db);


Car car5 = new Car()
{
    Brand = "BMW",
    Year = 2023,
    Color = "Black"
};

db.Cars.Add(car5);
db.SaveChanges(); // збереження змін у базі даних

foreach (var c in db.Cars)
{
    Console.WriteLine($"{c.Brand,10} {c.Year,7} {c.Color,10}");
}


car1.Color = "Orange";
db.SaveChanges(); // збереження змін у базі даних

UpdateCarYear("Audi", 2019, db);
ShowAllCars(db);
Console.WriteLine();

//db.Cars.Remove(car4); // видалення авто з контексту бази даних, але зміни ще не збережені в базі даних
//db.SaveChanges(); // збереження змін у базі даних

DeleteCar("Audi", db);
DeleteCarById(10, db);

DeleteCarById(2, db);

ShowAllCars(db);

void AddCar(Car car, CarDbContext db)
{
    db.Cars.Add(car); // додаємо авто до контексту бази даних, але зміни ще не збережені в базі даних
    db.SaveChanges(); // збереження змін у базі даних
}

void ShowAllCars(CarDbContext db)
{
    var cars = db.Cars.ToList(); // виконання SQL-запиту до бази і завантаження результату в пам'ять, актулізація даних з бази даних, отримання всіх записів з таблиці Cars і перетворення їх у список об`єктів Car

    //db.Cars -  опис запиту
    // db.Cars.ToList() - виконання запиту і отримання результату у вигляді списку об'єктів Car
    //дані завантажені в пам'ять
    //SQL запит виконався
    //тепер це звичайний List

    if (cars.Count == 0)
    {
        Console.WriteLine("Cars' list is empty");
        return;
    }
    foreach (var c in db.Cars)
    {
        Console.WriteLine($"{c.Brand,10} {c.Year,7} {c.Color,10}");
    }
}

void UpdateCarYear(string brand, int newYear, CarDbContext db)
{
    Car? car = db.Cars.FirstOrDefault(x => x.Brand == brand);

    if (car is null)
    {
        Console.WriteLine($">>>>> Update : car '{brand}' not found");
        return;
    }
    if (car.Year != newYear)
    {
        // зміна year у об'єкті авто, який відстежується контекстом бази даних
        // EF Core розпізнає цю зміну і позначить цей об'єкт як змінений (Modified)
        car.Year = newYear;
        //var state = db.Entry(car).State;
        //Console.WriteLine($">>>>>> TEST state of car:  {state}");
        db.SaveChanges();
        Console.WriteLine($">>>>>>>>>> Year is updated to {car.Year}");
    }
}

void DeleteCarById(int id, CarDbContext db)
{
    var car = db.Cars.Find(id); // пошук авто за первинним ключем (Id) у контексті бази даних
    if (car is null)
    {
        Console.WriteLine($">>>>>>>> Delete by Id : car with Id '{id}' not found");
        return;
    }
    db.Cars.Remove(car); // видалення авто з контексту бази даних, але зміни ще не збережені в базі даних
    //Console.WriteLine($">>>>>>>>>> TEST state of car:  {db.Entry(car).State}");
    db.SaveChanges(); // зміни збереженя
    Console.WriteLine($">>>>>>>>>> Car with Id '{id}' is deleted");
    //Console.WriteLine($">>>>>>>>>> TEST state of car:  {db.Entry(car).State}");
}

void DeleteCar(string brand, CarDbContext db)
{
    var car = db.Cars.FirstOrDefault(x => x.Brand == brand);
    if (car is null)
    {
        Console.WriteLine($">>>>>>>> Delete : car '{brand}' not found");
        return;
    }

    db.Cars.Remove(car); // видалення авто з контексту бази даних, але зміни ще не збережені в базі даних
    //Console.WriteLine($">>>>>>>>>> TEST state of car:  {db.Entry(car).State}");

    db.SaveChanges(); // зміни збереженя
    Console.WriteLine($">>>>>>>>>> Car '{brand}' is deleted");
    //Console.WriteLine($">>>>>>>>>> TEST state of car:  {db.Entry(car).State}");
}

;
