using System.ComponentModel.DataAnnotations;

namespace WebApi.DTO
{
    public class UpdateOrderDetailRequest
    {
        public int OrderDetailId { get; set; }

        public int OrderId { get; set; }

        public string ProductId { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal SubTotal { get; set; }

        public bool IsActive { get; set; }
    }
}
