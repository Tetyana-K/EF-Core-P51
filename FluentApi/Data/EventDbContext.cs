using FluentApi.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FluentApi.Data
{
    internal class EventDbContext :DbContext
    {
        public DbSet<Event> Events { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EFEventsDbP51;Trusted_Connection=True;TrustServerCertificate=True;");

            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            //modelBuilder.Entity<Event>().ToTable("MonthEvents")
            //    .HasKey(e => e.Id);

            //modelBuilder.Entity<Event>()
            //    .Property(e => e.Name)
            //    .HasMaxLength(50)
            //    .IsRequired();

            //modelBuilder.Entity<Event>()
            //    .HasIndex(e=> e.Name)
            //    .IsUnique();

            modelBuilder.Entity<Event>()
                .ToTable(t => t.HasCheckConstraint(name: "CK_Event_StartDate_LessThan_EndDate", sql: "StartTime <= EndTime"));
            modelBuilder.Entity<Event>().ToTable("Events");
            modelBuilder.Entity<Event>().HasKey(e => e.Id);
            modelBuilder.Entity<Event>().HasIndex(e => e.Name).IsUnique(true);

            modelBuilder.Entity<Event>().Property(e => e.Id).UseIdentityColumn(100,1);
            modelBuilder.Entity<Event>().Property(e => e.Name).HasColumnName("EventTitle").HasMaxLength(100);

            modelBuilder.Entity<Event>().Property(e => e.StartTime).HasDefaultValue("12/25/2026");
            modelBuilder.Entity<Event>().Property(e => e.EndTime).HasDefaultValue("12/26/2026");

            modelBuilder.Entity<Event>().Property(e => e.EventType).HasConversion<string>().HasMaxLength(20);

            modelBuilder.Entity<Event>().ToTable(
                t=> t.HasCheckConstraint(name:"CK_StartTime_LessThan_EndTime", sql: "[StartTime] <= [EndTime]"
                ));



        }
    }
}
/*
 * Fluent API (вільний/текучий API) — це стиль програмування в C#, за якого методи послідовно об'єднуються в ланцюжки. 
 * Це досягається тим, що кожен метод повертає об'єкт контексту або поточний об'єкт, 
 * завдяки чому код читається природно, як звичайне речення англійською мовою, і виглядає дуже чисто.

    Де це використовується?
    1) Entity Framework Core (EF Core): Це найпопулярніше застосування Fluent API,
    використовується для конфігурації моделей баз даних (зв'язків, обмежень, первинних ключів). 
    Конфігурація відбувається всередині методу OnModelCreating.
    
    2) Валідація (наприклад, FluentValidation): Дозволяє легко створювати правила перевірки для об'єктів.
    
    3) Побудова об'єктів ( патерн Builder): Дозволяє конфігурувати складні об'єкти крок за кроком.
  */
/*Fluent API — це спосіб сказати EF Core:
    як називається таблиця
    які поля обов’язкові
    яка максимальна довжина
    який тип колонки
    які індекси створити
    які значення за замовчуванням
    які поля не зберігати
    про те, як пов’язані сутності між собою
*/