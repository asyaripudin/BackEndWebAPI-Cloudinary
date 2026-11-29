namespace WebApi.DTO
{
    public class UpdateProductRequest
    {
        public string? ProductId { get; set; }
        public string? ProductName { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Description { get; set; }
        public string? Photo { get; set; }
        public string? PhotoPublicId { get; set; }
        public IFormFile? PhotoFile { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}
