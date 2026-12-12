using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using SweetCornerMVC.Models;

namespace SweetCornerMVC.Controllers
{
    public class ProductsController : Controller
    {
        // GET: /Products/Index
        public ActionResult Index()
        {
            var products = GetSampleProducts();
            return View(products);
        }

        // GET: /Products/Details/1
        public ActionResult Details(int id)
        {
            var products = GetSampleProducts();
            var selected = products.FirstOrDefault(p => p.Id == id);

            if (selected == null)
            {
                return HttpNotFound();
            }

            return View(selected);
        }

        // Private helper method providing sample bakery data
        private List<Product> GetSampleProducts()
        {
            return new List<Product>
            {
                new Product { Id = 1, Name = "Chocolate Cake", Price = 650m },
                new Product { Id = 2, Name = "Croissant", Price = 120m },
                new Product { Id = 3, Name = "Macaron Box", Price = 450m }
            };
        }

        // Route parameter example: /Products/ShowId/5
        public ActionResult ShowId(int id)
        {
            return Content("Product ID: " + id);
        }

        // Query string & validation example: /Products/Discount?price=650&discount=20
        public ActionResult Discount(decimal price, decimal discount)
        {
            if (price < 0 || discount < 0 || discount > 100)
            {
                return new HttpStatusCodeResult(400);
            }

            decimal finalPrice = CalculateDiscount(price, discount);

            return Content("Final price: " +
                finalPrice.ToString("0.00", CultureInfo.InvariantCulture) + " TL");
        }

        private decimal CalculateDiscount(decimal price, decimal discount)
        {
            return price * (1m - discount / 100m);
        }
    }
}