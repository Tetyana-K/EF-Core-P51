using _03_Class_work__Person_Passport_.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace _03_Class_work__Person_Passport_.Data
{
    internal class PersonDbContext :DbContext
    { 
        public DbSet<Person> People { get; set; } // властивість DbSet для зберігання колекції об'єктів Person
        public DbSet<Passport> Passports { get; set; } // властивість DbSet для зберігання колекції об'єктів
                                                       // 
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EFPeopleDbP51;Trusted_Connection=True;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
