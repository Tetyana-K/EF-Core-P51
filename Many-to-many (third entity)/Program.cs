using Many_to_many__third_entity_.Data;
using Many_to_many__third_entity_.Models;
using Microsoft.EntityFrameworkCore;
Console.WriteLine("____Many to many relationship (third entity)___");

using var db = new UniversityDbContext();
//db.Database.EnsureDeleted();
db.Database.Migrate();

DataSeeder.Seed(db);
//return;

//AddProject("Event Pulse");
//AddStudent("Sergii", "CS12");
//AddStudent("Vitaliy", "CS12");
//EnrollStudentInProject(5, 3, "TeamLead");
//EnrollStudentInProject(6, 3, "Developer");
//AddStudent("Julia", "CS12");

//EnrollStudentInProject(7, 2, "Tester");
//PrintStudentsWithProjects();
//UpdateGrade(7, 2, 97);
//UpdateGrade(6, 3, 91);
//UnenrollStudentFromProject(7, 2);
PrintProjectsWithStudents();
Console.WriteLine("_______________________");
//RemoveProject(3);
//PrintProjectsWithStudents();

void PrintStudentsWithProjects()
{
    var studProjects = db.Students.Include(s => s.StudentProjects)
        .ThenInclude(sp => sp.Project)
        .ToList();

    foreach (var student in studProjects)
    {
        Console.WriteLine($"Student ID {student.Id}: {student.Name}");
        foreach (var p in student.StudentProjects)
        {
            Console.WriteLine($"\tProject ID {p.ProjectId}: {p.Project?.Title}, Grade: {p.Grade}, Role: {p.Role}");
        }
    }
}

void PrintProjectsWithStudents()
{
    var projects = db.Projects.Include(p => p.StudentProjects)
        .ThenInclude(sp => sp.Student)
        .ToList();
    foreach (var project in projects)
    {
        Console.WriteLine($"Project ID {project.Id}: {project.Title}");
        foreach (var sp in project.StudentProjects)
        {
            Console.WriteLine($"\tStudent ID {sp.StudentId}: {sp.Student?.Name}, Grade: {sp.Grade}, Role: {sp.Role}");
        }
    }
}
void AddProject(string title)
{
    var project = new Project() { Title = title };
    db.Projects.Add(project);
    db.SaveChanges();
}

void AddStudent(string name, string? group = null)
{
    var student = new Student() { Name = name, Group = group };
    db.Students.Add(student);
    db.SaveChanges();
}

void EnrollStudentInProject(int studentId, int projectId, string role)
{
    var student = db.Students.Include(s => s.StudentProjects).FirstOrDefault(s => s.Id == studentId);
    if (student is null)
    {
        Console.WriteLine($"Student with ID {studentId} not found.");
        return;
    }
    

    var project = db.Projects.Include(p => p.StudentProjects).FirstOrDefault(p => p.Id == projectId);
    if (project is null)
    {
        Console.WriteLine($"Project with ID {projectId} not found.");
        return;
    }

    var studentProject = db.StudentProjects.FirstOrDefault(sp => sp.StudentId == studentId && sp.ProjectId == projectId);

    if (studentProject is null)
    {
        studentProject = new StudentProject()
        {
            Student = student,
            Project = project
        };
        //studentProject = new StudentProject()
        //{
        //    StudentId = studentId,
        //    ProjectId = projectId,
        //    Role = role
        //};
        db.StudentProjects.Add(studentProject);
        db.SaveChanges();
    }
    else
    {
        Console.WriteLine($"Student with ID {studentId} is already enrolled in project with ID {projectId}.");
    }
}

void UpdateGrade(int studentId, int projectId, int grade)
{
 //   var studentProject = db.StudentProjects.FirstOrDefault(sp => sp.StudentId == studentId && sp.ProjectId == projectId);
    var studentProject = db.StudentProjects.Find(studentId, projectId);
    if (studentProject is null)
    {
        Console.WriteLine($"Student with ID {studentId} is not enrolled in project with ID {projectId}.");
        return;
    }
    studentProject.Grade = grade;
    db.SaveChanges();
    Console.WriteLine($"Grade updated for Student ID {studentId} in Project ID {projectId} to {grade}.");
}


void UnenrollStudentFromProject(int studentId, int projectId)
{
    var studentProject = db.StudentProjects.Find(studentId, projectId);
    if (studentProject is not null)
    {
        db.StudentProjects.Remove(studentProject);
        db.SaveChanges();
        Console.WriteLine($"Unenroll student {studentId} from project {projectId}");
    }
    else
    {
        Console.WriteLine($"Student or project doesn't exist or student {studentId} has not enrolled to project {projectId} ");
    }
}

void RemoveProject(int projectId)
{
    var project = db.Projects.Include(p => p.StudentProjects).FirstOrDefault(p => p.Id == projectId);
    if (project is not null)
    {
        db.Projects.Remove(project);
        db.SaveChanges();
        Console.WriteLine($"Project with ID {projectId} removed.");
    }
    else
    {
        Console.WriteLine($"Project with ID {projectId} not found.");
    }
}