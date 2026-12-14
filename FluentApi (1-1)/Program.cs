using FluentApi__1_1_.Data;
using FluentApi__1_1_.Models;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello, fluent api!");
using BooksDbContext db = new BooksDbContext();
db.Database.EnsureDeleted();
db.Database.EnsureCreated();

Book book = new()
{
    Author = "T Shev",
    Title = "Title A",
    BookDetails = new BookDetails()
    {
        Year = 2020,
        Pages = 250,
        IsHardCover = true,
    }
};
db.Books.Add(book);
db.SaveChanges();

ShowBooks();

void ShowBooks()
{
    foreach (var b in db.Books.Include(b => b.BookDetails))
    {
        Console.WriteLine($"#{b.Id} - {b.Author} : {b.Title} ({b.BookDetails?.Pages} p.)");
    }
}

