namespace WebApi.DTO
{
    //Dto untuk update data karyawan
    public class UpdateKaryawanRequest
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
        public IFormFile? PhotoFile { get; set; }
        public bool IsActive { get; set; }
        public string? Password { get; set; }
    }
}
