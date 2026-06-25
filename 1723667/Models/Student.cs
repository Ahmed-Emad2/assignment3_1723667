using _1723667.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _1723667.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Student name is required.")]
        public string Name { get; set; }

        // Foreign Key for Major
        public int? MajorId { get; set; }
        public Major? Major { get; set; }

        // Nullable One-to-One relationship
        public StudentDetails? StudentDetails { get; set; }

        // Nullable Self-Referencing relationship (Mentor)
        public int? MentorId { get; set; }
        public Student? Mentor { get; set; }

        // NEW FIX: The inverse property for Mentor so AppDbContext stops complaining!
        public ICollection<Student>? Mentees { get; set; }

        // Many-to-Many relationship (Courses)
        public ICollection<Course>? Courses { get; set; }
    }
}