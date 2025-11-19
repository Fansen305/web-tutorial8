using System.Collections.Generic;
using System.Web.Mvc;

namespace WebApplication1.Models
{
    public class StudentSearchViewModel
    {
        
        public string SearchString { get; set; }
        public int? CampusId { get; set; }

       
        public List<Student> Students { get; set; }

        
        public SelectList Campuses { get; set; }
    }
}
