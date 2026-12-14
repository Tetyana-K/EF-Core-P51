using Fluentapi_1_many_;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Fluent api - one to many");
using var db = new GroupDbContext();
db.Database.EnsureCreated();

//Group group1 = new Group()
//{ Code = "CS 11", Name = "Computer science" };

//Student student1 = new Student()
//{
//    Name = "Dmytro",
//    GroupCode = group1.Code,
//};

//Student student2 = new Student()
//{
//    Name = "Yurii",
//    GroupCode = group1.Code,
//};
//db.Students.Add(student1);
//db.Students.Add(student2);
//db.Groups.Add(group1);


//Group group2 = new Group()
//{ Code = "PE 11", Name = "Programming engineering" };

//Student student3 = new Student()
//{
//    Name = "Ann",

//};

//Student student4 = new Student()
//{
//    Name = "Vadym",

//};
//group2.Students.AddRange(student3, student4);

//db.Groups.Add(group2);


Group group3 = new()
{ Code = "DS 11", Name = "Data science" };

Student student5 = new Student()
{
    Name = "Sergii",
};

Student student6 = new Student()
{
    Name = "Abdii",

};
group3.Students.AddRange(student5, student6);

db.Groups.Add(group3);

db.SaveChanges();

ShowGroups();
void ShowGroups()
{
    foreach (var group in db.Groups.Include(g => g.Students))
    {
        Console.WriteLine($"Group - {group.Code} ({group.Name})");
        foreach (var st in group.Students)
        {
            Console.WriteLine($"\tStudent {st.Name}");
        }
    }
}