
using _05_class_work__many_to_many_.Data;
using _05_class_work__many_to_many_.Models;
using Microsoft.EntityFrameworkCore;


Console.WriteLine("_______Many to many (Students and Courses)______");
using StudCoursesDbContext db = new StudCoursesDbContext();

//db.Database.Migrate(); // застосування міграцій до БД (поновлення БД на основі міграцій)
DataSeeder.Seed(db);
ShowCoursesWithStudents();

EnrollStudentInCourse(3, 1); // реєструємо студента #3 на курс #1
Console.WriteLine("__________________________");
ShowCoursesWithStudents();
void ShowCoursesWithStudents()
{
    Console.WriteLine("\n_____Courses with students__________");
    var courses = db.Courses.Include(c => c.Students).ToList();
    foreach (var c in courses)
    {
        Console.WriteLine($"ID: {c.Id}, Course: {c.Title}, Description: {c.Description}");
        foreach (var student in c.Students)
        {
            Console.WriteLine($"\tStudent ID: {student.Id}, Name: {student.Name}");   
        }
    }
}

void EnrollStudentInCourse(int studentId, int courseId)
{
    var student = db.Students
        .Include(s => s.Courses)
        .FirstOrDefault(s => s.Id == studentId);

    if (student is null)
    {
        Console.WriteLine($"Student with ID {studentId} not found");
        return;
    }

    var course = db.Courses.Find(courseId);
    if (course is null)
    {
        Console.WriteLine($"Course with ID {courseId} not found");
        return;
    }

    // якщо студента знайшли, курс існує, тоді збираємося  реєструвати студента на курс
    // спочатку перевіримо чи студент зареєстрований на цей курс
    var c = student.Courses.FirstOrDefault(c => c.Id == courseId);
    if (c is not null)
    {
        Console.WriteLine($"Student with ID {studentId} has enrolled in course {courseId} (earlier)");
    }
    else
    { // реєструємо студента на курс
        student.Courses.Add(course); // для знайденого студента у його нав. властивість з курсами додажмо новий курс
        db.SaveChanges();

        Console.WriteLine($"Student with ID {studentId} has enrolled in course {courseId} succesfully!");
    }

}



