using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Student
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(50, ErrorMessage = "Name cannot be longer than 50 characters")]
        [Display(Name = "Student Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(100, ErrorMessage = "Address cannot be longer than 100 characters")]
        public string Address { get; set; }

        [Display(Name = "Campus")]
        [Required(ErrorMessage = "Please select a campus")]
        public int CampusId { get; set; }

        [ForeignKey("CampusId")]
        public virtual UniversityCampus Campus { get; set; }
    }
}