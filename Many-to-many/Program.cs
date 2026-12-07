using Many_to_many.Data;
using Many_to_many.Models;
using Microsoft.EntityFrameworkCore;

using StudentCourseDbContext db = new ();
//db.Database.EnsureDeleted();
//return;
db.Database.Migrate();

DatabaseSeeder.SeedData(db);
//CleanDatabase();
//ShowStudentsWithCourses();

//EnrollStudentInCourse(6, 5);

//DeleteStudent(4);
Console.WriteLine();
//ShowStudentsWithCourses();

//UnenrollStudentFromCourse(1, 3);
//Console.WriteLine();
//ShowStudentsWithCourses();

//EnrollStudentInCourse(3, 2);

AddCourse("C++", "C++ ....");
ShowCourses();
//ShowStudentsWithCourses();

void AddCourse(string name, string desc)
{
    var course = new Course() { Name = name, Description = desc };
    db.Courses.Add(course);
    db.SaveChanges();
}
void ShowCourses()
{
    foreach (var c in db.Courses)
    {
        Console.WriteLine($"Id {c.Id} {c.Name} {c.StartDate}");
    }
}
void ShowStudentsWithCourses()
{
    Console.WriteLine("_____ Students with Courses ____");
    var students = db.Students.Include(x => x.Courses).ToList();
    foreach (var student in students)
    {
        Console.WriteLine($"Student ID: {student.Id}, Name: {student.Name}");
        foreach (var course in student.Courses)
        {
            Console.WriteLine($"\tCourse ID: {course.Id}, Name: {course.Name}, Start Date: {course.StartDate}");
        }
    }

}

void EnrollStudentInCourse(int studentId, int courseId)
{
    var student = db.Students.Include(s=> s.Courses).FirstOrDefault(s=> s.Id == studentId);
    if(student is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    var course = db.Courses.Find(courseId);
    if (course is null)
    {
        Console.WriteLine($"Course with ID {courseId} does not exist in system");
        return;
    }
    if(student.Courses.Any(c => c.Id ==courseId))
    {
        Console.WriteLine($"Student is already enrolled in this course ({course.Name}).");
        return;
    }
    student.Courses.Add(course);
    db.SaveChanges();
    Console.WriteLine($"Student '{student.Name}' successfully enrolled in course '{course.Name}'.");
}
void UnenrollStudentFromCourse(int studentId, int courseId)
{
    var student = db.Students
        .Include(s => s.Courses)
        .FirstOrDefault(s=> s.Id == studentId);
    if (student is null)
    {
        Console.WriteLine($"Student with Id {studentId} not found");
        return;
    }
    
    var courseToRemove = student.Courses.FirstOrDefault(x => x.Id == courseId);
    if (courseToRemove is null)
    {
        Console.WriteLine($"Course ID {courseId} not found in list of student's courses");
        return;
    }
    student.Courses.Remove(courseToRemove);
    db.SaveChanges();

    Console.WriteLine($"Course '{courseToRemove.Name}' removed from student '{student.Name}'.");
}

void DeleteStudent(int studentId)
{
    var student = db.Students.Find(studentId);
    if (student is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }
    db.Students.Remove(student);
    db.SaveChanges();
    Console.WriteLine($"Student '{student.Name}' deleted successfully.");
}
void CleanDatabase()
{
    db.Students.RemoveRange(db.Students);
    db.Courses.RemoveRange(db.Courses);
    db.SaveChanges();
}

