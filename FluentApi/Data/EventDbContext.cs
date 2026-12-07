using FluentApi.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FluentApi.Data
{
    internal class EventDbContext :DbContext
    {
        public DbSet<Event> Events { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EFEventsDbP51;Trusted_Connection=True;TrustServerCertificate=True;");

            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Event>().ToTable("MonthEvents")
                .HasKey(e => e.Id);

            modelBuilder.Entity<Event>()
                .Property(e => e.Name)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Event>()
                .HasIndex(e=> e.Name)
                .IsUnique();

            modelBuilder.Entity<Event>()
                .ToTable(t => t.HasCheckConstraint(name: "CK_Event_StartDate_LessThan_EndDate", sql:"StartTime <= EndTime"));
                

        }
    }
}
