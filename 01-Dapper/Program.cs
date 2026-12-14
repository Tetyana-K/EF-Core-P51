using Microsoft.Data.SqlClient;
using Dapper;
using System.Data.Common;
using System.Data;
using _01_Dapper.Modes;



/*
Dapper - mini ORM, швидша порівняно з популярною EF Core. 
Dapper дозволяє писати SQL-запити до БД і мапити їх на C# класи, 
 дозволяє зв'язати .Net код і SQL.

З  мінусів -  даппер не автогенерує код і багато шаблонних запитів, таких як SELECT, INSERT, DELETE,
їх доводиться писати вручну,
але він дозволяє писати складні запити практично не жертвуючи швидкістю роботи програми.

 
 https://www.learndapper.com/

Для використання Dapper необхідно встановити NuGet пакет Dapper:
dotnet add package Dapper
dotnet add package Microsoft.Data.SqlClient


Створили попередньо базу даних Dapper_UsersDb, таблицю Users, додали кілька записів у таблицю Users.
// Таблиця Users має такі колонки: Id, Name, Email, Password
CREATE TABLE [dbo].[Users] (
    [Id]       INT            IDENTITY (1, 1) NOT NULL,
    [Name]     NVARCHAR (100) NOT NULL,
    [Email]    NVARCHAR (100) NOT NULL,
    [Password] NVARCHAR (100) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
// Додали кілька записів у таблицю Users:

Також створили модель User, яка відповідає таблиці Users у базі даних.
 */
Console.WriteLine("__________Dapper_____");
string connectionString = @"Server=(localdb)\mssqllocaldb;Database=DapperUsers;Trusted_Connection=True;";

try
{
    IDbConnection connection = new SqlConnection(connectionString);
    connection.Open();
    Console.WriteLine("Successfully connected to database");

    Console.WriteLine("\n_______Get all users");
    PrintAllUsers(connection);
    //string sql = "SELECT * FROM Users";
    //var users = connection.Query<User>(sql); // 
    //foreach (var user in users)
    //{
    //    Console.WriteLine($"#{user.Id} -  Name: {user.Name}, Email: {user.Email}");
    //}
    PrintUserById(2, connection);
    PrintUserByEmail("ann@gmail.com", connection);
    PrintFirstUserWithRateAbove(7, connection);

    //var newUser = new User
    //{
    //    Name = "Daryna",
    //    Email = "daryna@gmail.com",
    //    Password = "daria123",
    //    CreatedAt = DateTime.Now,
    //    Rate = 1
    //};
    var newUser = new User
    {
        Name = "Natalia",
        Email = "natalia@gmail.com",
        Password = "natalia123",
        CreatedAt = DateTime.Now,
        Rate = 8
    };
    AddUser(newUser, connection);
    //RemoveUserById(9, connection);
    PrintAllUsers(connection);
    Console.WriteLine($"\nThere are {GetCountOfUsers(connection)} user(s)");

    PrintUserWithDateRange(new DateTime(2026, 7, 1), DateTime.Now, connection);

    Console.WriteLine();
    GroupByRate(connection);
}
catch (DbException ex)
{
    Console.WriteLine($">>>> Error : {ex.Message}");
}

void PrintAllUsers(IDbConnection connection)
{
    string sql = "SELECT * FROM Users";
    //  Query<Users> (sql) - отримання кількох рядків рісял виконання запиту sql,
    // повертає IEnumerable<User> - колекцію об'єктів User, які відповідають рядкам таблиці Users

    var users = connection.Query<User>(sql);
    foreach (var user in users)
    {
        Console.WriteLine($"#{user.Id} -  Name: {user.Name}, Email: {user.Email}");
    }

}

void PrintUserById(int userId, IDbConnection connection)
{
    string sql = $"SELECT * FROM Users WHERE Id = {userId}";

    // QuerySingleOrDefault = Отримання одного рядка (запису)
    // виконання запиту для отримання даних з таблиці Users за Id (QuerySingleOrDefault), повертає null, якщо не знайдено жодного рядка

    var user = connection.QuerySingleOrDefault<User>(sql);
    if (user is null)
    {
        Console.WriteLine($"\nUser with ID {userId} not found");
    }
    else
    {
        Console.WriteLine($"\nUser with ID {userId} succesfully found");
        Console.WriteLine($"User name: {user.Name}, Email: {user.Email}");
    }
}

void RemoveUserById(int userId, IDbConnection connection)
{
    string sql = $"DELETE FROM Users WHERE Id = @userId";
    // Execute = Виконати запит (INSERT, UPDATE, DELETE)
    // виконання запиту для видалення користувача з таблиці Users за Id
    int result = connection.Execute(sql, new { userId });
    if (result == 1)
    {
        Console.WriteLine($"\nUser with ID {userId} succesfully removed");
    }
    else
    {
        Console.WriteLine($"\nUser with ID {userId} not found");
    }
}

void PrintFirstUserWithRateAbove(int rate, IDbConnection connection)
{
    var sql = "SELECT Name, Email,Rate FROM Users WHERE Rate > @Rate";
    var user = connection.QueryFirstOrDefault<User>(sql, new { Rate = rate });
    if (user is null)
    {
        Console.WriteLine($"\nUser with Rate {rate} not found");
    }
    else
    {
        Console.WriteLine($"\nUser with Rate > {rate} succesfully found");
        Console.WriteLine($"User name: {user.Name}, Email: {user.Email}, Rate:{user.Rate}");
    }
}
void PrintUserByEmail(string email, IDbConnection connection)
{
    //string sql = $"SELECT * FROM Users WHERE Email = '{email}'";
    // QuerySingle= Отримання одного рядка - виконання запиту для отримання даних з таблиці Users за Email (QuerySingleOrDefault),
    // генерує виняток , якщо не знайдено жодного рядка

    // краще сформувати запит з параметром, щоб уникнути SQL
    // sql injection - атаки на базу даних, коли зловмисник може вставити шкідливий SQL-код у запит через введення користувача
    string sql = "SELECT * FROM Users WHERE Email = @Email"; // @Email - параметр запиту, який буде замінений на значення змінної email під час виконання запиту


    try
    {
        //var user = connection.QuerySingle<User>(sql);
        var user = connection.QuerySingle<User>(
            sql,
            new { Email = email } // анонімний об'єкт, який передає значення параметра @Email у запит
        );
        Console.WriteLine($"\nUser with Email {email} succesfully found");
        Console.WriteLine($"User name: {user.Name}, Email: {user.Email}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"\nUser with Email {email} not found\n>>>>Error: {ex.Message}");
    }
}

int GetCountOfUsers(IDbConnection connection)
{
    string sql = "SELECT COUNT(*) FROM Users;";
    // ExecuteScalar =  для запитів, що повертають  скалярне значення;
    // виконання запиту для обчислення кількості записів у таблиці Users 
    int count = connection.ExecuteScalar<int>(sql);
    return count;
}
 void AddUser(User user, IDbConnection connection)
{
    string sql = "INSERT INTO Users(Name, Email, Password, CreatedAt, Rate) VALUES (@Name, @Email, @Password, @CreatedAt, @Rate)";
    int result= connection.Execute(sql, user);
    if (result == 1)
    {
        Console.WriteLine($"User {user.Name} added successfully");
    }
    else
    {
        Console.WriteLine($"Failed to add user {user.Name}");
    }
}

void UpdateUserRate(int userId, int newRate, IDbConnection connection)
{
    string sql = "UPDATE Users SET Rate = @NewRate WHERE Id = @Id";
    int result = connection.Execute(sql, new { Id = userId, Rate = newRate });
    if (result == 1)
    {
        Console.WriteLine($"User with ID {userId} rate updated successfully");
    }
    else
    {
        Console.WriteLine($"Failed to update user with ID {userId} rate");
    }
}
void PrintUsersWithRateAbove(int rate, IDbConnection connection)
{
    string sql = "SELECT * FROM Users WHERE Rate > @Rate";
    var users = connection.Query<User>(sql, new { Rate = rate });
    if (users is null || !users.Any())
    {
        Console.WriteLine($"\nNo users found with Rate above {rate}");
    }
    else
    {
        Console.WriteLine($"\nUsers with Rate above {rate}:");
        foreach (var user in users)
        {
            Console.WriteLine($"User name: {user.Name}, Email: {user.Email}, Rate: {user.Rate}");
        }
    }
}

void PrintUserWithDateRange(DateTime startDate, DateTime endDate, IDbConnection connection)
{
    Console.WriteLine($"\nUsers created between {startDate} and {endDate}:");
    string multiSql = "SELECT * FROM Users WHERE CreatedAt BETWEEN @StartDate AND @EndDate; SELECT COUNT(*) FROM Users WHERE CreatedAt BETWEEN @StartDate AND @EndDate";
    var parameters = new { StartDate = startDate, EndDate = endDate };
    var multiResults = connection.QueryMultiple(multiSql, parameters);
    
    var users = multiResults.Read<User>();
    foreach (var user in users)
    {
        Console.WriteLine($"User name: {user.Name}, Email: {user.Email}, CreatedAt: {user.CreatedAt}");
    }

    var count = multiResults.Read<int>();
    Console.WriteLine($"Total users in date range: {count.Single()}");

}

void GroupByRate(IDbConnection connection) 
{
    var sql = "SELECT Rate, COUNT(*) AS UserCount FROM Users GROUP BY Rate;";
    var result = connection.Query(sql);
    foreach (var r in result)
    {
        Console.WriteLine($"Rate: {r.Rate}, User Count: {r.UserCount}");
    }
}
/*
Метод	Призначення
Query<T>()	- Отримати декілька записів
QueryFirst<T>()	- Отримати перший запис
QueryFirstOrDefault<T>()	- Перший запис або значення за замовчуванням
QuerySingle<T>()	- Отримати рівно один запис
Execute()	- Виконати INSERT, UPDATE, DELETE
 * */