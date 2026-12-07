using _05_class_work__many_to_many_.Models;
using System;
using System.Collections.Generic;
using System.Text;
//namespace A
//{
//    namespace B
//    {
//        class B { }
//        class B3 { }
//    }
//    namespace C
//    {
//        class C { }
//    }
//}
//namespace A.B
//{
//    class B2 { }
//}

namespace _05_class_work__many_to_many_.Data
{
    internal static class DataSeeder
    {
        public static void Seed(StudCoursesDbContext db)
        {

            if (db.Courses.Any() || db.Students.Any())
            {
                return;
            }

            Course course1 = new Course()
            { Title = "Programming - Python", Description = "Python for beginners" };

            Course course2 = new Course()
            { Title = "Databases (MSSQL)", Description = "Relation databases and SQL" };

            Course course3 = new Course()
            { Title = "Programming - C#", Description = "C# for beginners" };

            Student student1 = new Student()
            { Email = "an@email.com", Name = "Ann" };
            
            Student student2 = new Student()
            { Email = "sergii@email.com", Name = "Sergii" };
            
            Student student3 = new Student()
            { Email = "mary@email.com", Name = "Maria" };

            course1.Students.Add(student1); // реєструємо студента на курс (до навігаційної властивіості Студенти для Курсу1 додали студентів)
            course1.Students.Add(student2);

            course2.Students.Add(student1);
            course2.Students.Add(student3);

            course3.Students.Add(student1);
            course3.Students.Add(student2);
            course3.Students.Add(student3);

            db.Students.AddRange(student1, student2, student3); // додали студентів до контексту БД
            db.Courses.AddRange(course1, course2, course3); // додали курси до контексту БД

            db.SaveChanges(); // зберігаємо у БД


        }
    }
}
