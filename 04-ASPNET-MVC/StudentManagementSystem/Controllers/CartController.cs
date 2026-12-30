using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using StudentManagementSystem.Models.Db;

namespace StudentManagementSystem.Controllers
    {
    public class CartController : Controller
        {
        private readonly StudentManagementEntities db =
            new StudentManagementEntities();

        // Slide 27: Add courseId to Session["Cart"]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int courseId, int quantity = 1)
            {
            if (Session["StudentID"] == null)
                {
                return RedirectToAction("SignIn", "StudentAccount");
                }

            if (quantity < 1)
                {
                quantity = 1;
                }
            if (quantity > 36)
                {
                quantity = 36;
                }

            var course = db.Courses.Find(courseId);
            if (course == null || !course.IsAvailable)
                {
                return HttpNotFound();
                }

            var cart = Session["Cart"] as List<int> ?? new List<int>();
            for (int i = 0; i < quantity; i++)
                {
                cart.Add(courseId);
                }

            Session["Cart"] = cart;
            return RedirectToAction("Index");
            }

        // Slide 28: Remove all occurrences of courseId from Session["Cart"]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int courseId)
            {
            if (Session["StudentID"] == null)
                {
                return RedirectToAction("SignIn", "StudentAccount");
                }

            var cart = Session["Cart"] as List<int>;
            if (cart != null)
                {
                cart.RemoveAll(id => id == courseId);
                Session["Cart"] = cart;
                }

            return RedirectToAction("Index");
            }

        // Slide 29: Read Session["Cart"], group quantities, load courses
        [HttpGet]
        public ActionResult Index()
            {
            if (Session["StudentID"] == null)
                {
                return RedirectToAction("SignIn", "StudentAccount");
                }

            var ids = Session["Cart"] as List<int> ?? new List<int>();
            var qty = ids.GroupBy(id => id)
                         .ToDictionary(g => g.Key, g => g.Count());
            ViewBag.Quantities = qty;

            if (!ids.Any())
                {
                return View(new List<Course>());
                }

            var courses = db.Courses
                            .Where(c => ids.Contains(c.CourseID))
                            .OrderBy(c => c.CourseName)
                            .ToList();

            return View(courses);
            }

        // Slide 32: Show checkout delivery/address form
        [HttpGet]
        public ActionResult Checkout()
            {
            if (Session["StudentID"] == null)
                {
                return RedirectToAction("SignIn", "StudentAccount");
                }

            var ids = Session["Cart"] as List<int> ?? new List<int>();
            if (!ids.Any())
                {
                return RedirectToAction("Index");
                }

            var qty = ids.GroupBy(id => id)
                         .ToDictionary(g => g.Key, g => g.Count());
            var courses = db.Courses
                            .Where(c => ids.Contains(c.CourseID))
                            .OrderBy(c => c.CourseName)
                            .ToList();

            if (!courses.Any())
                {
                Session.Remove("Cart");
                return RedirectToAction("Index");
                }

            ViewBag.Quantities = qty;
            ViewBag.Total = courses.Sum(c => c.Price * qty[c.CourseID]);
            return View(courses);
            }

        // Slide 34: Save each grouped course as an Enrollment row and clear Cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(string address, bool isScholarship = false)
            {
            if (Session["StudentID"] == null)
                {
                return RedirectToAction("SignIn", "StudentAccount");
                }

            var cart = Session["Cart"] as List<int> ?? new List<int>();
            if (!cart.Any())
                {
                return RedirectToAction("Index");
                }

            string cleanAddress = (address ?? "").Trim();
            if (string.IsNullOrWhiteSpace(cleanAddress))
                {
                ModelState.AddModelError("", "Campus / delivery address is required.");
                }
            else if (cleanAddress.Length > 150)
                {
                ModelState.AddModelError("", "Address cannot exceed 150 characters.");
                }

            var qty = cart.GroupBy(id => id)
                          .ToDictionary(g => g.Key, g => g.Count());
            var courses = db.Courses
                            .Where(c => cart.Contains(c.CourseID))
                            .OrderBy(c => c.CourseName)
                            .ToList();

            if (!courses.Any())
                {
                Session.Remove("Cart");
                return RedirectToAction("Index");
                }

            decimal total = courses.Sum(c => c.Price * qty[c.CourseID]);

            if (!ModelState.IsValid)
                {
                ViewBag.Quantities = qty;
                ViewBag.Total = total;
                ViewBag.Address = address;
                ViewBag.IsScholarship = isScholarship;
                return View(courses);
                }

            int studentId = (int)Session["StudentID"];
            int totalItems = 0;

            foreach (var course in courses)
                {
                int count = qty[course.CourseID];
                totalItems += count;

                db.Enrollments.Add(new Enrollment
                    {
                    StudentID = studentId,
                    CourseID = course.CourseID,
                    Months = count,
                    Address = cleanAddress,
                    IsScholarship = isScholarship,
                    Status = "Pending"
                    });
                }

            db.SaveChanges();

            TempData["EnrollmentTotalItems"] = totalItems;
            TempData["EnrollmentTotalPrice"] = total;
            Session.Remove("Cart");

            return RedirectToAction("Success");
            }

        // Slide 35 & 38: Confirmation screen
        [HttpGet]
        public ActionResult Success()
            {
            if (Session["StudentID"] == null)
                {
                return RedirectToAction("SignIn", "StudentAccount");
                }

            ViewBag.TotalItems = TempData["EnrollmentTotalItems"];
            ViewBag.TotalPrice = TempData["EnrollmentTotalPrice"];
            return View();
            }

        // Slide 36: Filter Enrollments by the signed-in StudentID only
        [HttpGet]
        public ActionResult MyEnrollments()
            {
            if (Session["StudentID"] == null)
                {
                return RedirectToAction("SignIn", "StudentAccount");
                }

            int studentId = (int)Session["StudentID"];
            var enrollments = db.Enrollments
                                .Include(e => e.Course)
                                .Where(e => e.StudentID == studentId)
                                .OrderByDescending(e => e.EnrollmentID)
                                .ToList();

            return View(enrollments);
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