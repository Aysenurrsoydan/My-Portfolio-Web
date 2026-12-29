using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetCornerMVC.Models.Entity;
using SweetCornerMVC.ViewModels;

namespace SweetCornerMVC.Controllers
    {
    public class OrdersController : Controller
        {
        private readonly SweetCornerEntities db = new SweetCornerEntities();

        // Allowed lifecycle values for order status
        private static readonly string[] AllowedStatuses =
            { "Pending", "Preparing", "Completed", "Cancelled" };

        // Helper: allows access only when an Admin is logged in
        private bool IsAdmin()
            {
            return Session["AdminID"] != null;
            }

        // Helper: loads Customer and Product dropdown lists from LocalDB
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

        // GET: /Orders/Dashboard -> Admin statistics summary using Count()
        [HttpGet]
        public ActionResult Dashboard()
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

            var vm = new OrderStatsViewModel
                {
                TotalOrders = db.OrderSet.Count(),
                PendingOrders = db.OrderSet.Count(o => o.Status == "Pending"),
                PreparingOrders = db.OrderSet.Count(o => o.Status == "Preparing"),
                CompletedOrders = db.OrderSet.Count(o => o.Status == "Completed"),
                CancelledOrders = db.OrderSet.Count(o => o.Status == "Cancelled")
                };

            return View(vm);
            }

        // GET: /Orders/Index -> Projects joined data into OrderViewModel list
        [HttpGet]
        public ActionResult Index()
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

            var rows = db.OrderSet
                .OrderByDescending(o => o.OrderID)
                .Select(o => new OrderViewModel
                    {
                    OrderID = o.OrderID,
                    CustomerName = o.Customer.FullName,
                    ProductName = o.Product.Name,
                    Quantity = o.Quantity,
                    Total = o.Quantity * o.Product.Price,
                    Status = o.Status,
                    OrderDate = o.OrderDate
                    })
                .ToList();

            return View(rows);
            }

        // POST: /Orders/UpdateStatus -> Changes one order's Status and saves to LocalDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int orderId, string status)
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

            if (string.IsNullOrWhiteSpace(status) || !AllowedStatuses.Contains(status))
                {
                TempData["Error"] = "Please select a valid order status.";
                return RedirectToAction("Index");
                }

            var order = db.OrderSet.Find(orderId);
            if (order == null)
                {
                return HttpNotFound();
                }

            order.Status = status;
            db.SaveChanges();

            TempData["Success"] = "Order #" + order.OrderID + " updated to " + status + ".";
            return RedirectToAction("Index");
            }

        // GET: /Orders/Create
        [HttpGet]
        public ActionResult Create()
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

            LoadDropdowns();
            return View(new Order());
            }

        // POST: /Orders/Create -> Always starts new orders with Status = "Pending"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Order order)
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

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
            order.Status = "Pending";
            db.OrderSet.Add(order);
            db.SaveChanges();

            TempData["Success"] = "New order created with Pending status.";
            return RedirectToAction("Index");
            }

        // GET: /Orders/Edit/1
        [HttpGet]
        public ActionResult Edit(int? id)
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

            if (id == null)
                {
                return RedirectToAction("Index");
                }

            var order = db.OrderSet.Find(id.Value);
            if (order == null)
                {
                return HttpNotFound();
                }

            LoadDropdowns(order.CustomerID, order.ProductID);
            return View(order);
            }

        // POST: /Orders/Edit -> Keeps current Status unchanged while editing order details
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Order updated)
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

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

            TempData["Success"] = "Order #" + current.OrderID + " updated.";
            return RedirectToAction("Index");
            }

        // GET: /Orders/Delete/1
        [HttpGet]
        public ActionResult Delete(int? id)
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

            if (id == null)
                {
                return RedirectToAction("Index");
                }

            var order = db.OrderSet
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .FirstOrDefault(o => o.OrderID == id.Value);

            if (order == null)
                {
                return HttpNotFound();
                }

            return View(order);
            }

        // POST: /Orders/Delete/1
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
            {
            if (!IsAdmin())
                {
                return RedirectToAction("AdminLogin", "Account");
                }

            var order = db.OrderSet.Find(id);
            if (order == null)
                {
                return HttpNotFound();
                }

            db.OrderSet.Remove(order);
            db.SaveChanges();

            TempData["Success"] = "Order deleted.";
            return RedirectToAction("Index");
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