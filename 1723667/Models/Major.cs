using System.ComponentModel.DataAnnotations;

namespace _1723667.Models
{
    public class Major
    {
        [Key]
        public int MajorId { get; set; }

        [Required(ErrorMessage = "Major name is required.")]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        // Navigation property to students in this major
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}