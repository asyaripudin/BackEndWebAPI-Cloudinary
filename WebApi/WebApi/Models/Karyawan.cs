using WebApi.Models.WebApi.Models;

namespace WebApi.Models
{
    public class Karyawan
    {
        public string? Nik { get; set; }
        public string? Nama { get; set; }
        public string? JenisKelamin { get; set; }
        public string? TempatLahir { get; set; }
        public DateTime? TanggalLahir { get; set; }
        public string? Status { get; set; }
        public string? Alamat { get; set; }
        public string? Email { get; set; }
        public string? NoTelp { get; set; }
        public string? Photo { get; set; }
        public string? PhotoPublicId { get; set; }

        // Navigation Property
        public Users? User { get; set; }
    }
}
