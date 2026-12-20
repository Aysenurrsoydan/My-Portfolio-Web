using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }
        public int Year { get; set; }
    }
}