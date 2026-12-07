using Many_to_many.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Many_to_many.Data
{
    internal static class DatabaseSeeder
    {
        public static void SeedData(StudentCourseDbContext db)
        { 
            if(db.Courses.Any() || db.Students.Any())
            {
                return;
            }

            Student student1 = new Student { Name = "Maria M." };
            Student student2 = new Student { Name = "Petro P." };
            Student student3 = new () { Name = "Ivan I." };

            Course course1 = new Course() { 
                Name = "C# Basics",
                Description = "Introduction to C# programming",
                StartDate = new DateOnly(2026, 12, 10),
                EndDate = new DateOnly(2027, 2, 10),
            };
            var course2 = new Course
            {
                Name = "Intro to Web Development",
                Description = "Front-end  technologies: HTML, CSS",
                StartDate = new DateOnly (2027, 2, 1),
                EndDate = new DateOnly (2027, 4, 28)
            };
            var course3 = new Course
            {
                Name = "Databases and SQL",
                Description = "Relational databases, SQL queries",
                StartDate = new DateOnly(2027, 3, 1),
                EndDate = new DateOnly(2027, 5, 30)
            };
            student1.Courses.Add(course1);
            student1.Courses.Add(course2);
            student1.Courses.Add(course3);

            student2.Courses.Add(course1);
            student2.Courses.Add(course2);
            student2.Courses.Add(course3);

            student3.Courses.Add(course1);
            student3.Courses.Add(course3);

            db.Students.AddRange(student1, student2, student3);
            db.Courses.AddRange(course1, course2, course3);

            db.SaveChanges();

        }
    }
}
