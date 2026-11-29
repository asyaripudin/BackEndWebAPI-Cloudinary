using System.ComponentModel.DataAnnotations;
namespace WebApi.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public string? InvoiceNumber { get; set; }

        public string? CustomerId { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public decimal TotalAmount { get; set; }

        public decimal Discount {  get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal VATRate { get; set; } 

        public decimal VATAmount { get; set; }

        public decimal GrandTotal { get; set; }

        public string? PaymentMethod { get; set; }

        [MaxLength(30)]
        public string OrderStatus { get; set; } = "Pending";

        [MaxLength(30)]
        public string PaymentStatus { get; set; } = "Unpaid";

        [Required]
        public bool IsActive { get; set; } = true;

        // Relasi Customer
        public Customer? Customer { get; set; }

        // Relasi OrderDetails
        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
    }
}
