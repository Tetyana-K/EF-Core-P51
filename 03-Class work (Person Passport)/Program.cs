using _03_Class_work__Person_Passport_.Data;
using _03_Class_work__Person_Passport_.Models;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("____One to One____");
PersonDbContext db = new PersonDbContext();
//db.Database.Migrate(); // застосовуємо всі міграції до бази даних
//db.Database.EnsureDeleted(); // видаляємо базу даних, якщо вона існує
db.Database.EnsureCreated(); // створюємо базу даних, якщо вона ще не існує

Person person1 = new Person()
{
    FisrtName = "Maria",
    Lastname = "Petrinenko",
    BirthDate = new DateOnly(2004, 7, 11),
    Passport = new Passport() // створюємо об'єкт Passport та прив'язуємо його до властивості Passport особи (Person)
    {
        SerialNumber = "AB123456",
        IssueDate = new DateOnly(2020, 1, 1),
        ExpireDate = new DateOnly(2030, 1, 1)
    }

};

Person person2= new Person()
{
    FisrtName = "Igor",
    Lastname = "Smilan",
    BirthDate = new DateOnly(2001, 12, 30),
    Passport = new Passport() // створюємо об'єкт Passport та прив'язуємо його до властивості Passport особи (Person)
    {
        SerialNumber = "CD12456",
        IssueDate = new DateOnly(2022, 10, 1),
        ExpireDate = new DateOnly(2032, 10, 2)
    }

};

//db.People.Add(person1);
//db.People.Add(person2);
//db.People.AddRange(person1, person2); // додаємо об'єкти person1 та person2 до колекції People бази даних

//db.SaveChanges();// зберігаємо зміни в базі даних

//ShowPeople();
ShowPeopleWithPasposrt();

Console.WriteLine("Deleting person with ID 1...");
RemovePerson(1); // видаляємо особу з Id = 1 (Maria) разом з її паспортом (якщо встановлено onDelete: ReferentialAction.Cascade, то разом з особою видаляється і паспорт)

ShowPeople();
ShowPassports();
void ShowPeople()
{
    var people = db.People.ToList(); // ToList() - метод розширення, який виконує !!! запит до бази даних та повертає результати у вигляді списку (List<Person>)
    Console.WriteLine("\n_______People:");
    foreach(var p in people)
    {
        Console.WriteLine($"Person: {p.FisrtName} {p.Lastname}, BirthDate: {p.BirthDate}");
    }
}

void ShowPassports()
{
    foreach (var p in db.Passports)
    {
        Console.WriteLine($"Passport: {p.SerialNumber}, IssueDate: {p.IssueDate}, ExpireDate: {p.ExpireDate}");
    }
}

void ShowPeopleWithPasposrt()
{
    var people = db.People.Include(p => p.Passport); // Include(p => p.Passport) - метод розширення, який виконує !!! запит до бази даних та включає навігаційну властивість Passport для кожної особи (Person)
    Console.WriteLine("\n_______People with passports:");
    foreach (var p in people)
    {
        // p.Passport?.SerialNumber - використання оператора "?" для перевірки на null, щоб уникнути помилки NullReferenceException, якщо Passport є null
        Console.WriteLine($"Person: {p.FisrtName} {p.Lastname}, BirthDate: {p.BirthDate}, Passport SerialNumber: {p.Passport?.SerialNumber}"); // тягнемо серійний номер паспорта через НАВІГАЦІЙНУ властивість Passport
    }
}
void RemovePerson(int personId)
{
    var person = db.People.Find(personId); // Find() - метод, який шукає об'єкт Person за його ПЕРВИННИМ ключем (Id) 
    //var person = db.People.FirstOrDefault(p => p.Id == personId); 
    if (person == null) // якщо не знайшли то повідомлення на екран і вихід з функції
    {
        Console.WriteLine($"Person with ID {personId} not found.");
        return;
    }
   
    db.People.Remove(person); // видаляємо об'єкт Person з бази даних (якщо встановлено onDelete: ReferentialAction.Cascade, то разом з особою видаляється і паспорт)
    db.SaveChanges(); // зберігаємо зміни в базі даних
}

// написати функцію, яка за id персони поновлює дату дії паспорту (ExpireDate) на 2 роки вперед
// написати функцію, яка за серійним номером паспорту показує інформацію про персону (якщо така є) 
