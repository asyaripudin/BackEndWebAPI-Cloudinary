using WebApi.DTO;
using WebApi.Models.WebApi.Models;
namespace WebApi.Models
{
    public interface IUser
    {
        Task<IEnumerable<UsersResponse>> GetUser(string role);
        Task<Users?> GetUserByNik(string nik);
        Task <Users> UpdateUser(UpdateUserRequest request);
    }
}