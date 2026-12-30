namespace StudentManagementSystem.ViewModels
    {
    public class EnrollmentViewModel
        {
        public int EnrollmentID { get; set; }
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public string CourseImagePath { get; set; }
        public int Months { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        }
    }