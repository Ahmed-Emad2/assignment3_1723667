using System.ComponentModel.DataAnnotations;

namespace _1723667.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Course title is required.")]
        [StringLength(150)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Credits must be between 1 and 5.")]
        public int Credits { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; } // Core / Elective

        // Many-to-Many Navigation property
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}