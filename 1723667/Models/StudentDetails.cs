using _1723667.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _1723667.Models
{
    public class StudentDetails
    {
        [Key, ForeignKey("Student")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(15)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(120)]
        public string Address { get; set; }

        public virtual Student Student { get; set; }
    }
}