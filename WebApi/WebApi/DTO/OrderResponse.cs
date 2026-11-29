namespace WebApi.DTO
{
    public class OrderResponse
    {
        public int OrderId { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? CustomerId { get; set; }
        public DateTime TransactionDate { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VatRate { get; set; }
        public decimal VatAmount { get; set; }
        public decimal GrandTotal { get; set; }

        public string? PaymentMethod { get; set; }
        public string? OrderStatus { get; set; }
        public string? PaymentStatus { get; set; }
        public bool IsActive { get; set; }

        public List<OrderDetailResponse> OrderDetails { get; set; }
    }
}
