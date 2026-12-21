using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
    {
    public class Enrollment
        {
        public int EnrollmentID { get; set; }

        public int StudentID { get; set; }

        [Display(Name = "Student name")]
        [Required(ErrorMessage = "Enter your name.")]
        [StringLength(60)]
        public string StudentName { get; set; }

        [Display(Name = "Course")]
        [Required(ErrorMessage = "Choose a course.")]
        public string CourseName { get; set; }

        [Range(1, 20, ErrorMessage = "Enter 1 to 20.")]
        public int Months { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "Enter an address.")]
        [StringLength(150)]
        public string Address { get; set; }

        public bool IsScholarship { get; set; }
        }
    }