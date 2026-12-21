using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
    {
    public class EnrollmentsController : Controller
        {
        private static readonly List<Enrollment> Enrollments =
            new List<Enrollment>();

        private static int nextEnrollmentId = 1;

        [HttpGet]
        public ActionResult Index()
            {
            return View(Enrollments
                .OrderBy(e => e.EnrollmentID).ToList());
            }

        [HttpGet]
        public ActionResult Create()
            {
            return View(new Enrollment { StudentID = 101 });
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Enrollment enrollment)
            {
            if (!ModelState.IsValid)
                {
                return View(enrollment);
                }

            enrollment.EnrollmentID = nextEnrollmentId++;
            Enrollments.Add(enrollment);
            return RedirectToAction("Index");
            }

        [HttpGet]
        public ActionResult Edit(int id)
            {
            var enrollment = Enrollments.FirstOrDefault(
                e => e.EnrollmentID == id);
            if (enrollment == null)
                {
                return HttpNotFound();
                }

            return View(enrollment);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Enrollment updated)
            {
            if (!ModelState.IsValid)
                {
                return View(updated);
                }

            var current = Enrollments.FirstOrDefault(
                e => e.EnrollmentID == updated.EnrollmentID);
            if (current == null)
                {
                return HttpNotFound();
                }

            current.StudentName = updated.StudentName;
            current.CourseName = updated.CourseName;
            current.Months = updated.Months;
            current.Address = updated.Address;
            current.IsScholarship = updated.IsScholarship;

            return RedirectToAction("Index");
            }

        [HttpGet]
        public ActionResult Delete(int id)
            {
            var enrollment = Enrollments.FirstOrDefault(
                e => e.EnrollmentID == id);
            if (enrollment == null)
                {
                return HttpNotFound();
                }

            return View(enrollment);
            }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
            {
            var enrollment = Enrollments.FirstOrDefault(
                e => e.EnrollmentID == id);
            if (enrollment == null)
                {
                return HttpNotFound();
                }

            Enrollments.Remove(enrollment);
            return RedirectToAction("Index");
            }

        }
    }