using System.Web.Mvc;

namespace StudentManagementSystem.Controllers
    {
    public class EnrollmentsController : Controller
        {
        [HttpGet]
        public ActionResult Create()
            {
            return View();
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string course, int months)
            {
            if (months < 1 || (course != "Software Track" && course != "Web Track"))
                {
                return Content("Invalid enrollment request.");
                }

            decimal fee = course == "Software Track" ? 650m : 120m;

            ViewBag.Course = course;
            ViewBag.Months = months;
            ViewBag.Total = (fee * months).ToString("0.00");

            return View("Confirmation");
            }
        }
    }