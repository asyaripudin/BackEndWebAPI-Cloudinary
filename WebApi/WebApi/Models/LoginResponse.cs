namespace WebApi.Models
{
    public class LoginResponse
    {
        public string? Nik { get; set; }
        public string? Username { get; set; }
        public string? Role { get; set; }
        public string? Token { get; set; }
    }
}
