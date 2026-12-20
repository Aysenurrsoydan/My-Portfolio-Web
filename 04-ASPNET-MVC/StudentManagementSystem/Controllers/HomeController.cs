using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StudentManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
            {
            ViewBag.Title = "Student Management System";
            ViewBag.Subtitle = "Manage students, departments, and details";
            return View();
            }
        public ActionResult Hello(string name)
        {
            return Content("Hello, " + name);
        }
        public ActionResult ShowId(int id)
        {
            return Content("Student: " + id);
        }
        public ActionResult PreviewGrade(decimal midterm, decimal finalExam)
        {
            if (midterm < 0 || midterm > 100 || finalExam < 0 || finalExam > 100)
            {
                return new HttpStatusCodeResult(400);
            }

            decimal result = CalculateGrade(midterm, finalExam);
            return Content(result.ToString("0.00"));
        }

        private decimal CalculateGrade(decimal midterm, decimal finalExam)
        {
            return midterm * 0.4m + finalExam * 0.6m;
        }
        public ActionResult FeeDiscount(decimal fee, decimal discount)
        {
            if (fee < 0 || discount < 0 || discount > 100)
            {
                return new HttpStatusCodeResult(400);
            }

            decimal finalFee = fee * (1m - discount / 100m);
            return Content("Final fee: " + finalFee.ToString("0.00", CultureInfo.InvariantCulture) + " TL");
        }
        public ActionResult Multiply(int a, int b)
        {
            int result = a * b;
            return Content("Result: " + result);
        }
        public ActionResult Welcome()
        {
            return View("About");
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}