using System.Linq;
using System.Web.Mvc;
using SweetCornerMVC.Models.Entity;

namespace SweetCornerMVC.Controllers
    {
    public class AccountController : Controller
        {
        private readonly SweetCornerEntities db = new SweetCornerEntities();

        // GET: /Account/Login -> Opens Customer login page
        [HttpGet]
        public ActionResult Login()
            {
            return View();
            }

        // POST: /Account/Login -> Checks Customer email and password in LocalDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
            {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                ViewBag.Error = "Please enter your email and password.";
                return View();
                }

            string cleanEmail = email.Trim();
            var customer = db.CustomerSet
                .FirstOrDefault(c => c.Email == cleanEmail && c.Password == password);

            if (customer == null)
                {
                ViewBag.Error = "Invalid email or password.";
                return View();
                }

            // Clear any previous admin session so roles do not mix
            Session.Remove("AdminID");
            Session.Remove("AdminName");

            Session["CustomerID"] = customer.CustomerID;
            Session["CustomerName"] = customer.FullName;

            return RedirectToAction("Index", "Products");
            }

        // GET: /Account/Register -> Opens Customer registration page
        [HttpGet]
        public ActionResult Register()
            {
            return View();
            }

        // POST: /Account/Register -> Creates a new Customer and logs them in
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string fullName, string email, string password, string address)
            {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(address))
                {
                ViewBag.Error = "Please fill in all fields.";
                return View();
                }

            string cleanEmail = email.Trim();
            if (db.CustomerSet.Any(c => c.Email == cleanEmail))
                {
                ViewBag.Error = "This email is already registered.";
                return View();
                }

            var customer = new Customer
                {
                FullName = fullName.Trim(),
                Email = cleanEmail,
                Password = password,
                Address = address.Trim()
                };

            db.CustomerSet.Add(customer);
            db.SaveChanges();

            Session.Remove("AdminID");
            Session.Remove("AdminName");

            Session["CustomerID"] = customer.CustomerID;
            Session["CustomerName"] = customer.FullName;

            return RedirectToAction("Index", "Products");
            }

        // GET: /Account/AdminLogin -> Opens Admin login page
        [HttpGet]
        public ActionResult AdminLogin()
            {
            return View();
            }

        // POST: /Account/AdminLogin -> Checks Admin username and password in LocalDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdminLogin(string username, string password)
            {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                ViewBag.Error = "Please enter your username and password.";
                return View();
                }

            string cleanUsername = username.Trim();
            var admin = db.AdminSet
                .FirstOrDefault(a => a.Username == cleanUsername && a.Password == password);

            if (admin == null)
                {
                ViewBag.Error = "Invalid admin username or password.";
                return View();
                }

            // Clear any previous customer session so roles do not mix
            Session.Remove("CustomerID");
            Session.Remove("CustomerName");

            Session["AdminID"] = admin.AdminID;
            Session["AdminName"] = admin.Username;

            return RedirectToAction("Index", "Orders");
            }

        // GET: /Account/Logout -> Clears login and cart data from Session
        public ActionResult Logout()
            {
            Session.Clear();
            return RedirectToAction("Index", "Home");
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