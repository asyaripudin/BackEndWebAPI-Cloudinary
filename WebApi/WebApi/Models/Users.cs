using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Text.Json.Serialization;
using WebApi.Models;

namespace WebApi.Models
{
    using System.Text.Json.Serialization;

    namespace WebApi.Models
    {
        public class Users
        {
            public string? Nik { get; set; }
            public string? Username { get; set; }
            public string? Password { get; set; }
            public string? Role { get; set; }
            public bool IsActive { get; set; }
            public DateTime? LastLogin { get; set; }
            public DateTime CreatedOn { get; set; }

            // Navigation Property
            [JsonIgnore]
            public Karyawan? Karyawan { get; set; }
        }
    }
}
