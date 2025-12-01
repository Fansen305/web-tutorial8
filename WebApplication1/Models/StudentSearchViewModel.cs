using System.Collections.Generic;
using System.Web.Mvc;
using PagedList;

namespace WebApplication1.Models
{
    public class StudentSearchViewModel
    {
        public string SearchString { get; set; }
        public int? CampusId { get; set; }

        // Sorting properties
        public string SortBy { get; set; }
        public string SortOrder { get; set; }

        // Paging properties
        public int? Page { get; set; }
        public int PageSize { get; set; } = 10; // Default page size

        public IPagedList<Student> Students { get; set; }
        public SelectList Campuses { get; set; }
    }
}