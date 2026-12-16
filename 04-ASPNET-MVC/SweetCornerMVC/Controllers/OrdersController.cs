using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using SweetCornerMVC.Models;

namespace SweetCornerMVC.Controllers
{
    public class OrdersController : Controller
    {
        private static readonly List<Order> Orders = new List<Order>();
        private static int nextOrderId = 1;

        // GET: /Orders/Index -> Lists all orders stored in memory
        [HttpGet]
        public ActionResult Index()
        {
            return View(Orders.OrderBy(o => o.OrderID).ToList());
        }

        // GET: /Orders/Create -> Opens the empty order form
        [HttpGet]
        public ActionResult Create()
        {
            return View(new Order { CustomerID = 101 });
        }

        // POST: /Orders/Create -> Validates, assigns OrderID, adds to list, redirects to Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Order order)
        {
            if (!ModelState.IsValid)
            {
                return View(order);
            }

            order.OrderID = nextOrderId++;
            Orders.Add(order);
            return RedirectToAction("Index");
        }

        // GET: /Orders/Edit/1 -> Loads one order into the Edit form
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var order = Orders.FirstOrDefault(o => o.OrderID == id);
            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }

        // POST: /Orders/Edit -> Updates editable fields of the existing order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Order updated)
        {
            if (!ModelState.IsValid)
            {
                return View(updated);
            }

            var current = Orders.FirstOrDefault(o => o.OrderID == updated.OrderID);
            if (current == null)
            {
                return HttpNotFound();
            }

            current.CustomerName = updated.CustomerName;
            current.ProductName = updated.ProductName;
            current.Quantity = updated.Quantity;
            current.Address = updated.Address;
            current.IsGift = updated.IsGift;

            return RedirectToAction("Index");
        }

        // GET: /Orders/Delete/1 -> Opens confirmation page before deletion
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var order = Orders.FirstOrDefault(o => o.OrderID == id);
            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }

        // POST: /Orders/Delete/1 -> Removes the order after confirmation
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var order = Orders.FirstOrDefault(o => o.OrderID == id);
            if (order == null)
            {
                return HttpNotFound();
            }

            Orders.Remove(order);
            return RedirectToAction("Index");
        }
    }
}