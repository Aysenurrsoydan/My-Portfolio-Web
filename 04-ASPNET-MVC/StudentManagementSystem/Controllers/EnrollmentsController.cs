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
        }
    }