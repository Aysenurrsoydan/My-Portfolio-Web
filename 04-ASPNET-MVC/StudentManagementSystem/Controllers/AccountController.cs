using System.Linq;
using System.Web.Mvc;
using StudentManagementSystem.Models.Db;

namespace StudentManagementSystem.Controllers
    {
    public class AccountController : Controller
        {
        private readonly StudentManagementEntities db =
            new StudentManagementEntities();

        [HttpGet]
        public ActionResult Login()
            {
            var admin = new Admin();
            return View(admin);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Admin model)
            {
            if (string.IsNullOrWhiteSpace(model.Username)
                || string.IsNullOrWhiteSpace(model.Password))
                {
                return View(model);
                }

            var admin = db.Admins
                .Where(a => a.Username == model.Username &&
                            a.Password == model.Password)
                .FirstOrDefault();

            // LINQ query syntax:
            // from a in db.Admins
            // where a.Username == model.Username &&
            //       a.Password == model.Password
            // select a;
            // MSSQL equivalent:
            // SELECT TOP (1) *
            // FROM dbo.Admins
            // WHERE Username = @user AND [Password] = @pass;

            if (admin == null)
                {
                ModelState.AddModelError("", "Invalid login");
                return View(model);
                }

            Session.Remove("StudentID");
            Session.Remove("StudentName");
            Session["AdminID"] = admin.AdminID;
            return RedirectToAction("Index", "Enrollments");
            }

        [HttpPost]
        public ActionResult Logout()
            {
            Session.Clear();
            return RedirectToAction("Login", "Account");
            }
        }
    }