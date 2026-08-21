namespace WebApi.Models
{
    //LoginDto untuk login user
    public class LoginRequest
    {
        public string? Nik { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }
        public string? Token { get; set; }
    }
}
