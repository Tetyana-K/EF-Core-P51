using EF_Core_P51.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_P51.Data
{
    //DbContext = сесія з базою, яка дозволяє виконувати операції з базою даних, такі як створення, читання, оновлення та видалення даних.
    //Він також відповідає за відстеження змін у сутностях та керування транзакціями.

    //Клас контексту бази даних зазвичай успадковується від DbContext і містить властивості DbSet для кожної сутності,
    //яку  хочемо зберігати в базі даних.

    //DbSet = таблиця, яка дозволяє виконувати операції з даними для конкретної сутності.
    //Вона надає методи для додавання, видалення та оновлення записів у базі даних, а також для виконання запитів до цієї таблиці.
    //Кожна властивість DbSet у класі контексту бази даних відповідає певній сутності, яку ми хочемо зберігати в базі даних.

    // клас контексту бази даних для роботи з сутністю Car
    public class CarDbContext : DbContext   
    {
        public DbSet<Car> Cars { get; set; } // властивість для роботи з списком машин

        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // налаштування підключення до бази даних
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EFCarDbP51;Trusted_Connection=True;");
            .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)//; // Логування SQL-запитів у консоль
            //                     .EnableSensitiveDataLogging();// Дозволяє логувати чутливі дані (наприклад, значення параметрів) у SQL-запитах
        }
    }
}
