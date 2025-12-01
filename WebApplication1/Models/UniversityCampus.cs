using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UniversityCampus
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Campus name is required")]
        [StringLength(50, ErrorMessage = "Campus name cannot be longer than 50 characters")]
        [Display(Name = "Campus Name")]
        public string Name { get; set; }

        public virtual ICollection<Student> Students { get; set; }
    }
}