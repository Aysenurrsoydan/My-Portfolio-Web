using System;

namespace SweetCornerMVC.ViewModels
    {
    // Display model combining Order, Customer, and Product fields for Admin Orders view
    public class OrderViewModel
        {
        public int OrderID { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        public DateTime OrderDate { get; set; }
        }
    }