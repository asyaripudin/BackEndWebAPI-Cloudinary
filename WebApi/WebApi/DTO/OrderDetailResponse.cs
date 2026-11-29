namespace WebApi.DTO
{
    public class OrderDetailResponse
    {
        public int OrderDetailId { get; set; }
        public string? ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Qty { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
