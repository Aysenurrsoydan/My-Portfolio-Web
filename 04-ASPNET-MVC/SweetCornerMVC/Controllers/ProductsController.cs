using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using SweetCornerMVC.Models.Entity;

namespace SweetCornerMVC.Controllers
    {
    public class ProductsController : Controller
        {
        // Opens connection to SweetCornerDB.mdf via Entity Framework 6
        private readonly SweetCornerEntities db = new SweetCornerEntities();

        // GET: /Products/Index?search=cake&category=Cake&sort=price_asc
        [HttpGet]
        public ActionResult Index(string search, string category, string sort)
            {
            // 1. Load unique category names from DB for the dropdown filter
            var categories = db.ProductSet
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ViewBag.Categories = new SelectList(categories, category);
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCategory = category;
            ViewBag.CurrentSort = sort;

            // 2. Build the query lazily (SQL does NOT run yet)
            var query = db.ProductSet.AsQueryable();

            // 3. Filter by search text if the user typed a keyword
            if (!string.IsNullOrWhiteSpace(search))
                {
                string keyword = search.Trim();
                query = query.Where(p => p.Name.Contains(keyword));
                }

            // 4. Filter by category if a category was selected
            if (!string.IsNullOrWhiteSpace(category))
                {
                query = query.Where(p => p.Category == category);
                }

            // 5. Apply sorting based on the chosen dropdown option
            switch (sort)
                {
                case "price_asc":
                    query = query.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;
                default:
                    query = query.OrderBy(p => p.Name);
                    break;
                }

            // 6. Run the single combined SQL query and pass results to the View
            var products = query.ToList();
            return View(products);
            }

        // GET: /Products/Details/1 -> Finds one product from LocalDB by ProductID
        [HttpGet]
        public ActionResult Details(int id)
            {
            var product = db.ProductSet.Find(id);
            if (product == null)
                {
                return HttpNotFound();
                }

            return View(product);
            }

        public ActionResult ShowId(int id)
            {
            return Content("Product ID: " + id);
            }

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

        // Closes database connection when the request ends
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