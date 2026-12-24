using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetCornerMVC.Models.Entity;

namespace SweetCornerMVC.Controllers
    {
    public class OrdersController : Controller
        {
        // Opens connection to SweetCornerDB.mdf via Entity Framework 6
        private readonly SweetCornerEntities db = new SweetCornerEntities();

        // Helper: loads Customer and Product dropdown lists from the database
        private void LoadDropdowns(int? selectedCustomerId = null, int? selectedProductId = null)
            {
            var customers = db.CustomerSet
                .OrderBy(c => c.FullName)
                .ToList();

            var products = db.ProductSet
                .OrderBy(p => p.Name)
                .ToList();

            ViewBag.CustomerID = new SelectList(customers, "CustomerID", "FullName", selectedCustomerId);
            ViewBag.ProductID = new SelectList(products, "ProductID", "Name", selectedProductId);
            }

        // GET: /Orders/Index -> Lists all orders with joined Customer and Product details
        [HttpGet]
        public ActionResult Index()
            {
            var orders = db.OrderSet
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .OrderByDescending(o => o.OrderID)
                .ToList();

            return View(orders);
            }

        // GET: /Orders/Create -> Opens the empty order form with database dropdowns
        [HttpGet]
        public ActionResult Create()
            {
            LoadDropdowns();
            return View(new Order());
            }

        // POST: /Orders/Create -> Validates and inserts a new order into LocalDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Order order)
            {
            if (order.Quantity < 1 || order.Quantity > 20)
                {
                ModelState.AddModelError("Quantity", "Enter a quantity between 1 and 20.");
                }

            if (string.IsNullOrWhiteSpace(order.Address))
                {
                ModelState.AddModelError("Address", "Enter a delivery address.");
                }

            if (!ModelState.IsValid)
                {
                LoadDropdowns(order.CustomerID, order.ProductID);
                return View(order);
                }

            order.OrderDate = DateTime.Now;
            db.OrderSet.Add(order);
            db.SaveChanges();

            return RedirectToAction("Index");
            }

        // GET: /Orders/Edit/1 -> Loads one order from the database into the Edit form
        [HttpGet]
        public ActionResult Edit(int id)
            {
            var order = db.OrderSet.Find(id);
            if (order == null)
                {
                return HttpNotFound();
                }

            LoadDropdowns(order.CustomerID, order.ProductID);
            return View(order);
            }

        // POST: /Orders/Edit -> Updates editable columns and saves changes to LocalDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Order updated)
            {
            if (updated.Quantity < 1 || updated.Quantity > 20)
                {
                ModelState.AddModelError("Quantity", "Enter a quantity between 1 and 20.");
                }

            if (string.IsNullOrWhiteSpace(updated.Address))
                {
                ModelState.AddModelError("Address", "Enter a delivery address.");
                }

            if (!ModelState.IsValid)
                {
                LoadDropdowns(updated.CustomerID, updated.ProductID);
                return View(updated);
                }

            var current = db.OrderSet.Find(updated.OrderID);
            if (current == null)
                {
                return HttpNotFound();
                }

            current.CustomerID = updated.CustomerID;
            current.ProductID = updated.ProductID;
            current.Quantity = updated.Quantity;
            current.Address = updated.Address;
            current.IsGift = updated.IsGift;

            db.SaveChanges();

            return RedirectToAction("Index");
            }

        // GET: /Orders/Delete/1 -> Shows confirmation page with Customer and Product names
        [HttpGet]
        public ActionResult Delete(int id)
            {
            var order = db.OrderSet
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .FirstOrDefault(o => o.OrderID == id);

            if (order == null)
                {
                return HttpNotFound();
                }

            return View(order);
            }

        // POST: /Orders/Delete/1 -> Deletes the selected order from LocalDB
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
            {
            var order = db.OrderSet.Find(id);
            if (order == null)
                {
                return HttpNotFound();
                }

            db.OrderSet.Remove(order);
            db.SaveChanges();

            return RedirectToAction("Index");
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