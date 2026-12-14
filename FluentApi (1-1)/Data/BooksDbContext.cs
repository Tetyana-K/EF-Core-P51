using FluentApi__1_1_.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FluentApi__1_1_.Data
{
    internal class BooksDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<BookDetails> BooksDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EFBooksFluentApi;Trusted_Connection=True;");

            //base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().ToTable("LibraryBooks")
                .HasKey(e => e.Id);

            modelBuilder.Entity<BookDetails>().ToTable("LibraryBooksDetails")
                .HasKey(e => e.BookId);

            //modelBuilder.Entity<BookDetails>().HasOne(e => e.Book)
            //    .WithOne(e => e.BookDetails)
            //    .HasForeignKey<BookDetails>(e => e.BookId);


            modelBuilder.Entity<Book>().HasOne(e => e.BookDetails)
                .WithOne(e => e.Book)
                .HasForeignKey<BookDetails>(e => e.BookId);
                //.OnDelete(DeleteBehavior.Restrict);
            //base.OnModelCreating(modelBuilder);
        }
    }
}
