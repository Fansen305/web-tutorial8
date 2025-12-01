using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebApplication1.Models;
using PagedList;
using System;

namespace WebApplication1.Controllers
{
    public class StudentsController : Controller
    {
        private UniversityContext db = new UniversityContext();

        // GET: Students
        public ActionResult Index(StudentSearchViewModel searchModel)
        {
            // Initialize search model if null
            if (searchModel == null)
                searchModel = new StudentSearchViewModel();

            var studentsQuery = db.Students
                                  .Include(s => s.Campus)
                                  .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchModel.SearchString))
            {
                studentsQuery = studentsQuery.Where(s => s.Name.Contains(searchModel.SearchString));
            }

            // Apply campus filter
            if (searchModel.CampusId.HasValue && searchModel.CampusId.Value > 0)
            {
                studentsQuery = studentsQuery.Where(s => s.CampusId == searchModel.CampusId.Value);
            }

            // Apply sorting
            studentsQuery = ApplySorting(studentsQuery, searchModel.SortBy, searchModel.SortOrder);

            // Apply paging
            int pageNumber = searchModel.Page ?? 1;
            searchModel.Students = studentsQuery.ToPagedList(pageNumber, searchModel.PageSize);

            // Populate campuses dropdown
            searchModel.Campuses = new SelectList(db.UniversityCampuses, "ID", "Name", searchModel.CampusId);

            return View(searchModel);
        }

        private IQueryable<Student> ApplySorting(IQueryable<Student> query, string sortBy, string sortOrder)
        {
            // Default sorting
            if (string.IsNullOrEmpty(sortBy))
            {
                sortBy = "Name";
                sortOrder = "asc";
            }

            switch (sortBy.ToLower())
            {
                case "name":
                    query = sortOrder == "desc"
                        ? query.OrderByDescending(s => s.Name)
                        : query.OrderBy(s => s.Name);
                    break;
                case "address":
                    query = sortOrder == "desc"
                        ? query.OrderByDescending(s => s.Address)
                        : query.OrderBy(s => s.Address);
                    break;
                case "campus":
                    query = sortOrder == "desc"
                        ? query.OrderByDescending(s => s.Campus.Name)
                        : query.OrderBy(s => s.Campus.Name);
                    break;
                default:
                    query = query.OrderBy(s => s.Name);
                    break;
            }

            return query;
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.Students
                            .Include(s => s.Campus)
                            .FirstOrDefault(s => s.ID == id);

            if (student == null)
                return HttpNotFound();

            return View(student);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            ViewBag.CampusId = new SelectList(db.UniversityCampuses, "ID", "Name");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Name,Address,CampusId")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CampusId = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusId);
            return View(student);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.Students.Find(id);
            if (student == null)
                return HttpNotFound();

            ViewBag.CampusId = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusId);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name,Address,CampusId")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CampusId = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusId);
            return View(student);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.Students
                            .Include(s => s.Campus)
                            .FirstOrDefault(s => s.ID == id);

            if (student == null)
                return HttpNotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}