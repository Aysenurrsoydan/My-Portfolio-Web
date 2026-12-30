namespace StudentManagementSystem.ViewModels
    {
    public class EnrollmentStatsViewModel
        {
        public int TotalEnrollments { get; set; }
        public int PendingEnrollments { get; set; }
        public int PreparingEnrollments { get; set; }
        public int CompletedEnrollments { get; set; }
        public int CancelledEnrollments { get; set; }
        }
    }