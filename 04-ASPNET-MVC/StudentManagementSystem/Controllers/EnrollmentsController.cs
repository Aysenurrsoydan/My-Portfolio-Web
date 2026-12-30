using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using StudentManagementSystem.Models.Db;
using StudentManagementSystem.ViewModels;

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

            var rows = db.Enrollments
                         .OrderByDescending(e => e.EnrollmentID)
                         .Select(e => new EnrollmentViewModel
                             {
                             EnrollmentID = e.EnrollmentID,
                             StudentName = e.Student.StudentName,
                             CourseName = e.Course.CourseName,
                             CourseImagePath = e.Course.ImagePath,
                             Months = e.Months,
                             Total = e.Months * e.Course.Price,
                             Status = e.Status
                             })
                         .ToList();

            return View(rows);
            }

        
        [HttpGet]
        public ActionResult Dashboard()
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var vm = new EnrollmentStatsViewModel
                {
                TotalEnrollments = db.Enrollments.Count(),
                PendingEnrollments = db.Enrollments.Count(e => e.Status == "Pending"),
                PreparingEnrollments = db.Enrollments.Count(e => e.Status == "Preparing"),
                CompletedEnrollments = db.Enrollments.Count(e => e.Status == "Completed"),
                CancelledEnrollments = db.Enrollments.Count(e => e.Status == "Cancelled")
                };

            return View(vm);
            }

        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int enrollmentId, string status)
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            string[] allowedStatuses = { "Pending", "Preparing", "Completed", "Cancelled" };
            if (!allowedStatuses.Contains(status))
                {
                return new HttpStatusCodeResult(400);
                }

            var enrollment = db.Enrollments.Find(enrollmentId);
            if (enrollment == null)
                {
                return HttpNotFound();
                }

            enrollment.Status = status;
            db.SaveChanges();

            TempData["StatusMessage"] = "Enrollment #" + enrollmentId + " updated to " + status + ".";
            return RedirectToAction("Index");
            }

        [HttpGet]
        public ActionResult Create()
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var student = db.Students
                .OrderBy(s => s.StudentID)
                .FirstOrDefault();

            if (student == null)
                {
                return HttpNotFound();
                }

            ViewBag.Courses = new SelectList(
                db.Courses.ToList(), "CourseID", "CourseName");
            ViewBag.StudentName = student.StudentName;

            // Dropdown needs a LIST: db.Courses.ToList()
            // LINQ query syntax:
            // from c in db.Courses
            // select c;
            // MSSQL equivalent:
            // SELECT * FROM dbo.Courses;
            // Find(id) gets ONE course by primary key.

            return View(new Enrollment
                {
                StudentID = student.StudentID,
                Months = 1
                });
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Enrollment input)
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var course = db.Courses.Find(input.CourseID);
            var student = db.Students.Find(input.StudentID);
            if (course == null || student == null)
                {
                return HttpNotFound();
                }

            if (input.Months < 1)
                {
                ModelState.AddModelError("Months", "Min: 1");
                }

            if (string.IsNullOrWhiteSpace(input.Address))
                {
                ModelState.AddModelError("Address", "Address is required.");
                }

            if (!ModelState.IsValid)
                {
                ViewBag.Courses = new SelectList(
                    db.Courses.ToList(), "CourseID",
                    "CourseName", input.CourseID);
                ViewBag.StudentName = student.StudentName;
                return View(input);
                }

            input.Status = "Pending";
            db.Enrollments.Add(input);
            db.SaveChanges();

            // Find(primary key):
            // SELECT TOP (1) * FROM dbo.Courses WHERE CourseID = @id;
            // MSSQL INSERT:
            // INSERT dbo.Enrollments
            // (StudentID, CourseID, Months, Address, IsScholarship, Status)
            // VALUES (...);

            return RedirectToAction("Index");
            }

        [HttpGet]
        public ActionResult Edit(int id)
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var enrollment = db.Enrollments.Find(id);
            if (enrollment == null)
                {
                return HttpNotFound();
                }

            ViewBag.Courses = new SelectList(
                db.Courses.ToList(), "CourseID",
                "CourseName", enrollment.CourseID);

            var student = db.Students.Find(enrollment.StudentID);
            if (student == null)
                {
                return HttpNotFound();
                }
            ViewBag.StudentName = student.StudentName;

            // Find(id) uses EnrollmentID.
            // LINQ equivalent:
            // from e in db.Enrollments
            // where e.EnrollmentID == id
            // select e;
            // MSSQL equivalent:
            // SELECT TOP (1) *
            // FROM dbo.Enrollments
            // WHERE EnrollmentID = @id;

            return View(enrollment);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Enrollment input)
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var enrollment = db.Enrollments.Find(input.EnrollmentID);
            if (enrollment == null)
                {
                return HttpNotFound();
                }

            var course = db.Courses.Find(input.CourseID);
            if (course == null)
                {
                return HttpNotFound();
                }

            enrollment.CourseID = course.CourseID;
            enrollment.Months = input.Months;
            enrollment.Address = input.Address;
            enrollment.IsScholarship = input.IsScholarship;

            db.SaveChanges();

            // LINQ alternative:
            // from e in db.Enrollments
            // where e.EnrollmentID == input.EnrollmentID
            // select e;
            // MSSQL equivalent:
            // UPDATE dbo.Enrollments
            // SET CourseID = @course,
            //     Months = @months,
            //     Address = @address,
            //     IsScholarship = @scholarship
            // WHERE EnrollmentID = @id;

            return RedirectToAction("Index");
            }

        [HttpGet]
        public ActionResult Delete(int id)
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var enrollment = db.Enrollments.Find(id);
            if (enrollment == null)
                {
                return HttpNotFound();
                }

            var student = db.Students.Find(enrollment.StudentID);
            var course = db.Courses.Find(enrollment.CourseID);
            ViewBag.StudentName = student != null ? student.StudentName : "";
            ViewBag.CourseName = course != null ? course.CourseName : "";

            // MSSQL example:
            // SELECT TOP (1) *
            // FROM dbo.Enrollments
            // WHERE EnrollmentID = @id;
            // The GET action only shows confirmation.
            // Nothing is deleted.

            return View(enrollment);
            }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
            {
            if (Session["AdminID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            var enrollment = db.Enrollments.Find(id);
            if (enrollment == null)
                {
                return HttpNotFound();
                }

            db.Enrollments.Remove(enrollment);
            db.SaveChanges();

            // LINQ alternative:
            // from e in db.Enrollments
            // where e.EnrollmentID == id
            // select e;
            // MSSQL equivalent:
            // DELETE FROM dbo.Enrollments
            // WHERE EnrollmentID = @id;

            return RedirectToAction("Index");
            }


        }
    }