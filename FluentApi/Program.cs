using FluentApi.Data;
using FluentApi.Models;
using Microsoft.EntityFrameworkCore;
Console.WriteLine("Hello, World!");

EventDbContext db = new EventDbContext();
db.Database.Migrate();

