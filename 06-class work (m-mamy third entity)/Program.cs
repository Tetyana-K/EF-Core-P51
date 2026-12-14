using _06_class_work__m_mamy_third_entity_.Data;
using _06_class_work__m_mamy_third_entity_.Models;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("____Many to many (third entity)_____________");

using var db = new ProjectsDbContext();

DataSeeder.Seed(db);
PrintProjectsWithEmployees();

void PrintProjectsWithEmployees()
{
    var projects = db.Projects
        .Include(p => p.EmployeeProjects) // підтягуємо дані про звязки Працівників з Проєктами
        .ThenInclude(ep => ep.Employee).ToList(); // ThenInclude - дотягуємо вже із сутності Projects дані про Праціників

    foreach (var project in projects)
    {
        Console.WriteLine($"\nProject - {project.Name} ({project.Description ?? "Nodescription"})");
        foreach (var employee in project.EmployeeProjects)
        {
            Console.WriteLine($"\tEmployee name : {employee.Employee?.Name}, Role : {employee.Role} ");
        }
    }
}

