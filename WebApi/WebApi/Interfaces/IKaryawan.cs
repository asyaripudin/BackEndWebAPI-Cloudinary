using WebApi.Models;

namespace WebApi.Interfaces
{
    public interface IKaryawan
    {
           
            Task<IEnumerable<Karyawan>> GetAllKaryawan(string token);
            Task<Karyawan> GetKaryawanByNik(string nik);
            Task<string> GetNik();
            Task<Karyawan> CreateKaryawan(Karyawan karyawan);
            Task <Karyawan> UpdateKaryawan(UpdateKaryawanRequest request);
            Task<bool> DeleteKaryawan(string nik);
            Task<LoginRequest> Login(LoginRequest request, string token);
            //Task<UploadResult> UploadFile(IFormFile file, string nik);
    }
}
