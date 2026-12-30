using System;
using System.Linq;
using System.Security.Cryptography;
using System.Web.Mvc;
using StudentManagementSystem.Models.Db;

namespace StudentManagementSystem.Controllers
    {
    public class StudentAccountController : Controller
        {
        private readonly StudentManagementEntities db =
            new StudentManagementEntities();

        [HttpGet]
        public ActionResult SignIn()
            {
            return View();
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignIn(string email, string password)
            {
            var student = AuthenticateStudent(email, password);
            if (student == null)
                {
                ModelState.AddModelError("", "Invalid email or password.");
                ViewBag.Email = email;
                return View();
                }

            Session.Remove("AdminID");
            Session["StudentID"] = student.StudentID;
            Session["StudentName"] = student.StudentName;
            return RedirectToAction("Index", "Catalog");
            }

        [HttpGet]
        public ActionResult SignUp()
            {
            return View(new Student());
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignUp(Student student, string password, string confirmPassword)
            {
            if (student == null)
                {
                student = new Student();
                }

            string name = (student.StudentName ?? "").Trim();
            string city = (student.City ?? "").Trim();
            string email = (student.Email ?? "").Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(name))
                {
                ModelState.AddModelError("StudentName", "Student name is required.");
                }
            if (string.IsNullOrWhiteSpace(city))
                {
                ModelState.AddModelError("City", "City is required.");
                }
            if (string.IsNullOrWhiteSpace(email))
                {
                ModelState.AddModelError("Email", "Email is required.");
                }
            else if (db.Students.Any(s => s.Email == email))
                {
                ModelState.AddModelError("Email", "This email is already registered.");
                }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                {
                ModelState.AddModelError("", "Password must be at least 6 characters.");
                }
            else if (password != confirmPassword)
                {
                ModelState.AddModelError("", "Passwords do not match.");
                }

            if (!ModelState.IsValid)
                {
                student.StudentName = name;
                student.City = city;
                student.Email = email;
                return View(student);
                }

            var newStudent = new Student
                {
                StudentName = name,
                City = city,
                Email = email,
                PasswordHash = HashPassword(password)
                };

            db.Students.Add(newStudent);
            db.SaveChanges();

            return RedirectToAction("SignIn");
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignOut()
            {
            Session.Clear();
            return RedirectToAction("Index", "Catalog");
            }

        private Student AuthenticateStudent(string email, string password)
            {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                return null;
                }

            string normalizedEmail = email.Trim().ToLowerInvariant();
            var student = db.Students.FirstOrDefault(s => s.Email == normalizedEmail);
            if (student == null || !VerifyPassword(password, student.PasswordHash))
                {
                return null;
                }

            return student;
            }

        private static string HashPassword(string password)
            {
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
                {
                rng.GetBytes(salt);
                }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000))
                {
                byte[] hash = pbkdf2.GetBytes(32);
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
                }
            }

        private static bool VerifyPassword(string password, string storedHash)
            {
            if (string.IsNullOrEmpty(storedHash))
                {
                return false;
                }

            string[] parts = storedHash.Split(':');
            if (parts.Length != 2)
                {
                return false;
                }

            byte[] salt;
            byte[] expectedHash;
            try
                {
                salt = Convert.FromBase64String(parts[0]);
                expectedHash = Convert.FromBase64String(parts[1]);
                }
            catch (FormatException)
                {
                return false;
                }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000))
                {
                byte[] actualHash = pbkdf2.GetBytes(expectedHash.Length);
                if (actualHash.Length != expectedHash.Length)
                    {
                    return false;
                    }

                int diff = 0;
                for (int i = 0; i < actualHash.Length; i++)
                    {
                    diff |= actualHash[i] ^ expectedHash[i];
                    }
                return diff == 0;
                }
            }
        }
    }