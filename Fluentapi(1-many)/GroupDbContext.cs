using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fluentapi_1_many_
{
    internal class GroupDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EF_GroupsFluentApi;Trusted_Connection=True;");


        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Group>().HasKey(e => e.Code);

            //modelBuilder.Entity<Group>().HasMany(e => e.Students)
            //    .WithOne(e => e.Group)
            //    .HasForeignKey(e => e.GroupCode);


            modelBuilder.Entity<Student>().HasOne(e => e.Group) // студент має одну групу (Group)
                .WithMany(e => e.Students)  // група (Group) може мати багато студентів (Students)
                .HasForeignKey(e => e.GroupCode); // зовнішній ключ (Foreign Key) у таблиці студентів (Students), який вказує на групу (Group)
        }
    }
}
