using Many_to_many__third_entity_.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Many_to_many__third_entity_.Data
{
    internal static class DataSeeder
    {
        public static void Seed(UniversityDbContext db)
        {
            if (!db.Students.Any() || !db.Projects.Any())
            {
                Student student1 = new Student()
                { Name = "Petro", Group = "DS11" };
                Student student2 = new Student()
                { Name = "Olena", Group = "CS11" };
                Student student3 = new Student()
                { Name = "Maria", Group = "QA11" };
                Student student4 = new Student()
                { Name = "Danylo", Group = "CS12" };


                Project project1 = new Project()
                {
                    Title = "Green house"
                };
                Project project2 = new Project()
                {
                    Title = "Web site"
                };

                StudentProject studentProject1 = new StudentProject()
                {
                    Student = student1,
                    Project = project1,
                    Grade = 90,
                    Role = "Team leader"
                };
                StudentProject studentProject2 = new StudentProject()
                {
                    Student = student2,
                    Project = project2,
                    Grade = 85,
                    Role = "Developer"
                };
                StudentProject studentProject3 = new StudentProject()
                {
                    Student = student3,
                    Project = project1,
                    Grade = 95,
                    Role = "Tester"
                };
                StudentProject studentProject4 = new StudentProject()
                {
                    Student = student4,
                    Project = project2,
                    Grade = 80,
                    Role = "Developer"
                };

                db.Students.AddRange(student1, student2, student3, student4);
                db.Projects.AddRange(project1, project2);
                db.StudentProjects.AddRange(studentProject1, studentProject2, studentProject3, studentProject4);
                db.SaveChanges();
            }
        }
    }
}
