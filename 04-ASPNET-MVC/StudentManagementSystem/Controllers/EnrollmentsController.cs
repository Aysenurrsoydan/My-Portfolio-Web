using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using StudentManagementSystem.Models.Db;

namespace StudentManagementSystem.Controllers
    {
    public class EnrollmentsController : Controller
        {
        private readonly StudentManagementEntities db =
            new StudentManagementEntities();

        [HttpGet]
        public ActionResult IndexRaw()
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var enrollments = db.Enrollments
                .OrderBy(e => e.EnrollmentID)
                .ToList();

            // LINQ query syntax:
            // from e in db.Enrollments
            // orderby e.EnrollmentID
            // select e;
            // MSSQL equivalent:
            // SELECT *
            // FROM dbo.Enrollments
            // ORDER BY EnrollmentID;

            return View(enrollments);
            }

        [HttpGet]
        public ActionResult Index()
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var enrollments = db.Enrollments
                .Include("Student")
                .Include("Course")
                .OrderByDescending(e => e.EnrollmentID)
                .ToList();

            // LINQ query syntax:
            // from e in db.Enrollments
            // orderby e.EnrollmentID descending
            // select e;
            // MSSQL JOIN concept:
            // SELECT e.*, s.*, c.*
            // FROM dbo.Enrollments e
            // JOIN dbo.Students s ON e.StudentID = s.StudentID
            // JOIN dbo.Courses c ON e.CourseID = c.CourseID
            // ORDER BY e.EnrollmentID DESC;

            return View(enrollments);
            }
        }
    }