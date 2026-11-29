using System.ComponentModel.DataAnnotations;
namespace WebApi.Models
{
    public class Product
    {
        [Key]
        public string? ProductId { get; set; }
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(150)]
        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? Description { get; set; }

        [MaxLength(500)]
        public string? Photo { get; set; }

        public string? PhotoPublicId { get; set; }

        public bool IsActive { get; set; } = true;

        public Category Category { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }


        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
    }
}
