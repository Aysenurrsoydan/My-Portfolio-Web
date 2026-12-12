using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SweetCornerMVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Sweet Corner Bakery";
            ViewBag.Subtitle = "Fresh cakes and cookies";
            return View();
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

        // Example URL: /Home/Hello?name=Aysenur
        public ActionResult Hello(string name)
        {
            return Content("Hello " + name);
        }

        // Example URL: /Home/Multiply?a=4&b=6
        public ActionResult Multiply(int a, int b)
        {
            int result = a * b;
            return Content("Result: " + result);
        }
    }
}