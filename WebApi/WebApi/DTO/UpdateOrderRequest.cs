using System.ComponentModel.DataAnnotations;

namespace WebApi.DTO
{
    public class UpdateOrderRequest
    {
        public int OrderId { get; set; }

        public string? InvoiceNumber { get; set; }

        public string? CustomerId { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal VATRate { get; set; }

        public decimal VATAmount { get; set; }

        public decimal GrandTotal { get; set; }

        public string? PaymentMethod { get; set; }

        public string OrderStatus { get; set; } = "Pending";

        public string PaymentStatus { get; set; } = "Unpaid";
        public bool IsActive { get; set; }
    }
}
