using System.Linq;
using System.Web.Mvc;
using StudentManagementSystem.Models.Db;

namespace StudentManagementSystem.Controllers
    {
    public class CatalogController : Controller
        {
        private readonly StudentManagementEntities db =
            new StudentManagementEntities();

        [HttpGet]
        public ActionResult Index(string search, string category, string sort)
            {
            var courses = db.Courses.Where(c => c.IsAvailable);

            if (!string.IsNullOrEmpty(search))
                {
                courses = courses.Where(c => c.CourseName.Contains(search));
                }

            if (!string.IsNullOrEmpty(category))
                {
                courses = courses.Where(c => c.Category == category);
                }

            courses = sort == "price"
                ? courses.OrderBy(c => c.Price)
                : courses.OrderBy(c => c.CourseName);

            ViewBag.Search = search;
            ViewBag.Category = category;
            ViewBag.Sort = sort;

            return View(courses.ToList());
            }

        [HttpGet]
        public ActionResult Details(int? id)
            {
            if (id == null)
                {
                return HttpNotFound();
                }

            var course = db.Courses.Find(id.Value);
            if (course == null || !course.IsAvailable)
                {
                return HttpNotFound();
                }

            return View(course);
            }


        }
    }