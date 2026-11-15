namespace WebApi.Models
{
    public class UsersResponse
    {
        public string? Nik { get; set; }
        public string? Username { get; set; }
        public string? Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
