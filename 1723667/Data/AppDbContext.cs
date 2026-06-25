using _1723667.Models;
using _1723667.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace _1723667.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Major> Majors { get; set; }
        public DbSet<StudentDetails> StudentDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. One-to-One Relationship (Student <-> StudentDetails)
            modelBuilder.Entity<Student>()
                .HasOne(s => s.StudentDetails)
                .WithOne(sd => sd.Student)
                .HasForeignKey<StudentDetails>(sd => sd.StudentId);

            // 2. Self-Referencing Relationship (Mentor <-> Mentees)
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Mentor)
                .WithMany(m => m.Mentees)
                .HasForeignKey(s => s.MentorId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. Many-to-Many Relationship Bridge Table Naming
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Students)
                .UsingEntity(j => j.ToTable("CourseStudent"));
        }
    }
}