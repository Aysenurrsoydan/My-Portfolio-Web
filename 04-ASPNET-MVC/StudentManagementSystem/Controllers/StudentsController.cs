using System.Web.Mvc;
using StudentManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem.Controllers
    {
    public class StudentsController : Controller
        {
        public ActionResult Details(int id)
            {
            var students = new[]
                {
                new Student { Id = 1, FullName = "Ayse Yilmaz", Department = "Software Engineering", Year = 2 },
                new Student { Id = 2, FullName = "Mehmet Kaya", Department = "Computer Engineering", Year = 3 },
                new Student { Id = 3, FullName = "Elif Demir", Department = "Electrical Engineering", Year = 1 }
                };

            var selected = students.FirstOrDefault(s => s.Id == id);
            if (selected == null)
                {
                return HttpNotFound();
             
               }

            return View(selected);
            }
        public ActionResult Index()
            {
            var students = new List<Student>
                {
                new Student { Id = 1, FullName = "Ayse Yilmaz", Department = "Software Engineering", Year = 2 },
                new Student { Id = 2, FullName = "Mehmet Kaya", Department = "Computer Engineering", Year = 3 },
                new Student { Id = 3, FullName = "Elif Demir", Department = "Electrical Engineering", Year = 1 }
                };

            return View(students);
            }
        }
    }