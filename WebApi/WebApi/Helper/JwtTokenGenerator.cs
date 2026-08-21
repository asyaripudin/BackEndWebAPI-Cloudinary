using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace WebApi.Helper
{
    public class JwtTokenGenerator
    {
        private readonly IConfiguration _configuration;
        public JwtTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(string? nik,string? username,string? role)
        {
           
            
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.Name,
                    username ?? ""),

                new Claim(
                    ClaimTypes.Role,
                    role ?? ""),

                new Claim(
                    "Nik",
                    nik ?? "")  
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "WebApi",
                audience: "WebApiUser",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
        //public static string GenerateToken()
        //{
        //    var key = new SymmetricSecurityKey(
        //        Encoding.UTF8.GetBytes(
        //            "INI_SECRET_KEY_MINIMAL_32_CHARACTER"));

        //    var creds = new SigningCredentials(
        //        key,
        //        SecurityAlgorithms.HmacSha256);

        //    var claims = new[]
        //    {
        //    new Claim(ClaimTypes.Name, "admin"),
        //    new Claim(ClaimTypes.Role, "Admin")
        //};

        //    var token = new JwtSecurityToken(
        //        issuer: "WebApi",
        //        audience: "WebApiUser",
        //        claims: claims,
        //        expires: DateTime.Now.AddHours(1),
        //        signingCredentials: creds);

        //    return new JwtSecurityTokenHandler()
        //        .WriteToken(token);
        //}
    }
}
