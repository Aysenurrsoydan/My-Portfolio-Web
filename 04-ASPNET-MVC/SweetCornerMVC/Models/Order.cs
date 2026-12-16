using System.ComponentModel.DataAnnotations;

namespace SweetCornerMVC.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }

        [Display(Name = "Customer name")]
        [Required(ErrorMessage = "Enter your name.")]
        [StringLength(60)]
        public string CustomerName { get; set; }

        [Display(Name = "Product")]
        [Required(ErrorMessage = "Choose a product.")]
        public string ProductName { get; set; }

        [Range(1, 20, ErrorMessage = "Enter 1 to 20.")]
        public int Quantity { get; set; }

        [Display(Name = "Delivery address")]
        [Required(ErrorMessage = "Enter an address.")]
        [StringLength(150)]
        public string Address { get; set; }

        public bool IsGift { get; set; }
    }
}