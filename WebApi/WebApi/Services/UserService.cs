using Microsoft.EntityFrameworkCore;
using WebApi.Controllers;
using WebApi.DTO;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Models.WebApi.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApi.Services
{
    public class UserService : IUser
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UserService> _logger;
        private readonly EncryptionService _encryption;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public UserService(
            AppDbContext context,
            ILogger<UserService> logger,
            EncryptionService encryption,
            JwtTokenGenerator jwtTokenGenerator)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _encryption = encryption ?? throw new ArgumentNullException(nameof(encryption));
            _jwtTokenGenerator = jwtTokenGenerator ?? throw new ArgumentNullException(nameof(jwtTokenGenerator));
        }

        public async Task<IEnumerable<UsersResponse>> GetUser(string role)
        {
            try
            {
                var query = _context.Users.AsQueryable();

                // Filter berdasarkan Role jika parameter diisi
                if (!string.IsNullOrWhiteSpace(role))
                {
                    query = query.Where(x => x.Role == role);
                }

                var data = await query
                    .OrderBy(x => x.Username)
                    .Select(x => new UsersResponse
                    {
                        Nik = x.Nik,
                        Username = x.Username,
                        Role = x.Role,
                        IsActive = x.IsActive,
                        LastLogin = x.LastLogin,
                        CreatedOn = x.CreatedOn
                    })
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error mengambil data Users");
                throw;
            }
        }

        public async Task<Users?> GetUserByNik(string nik)
        {
            try
            {
                var data = await _context.Users
                .FirstOrDefaultAsync(x => x.Nik == nik);

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching karyawan data by NIK: {ex.Message}");
                throw;
            }
        }

        public async Task<Users> UpdateUser(UpdateUserRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Nik))
                    throw new ArgumentException("NIK wajib diisi.");

                var user = await _context.Users
                    .FirstOrDefaultAsync(x => x.Nik == request.Nik);

                if (user == null)
                    throw new Exception("Data user tidak ditemukan.");

                // Update Username
                if (!string.IsNullOrWhiteSpace(request.Username))
                {
                    user.Username = request.Username;
                }

                // Update Password hanya jika diisi
                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(
                        request.Password
                    );
                }

                // Update Role
                if (!string.IsNullOrWhiteSpace(request.Role))
                {
                    user.Role = request.Role;
                }

                // Update status aktif
                user.IsActive = request.IsActive;

                await _context.SaveChangesAsync();

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error Update User dengan NIK: {Nik}",
                    request.Nik
                );

                throw;
            }
        }
    }
}