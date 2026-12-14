using FluentApi.Data;
using FluentApi.Models;
using Microsoft.EntityFrameworkCore;
Console.WriteLine("Hello, World!");

EventDbContext db = new EventDbContext();
db.Database.Migrate();

Event event1 = new()
{ Name = "It hakaton", Description = "....", IsCanceled = false, StartTime = new DateTime(2027, 1, 15, 9, 30, 0) };

try
{
    db.Events.Add(event1);
    db.SaveChanges();
}
catch (DbUpdateException ex)
{
    Console.WriteLine($"Error : {ex.Message} - {ex.InnerException?.Message}");
    db.Entry(event1).State = EntityState.Detached;
}

Event event2 = new()
{
    Name = "Open day 2",
    Description = "..open day..",
    StartTime = new DateTime(2027, 1, 10, 9, 30, 0),
    EndTime = new DateTime(2027, 1, 10, 13, 30, 0)
};
db.Events.Add(event2);
db.SaveChanges();

ShowEvents();


void ShowEvents()
{
    foreach (var e in db.Events)
        Console.WriteLine($"# {e.Id} - {e.Name} [{e.EventType}] Start: {e.StartTime} End: {e.EndTime}");
}


