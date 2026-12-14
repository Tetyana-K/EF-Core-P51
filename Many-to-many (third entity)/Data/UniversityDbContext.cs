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
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EF_StudentProjectDb2;Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<StudentProject>()
                .HasKey(sp => new { sp.StudentId, sp.ProjectId }); // встановлюємо складений первинний ключ для таблиці StudentProject, який складається з двох полів: StudentId та ProjectId

            modelBuilder.Entity<StudentProject>()
                .HasOne(sp => sp.Student) // встановлюємо зв'язок між таблицею StudentProject та таблицею Student
                .WithMany(s => s.StudentProjects) // один студент може мати багато записів у таблиці StudentProject
                .HasForeignKey(sp => sp.StudentId); // зовнішній ключ у таблиці StudentProject, який вказує на студента

            modelBuilder.Entity<StudentProject>()
                .HasOne(sp => sp.Project) // встановлюємо зв'язок між таблицею StudentProject та таблицею Project
                .WithMany(p => p.StudentProjects) // один проект може мати багато записів у таблиці StudentProject
                .HasForeignKey(sp => sp.ProjectId); // зовнішній ключ у таблиці StudentProject, який вказує на проект
        }

    }
}
