using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetCornerMVC.Models.Entity;

namespace SweetCornerMVC.Controllers
    {
    public class CartController : Controller
        {
        private readonly SweetCornerEntities db = new SweetCornerEntities();

        // Helper: reads List<int> cart from Session, or creates an empty one
        private List<int> GetCart()
            {
            var cart = Session["Cart"] as List<int>;
            if (cart == null)
                {
                cart = new List<int>();
                Session["Cart"] = cart;
                }
            return cart;
            }

        // GET: /Cart/Index -> Groups product IDs and builds the cart summary
        [HttpGet]
        public ActionResult Index()
            {
            var cart = GetCart();
            var grouped = cart
                .GroupBy(id => id)
                .ToDictionary(g => g.Key, g => g.Count());

            var items = new List<SweetCornerMVC.Models.CartItemViewModel>();
            var productIds = grouped.Keys.ToList();

            if (productIds.Count > 0)
                {
                var products = db.ProductSet
                    .Where(p => productIds.Contains(p.ProductID))
                    .ToList();

                foreach (var product in products)
                    {
                    items.Add(new SweetCornerMVC.Models.CartItemViewModel
                        {
                        ProductID = product.ProductID,
                        Name = product.Name,
                        Price = product.Price,
                        Quantity = grouped[product.ProductID]
                        });
                    }
                }

            ViewBag.GrandTotal = items.Sum(i => i.LineTotal);

            if (Session["CustomerID"] != null)
                {
                int customerId = (int)Session["CustomerID"];
                var customer = db.CustomerSet.Find(customerId);
                ViewBag.DefaultAddress = customer != null ? customer.Address : "";
                }
            else
                {
                ViewBag.DefaultAddress = "";
                }

            return View(items);
            }

        // POST: /Cart/Add -> Adds one ProductID into Session["Cart"]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int id)
            {
            var product = db.ProductSet.Find(id);
            if (product == null)
                {
                return HttpNotFound();
                }

            var cart = GetCart();
            int currentQty = cart.Count(p => p == id);

            if (product.Stock <= currentQty)
                {
                TempData["Error"] = "Not enough stock available for " + product.Name + ".";
                return RedirectToAction("Details", "Products", new { id = id });
                }

            cart.Add(id);
            Session["Cart"] = cart;

            TempData["Success"] = product.Name + " was added to your cart.";
            return RedirectToAction("Details", "Products", new { id = id });
            }

        // POST: /Cart/Remove -> Removes all copies of a product from the cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int id)
            {
            var cart = GetCart();
            cart.RemoveAll(p => p == id);
            Session["Cart"] = cart;

            return RedirectToAction("Index");
            }

        // POST: /Cart/Clear -> Empties the cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Clear()
            {
            Session["Cart"] = new List<int>();
            return RedirectToAction("Index");
            }

        // POST: /Cart/Checkout -> Converts Session["Cart"] into Order rows in LocalDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(string address, bool isGift = false)
            {
            if (Session["CustomerID"] == null)
                {
                TempData["Error"] = "Please login as a customer to complete your order.";
                return RedirectToAction("Login", "Account");
                }

            var cart = GetCart();
            if (cart.Count == 0)
                {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index");
                }

            int customerId = (int)Session["CustomerID"];
            var customer = db.CustomerSet.Find(customerId);
            if (customer == null)
                {
                Session.Clear();
                return RedirectToAction("Login", "Account");
                }

            string deliveryAddress = string.IsNullOrWhiteSpace(address)
                ? customer.Address
                : address.Trim();

            if (string.IsNullOrWhiteSpace(deliveryAddress))
                {
                TempData["Error"] = "Please enter a delivery address.";
                return RedirectToAction("Index");
                }

            var grouped = cart
                .GroupBy(id => id)
                .ToDictionary(g => g.Key, g => g.Count());

            // First check stock for EVERY product before saving anything
            var productsToOrder = new List<Product>();
            foreach (var entry in grouped)
                {
                var product = db.ProductSet.Find(entry.Key);
                if (product == null)
                    {
                    TempData["Error"] = "One of the products in your cart no longer exists.";
                    return RedirectToAction("Index");
                    }

                if (product.Stock < entry.Value)
                    {
                    TempData["Error"] = "Not enough stock for " + product.Name + ". Available: " + product.Stock;
                    return RedirectToAction("Index");
                    }

                productsToOrder.Add(product);
                }

            // Now create Order rows and reduce product stock
            foreach (var product in productsToOrder)
                {
                int quantity = grouped[product.ProductID];
                var order = new Order
                    {
                    CustomerID = customer.CustomerID,
                    ProductID = product.ProductID,
                    Quantity = quantity,
                    Address = deliveryAddress,
                    IsGift = isGift,
                    OrderDate = DateTime.Now,
                    Status = "Pending"
                    };

                db.OrderSet.Add(order);
                product.Stock -= quantity;
                }

            db.SaveChanges();

            // Clear cart after successful order
            Session["Cart"] = new List<int>();
            TempData["Success"] = "Your order has been placed successfully!";
            return RedirectToAction("MyOrders");
            }

        // GET: /Cart/MyOrders -> Shows only the logged-in customer's orders
        [HttpGet]
        public ActionResult MyOrders()
            {
            if (Session["CustomerID"] == null)
                {
                return RedirectToAction("Login", "Account");
                }

            int customerId = (int)Session["CustomerID"];
            var orders = db.OrderSet
                .Include(o => o.Product)
                .Where(o => o.CustomerID == customerId)
                .OrderByDescending(o => o.OrderID)
                .ToList();

            return View(orders);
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