/*
Dapper.Plus- розширення для Dapper від Z.EntityFramework, яке додає:
    BulkInsert, BulkUpdate, BulkDelete, BulkMerge
Цілі:
    Підвищити продуктивність
    Спростити масові зміни

Що вміє Dapper Plus
BulkInsert — вставити багато рядків
BulkUpdate — оновити багато рядків
BulkDelete — видалити багато рядків
BulkMerge — вставити (якщо це нове) або оновити (якщо це старе)
 */
// dotnet add package Z.Dapper.Plus

using _01_Dapper.Modes;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using Z.Dapper.Plus;

string connectionString = @"Server=(localdb)\mssqllocaldb;Database=DapperUsers;Trusted_Connection=True;";
using var connection = new SqlConnection(connectionString);
connection.Open();

var users = new List<User>
{
    new User { Name = "Alice", Email = "alice@example.com", Password = "password1", CreatedAt = DateTime.Now, Rate = 5 },
    new User { Name = "Bob", Email = "bob@example.com", Password = "password2", CreatedAt = DateTime.Now, Rate = 4 },
    new User { Name = "Charlie", Email = "charlie@example.com", Password = "password3", CreatedAt = DateTime.Now, Rate = 3 }
};

//connection.BulkInsert(users);
PrintAllUsers(connection);

string sql = "SELECT * FROM Users WHERE Rate < @Rate";
var usersWithRateBelow4 = connection.Query<User>(sql, new { Rate = 4 });
foreach (var user in usersWithRateBelow4)
{
    user.Rate++;
}
connection.BulkUpdate(usersWithRateBelow4);
Console.WriteLine("__After BulkUpdate users with rate < 4__");
PrintAllUsers(connection);

sql = "SELECT * FROM Users WHERE Id > 10;";
var usersToDelete = connection.Query<User>(sql);
connection.BulkDelete(usersToDelete);
Console.WriteLine("__After BulkDelete users with Id > 10__");
PrintAllUsers(connection);

var usersToUpdate = connection.Query<User>("SELECT * FROM Users WHERE Id <= @Id", new { Id = 5 }).ToList();
usersToUpdate.Add(new User() {Name = "Maryna", Password = "12", Email = "maryna@example.com", Rate = 8 });
foreach (var user in usersToUpdate)
{
    user.Rate += 1;
}

connection.BulkMerge(usersToUpdate); // BulkMerge - вставляє нові записи та оновлює існуючі, якщо користувач у базі то оновиться, якщо немає то вставиться новий

PrintAllUsers(connection);

void PrintAllUsers(IDbConnection connection)
{
    string sql = "SELECT * FROM Users";
    //  Query<Users> (sql) - отримання кількох рядків рісял виконання запиту sql,
    // повертає IEnumerable<User> - колекцію об'єктів User, які відповідають рядкам таблиці Users

    var users = connection.Query<User>(sql);
    foreach (var user in users)
    {
        Console.WriteLine($"#{user.Id} -  Name: {user.Name}, Email: {user.Email}, Rate: {user.Rate}");
    }

}