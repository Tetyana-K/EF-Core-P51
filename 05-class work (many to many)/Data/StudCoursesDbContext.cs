using _05_class_work__many_to_many_.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace _05_class_work__many_to_many_.Data
{
    internal class StudCoursesDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EFStudentCoursesP51;Trusted_Connection=True;");

            //base.OnConfiguring(optionsBuilder);
        }

    }
}
