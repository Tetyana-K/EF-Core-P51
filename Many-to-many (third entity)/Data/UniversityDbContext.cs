using Many_to_many__third_entity_.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Many_to_many__third_entity_.Data
{
    internal class UniversityDbContext :DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<StudentProject> StudentProjects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EF_StudentProjectDb1;Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
        }

    }
}
