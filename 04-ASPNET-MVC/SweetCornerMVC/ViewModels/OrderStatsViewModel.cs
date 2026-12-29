namespace SweetCornerMVC.ViewModels
    {
    // Summary counts shown on the Admin Dashboard
    public class OrderStatsViewModel
        {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int PreparingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        }
    }