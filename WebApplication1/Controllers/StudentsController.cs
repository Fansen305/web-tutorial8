using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentsController : Controller
    {
        private UniversityContext db = new UniversityContext();

        // GET: Students
        public ActionResult Index(string searchString, int? campusId)
        {
            var studentsQuery = db.Students
                                  .Include(s => s.Campus)
                                  .AsQueryable();

            
            if (!string.IsNullOrEmpty(searchString))
            {
                studentsQuery = studentsQuery.Where(s => s.Name.Contains(searchString));
            }

            
            if (campusId.HasValue && campusId.Value > 0)
            {
                studentsQuery = studentsQuery.Where(s => s.CampusId == campusId.Value);
            }

            
            var viewModel = new StudentSearchViewModel
            {
                SearchString = searchString,
                CampusId = campusId,
                Students = studentsQuery.ToList(),
                
                Campuses = new SelectList(db.UniversityCampuses, "ID", "Name", campusId)
            };

            return View(viewModel);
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
