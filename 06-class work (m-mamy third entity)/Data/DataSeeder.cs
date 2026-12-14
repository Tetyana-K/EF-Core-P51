using _06_class_work__m_mamy_third_entity_.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _06_class_work__m_mamy_third_entity_.Data
{
    internal static class DataSeeder
    {
        public static void Seed(ProjectsDbContext db)
        {
            if (db.Projects.Any() || db.Employees.Any())
            {
                return;
            }
            Project project1 = new()
            { Name = "Web platform", Description = "Social web platform..." };

            Project project2 = new()
            { Name = "School activity project", Description = "School activity..." };

            Employee employee1 = new() { Name = "Dmytro", ExperienceYears = 5 };
            Employee employee2 = new() { Name = "Olena", ExperienceYears = 4 };
            Employee employee3 = new() { Name = "Sergii", ExperienceYears = 7 };
            Employee employee4 = new() { Name = "Vadym", ExperienceYears = 10 };

            EmployeeProject empProj1 = new EmployeeProject()
            {
                Employee = employee1,
                Project = project1,
                Role = "QA"
            };
            EmployeeProject empProj2 = new EmployeeProject()
            {
                Employee = employee2,
                Project = project1,
                Role = "PM"
            };

            EmployeeProject empProj3 = new EmployeeProject()
            {
                Employee = employee3,
                Project = project1,
                Role = "Developer"
            };

            EmployeeProject empProj4 = new EmployeeProject()
            {
                Employee = employee4,
                Project = project2,
                Role = "BA"
            };
            EmployeeProject empProj5 = new EmployeeProject()
            {
                Employee = employee2,
                Project = project2,
                Role = "PM"
            };

            EmployeeProject empProj6 = new EmployeeProject()
            {
                Employee = employee3,
                Project = project2,
                Role = "Team Lead"
            };

            db.Projects.AddRange(project1, project2);
            db.Employees.AddRange(employee1, employee2);
            db.EmployeesProjects.AddRange(empProj1 , empProj2, empProj3, empProj4, empProj5, empProj6);

            db.SaveChanges();
        }
    }
}
