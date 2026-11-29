using System.ComponentModel.DataAnnotations;
namespace WebApi.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public string ProductId { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal SubTotal { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Relasi Order
        public Order? Order { get; set; }
        // Relasi Product
        public Product? Product { get; set; }
    }
}
