namespace SweetCornerMVC.Models
    {
    public class CartItemViewModel
        {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal LineTotal
            {
            get { return Price * Quantity; }
            }
        }
    }