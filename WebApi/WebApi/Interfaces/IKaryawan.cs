using WebApi.DTO;
using WebApi.Models;

namespace WebApi.Interfaces
{
    public interface IKaryawan
    {
            Task<IEnumerable<Karyawan>> GetKaryawan(string role);
            Task<Karyawan?> GetKaryawanByNik(string nik);
            Task<string> GetNik();
            Task<Karyawan> CreateKaryawan(Karyawan karyawan);
            Task <Karyawan> UpdateKaryawan(UpdateKaryawanRequest request);
            Task<bool> DeleteKaryawan(string nik);
            Task<LoginResponse> Login(LoginRequest request);            
    }
}
