using System.Web.Mvc;

namespace SweetCornerMVC.Controllers
{
    public class OrdersController : Controller
    {
        // GET: /Orders/Create -> Displays the empty order form
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: /Orders/Create -> Processes submitted form data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string product, int quantity)
        {
            if (quantity < 1 ||
                (product != "Chocolate Cake" && product != "Croissant" && product != "Macaron Box"))
            {
                return Content("Invalid order.");
            }

            decimal price = 120m;
            if (product == "Chocolate Cake")
            {
                price = 650m;
            }
            else if (product == "Macaron Box")
            {
                price = 450m;
            }

            ViewBag.Product = product;
            ViewBag.Quantity = quantity;
            ViewBag.Total = (price * quantity).ToString("0.00");

            return View("Confirmation");
        }
    }
}