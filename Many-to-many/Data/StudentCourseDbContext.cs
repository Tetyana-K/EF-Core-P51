using Many_to_many.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Many_to_many.Data
{
    internal class StudentCourseDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server = (localdb)\mssqllocaldb; Database = StudentCourseDb; Trusted_Connection = True; TrustServerCertificate = True");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
