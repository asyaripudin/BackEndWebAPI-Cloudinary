using CloudinaryDotNet.Actions;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
namespace WebApi.Models
{
    public class Customer
    {
        [Key]
        public string? CustomerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        [JsonIgnore]
        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}
