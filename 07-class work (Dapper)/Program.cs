using _07_class_work__Dapper_.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
Console.WriteLine("_____Dapper____");

string connectionString = @"Server=(localdb)\mssqllocaldb;Database=Dapper_Users_P51;Trusted_Connection=True;";

try
{
    using IDbConnection connection = new SqlConnection(connectionString); // створюємо об'єкт підключення до бази даних
    connection.Open();
    Console.WriteLine("Connection opened successfully!");

    PrintAllUsers(connection);
    PrintUserById(2, connection);

    Console.WriteLine($"Total users: {GetCountOfUser(connection)}");

    RemoveUserById(1, connection);
    Console.WriteLine("_____After delete user with ID = 1");
    PrintAllUsers(connection);


    UpdateRateById(2, 9, connection);
    PrintUserById(2, connection);

    User newUser = new()
    {
        Name = "Dmytro",
        Email = "d@gmail.com",
        Password = "123d",
        Rate = 9,
        CreatedAt = new DateTime(2026, 1, 2)
    };
    AddUser(newUser, connection);
    PrintAllUsers(connection);

}
catch (DbException ex)
{
    Console.WriteLine($"Database error: {ex.Message}");
}

void PrintUserById(int userId, IDbConnection connection)
{
    string sql = "SELECT * FROM Users WHERE Id = @Id"; // SQL-запит для отримання користувача за його Id, @Id - параметр, який буде замінений на значення userId
    var user = connection.QueryFirstOrDefault<User>(sql, new { Id = userId }); // QueryFirstOrDefault<T> - метод Dapper, який виконує SQL-запит і повертає ОДИН ОБ'ЄКТ типу User або null, якщо користувача не знайдено
    if (user != null)
    {
        Console.WriteLine("______User found:");
        Console.WriteLine($"#{user.Id} - Name: {user.Name}, Email: {user.Email}, Rate: {user.Rate}, DateAt : {user.CreatedAt}");
    }
    else
    {
        Console.WriteLine($"User with ID {userId} not found.");
    }
}

int GetCountOfUser(IDbConnection connection)
{
    string sql = "SELECT COUNT(*) FROM Users"; // SQL-запит для отримання кількості користувачів у таблиці Users
    int count = connection.ExecuteScalar<int>(sql); // ExecuteScalar<T> - метод Dapper, який виконує SQL-запит і повертає одне значення типу T (у даному випадку int)
    return count; 
    // return connection.QueryFirstOrDefault<int>(sql);
}

void PrintAllUsers(IDbConnection connection)
{
    string sql = "SELECT * FROM Users"; // SQL-запит для отримання всіх користувачів з таблиці Users
    var users = connection.Query<User>(sql); // Query<T> - метод Dapper, який виконує SQL-запит і повертає КОЛЕКЦІЮ ОБ'ЄКТІВ типу User
    foreach (var user in users)
    {
        Console.WriteLine($"#{user.Id} - Name: {user.Name}, Email: {user.Email}, Rate: {user.Rate}, DateAt : {user.CreatedAt}");
    }
}

void RemoveUserById(int userId, IDbConnection connection)
{
    string sql = "DELETE FROM Users WHERE Id = @Id"; // SQL-запит для видалення користувача за його Id
    int rowsAffected = connection.Execute(sql, new { Id = userId }); // Execute - метод Dapper, який виконує SQL-запит і повертає кількість рядків, які були змінені (у даному випадку видалені)
    if (rowsAffected > 0)
    {
        Console.WriteLine($"User with ID {userId} removed successfully.");
    }
    else
    {
        Console.WriteLine($"User with ID {userId} not found.");
    }
}

void UpdateRateById(int userId, int newRate, IDbConnection connection)
{
    string sql = "UPDATE Users SET Rate = @Rate WHERE Id = @Id"; // два параметри у запиту @Rate, @Id
    int rowsAffected = connection.Execute(sql, new { Rate = newRate, @Id = userId });
    if (rowsAffected > 0)
    {
        Console.WriteLine($"User with ID {userId} updated successfully.");
    }
    else
    {
        Console.WriteLine($"User with ID {userId} not found.");
    }
}
void AddUser(User newUser, IDbConnection connection)
{
    string sql = "INSERT INTO Users VALUES (@Name, @Email, @Password, @CreatedAt,@Rate)";
    int rowsAffected = connection.Execute(sql, newUser);
    if (rowsAffected > 0)
    {
        Console.WriteLine($"User created (added) successfully.");
    }
    else
    {
        Console.WriteLine($"Failed add user");
    }
}