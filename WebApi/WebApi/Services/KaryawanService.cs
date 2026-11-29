using Azure.Core;
using BCrypt.Net;
using Microsoft.AspNetCore.Http.HttpResults;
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
    public class KaryawanService : IKaryawan
    {
        private readonly AppDbContext _context;
        private readonly ILogger<KaryawanService> _logger;
        private readonly EncryptionService _encryption;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public KaryawanService(AppDbContext context, ILogger<KaryawanService> logger, EncryptionService encryption, JwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _logger = logger;
            _encryption = encryption;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<string> GetNik()
        {
            try
            {
                var nik = _context.Karyawan
               .OrderByDescending(x => x.Nik)
               .Select(x => x.Nik)
               .FirstOrDefault();

                string tahun = DateTime.Now.Year.ToString();
                string nikBaru;

                // Jika belum ada data
                if (string.IsNullOrEmpty(nik))
                {
                    nikBaru = tahun + "000001";
                }
                else
                {
                    // Ambil 6 digit terakhir
                    int nomorUrut = int.Parse(nik.Substring(4, 6));

                    // Tambah 1
                    nomorUrut++;

                    // Format otomatis jadi 6 digit
                    nikBaru = tahun + nomorUrut.ToString("D6");
                }
                return nikBaru;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching NIK: {ex.Message}");
                throw;
            }
        }

        public async Task<Karyawan> CreateKaryawan(Karyawan karyawan)
        {
            if (string.IsNullOrWhiteSpace(karyawan.Nama))
            {
                throw new ArgumentException(
                    "Nama karyawan wajib diisi.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.Karyawan.AddAsync(karyawan);

                var user = new Users
                {
                    Nik = karyawan.Nik,
                    Username = karyawan.Nama.Replace(" ", "").ToLowerInvariant(),
                    Password = BCrypt.Net.BCrypt.HashPassword("12345678"),
                    Role = "Staff",
                    IsActive = true,
                    CreatedOn = DateTime.Now
                };

                await _context.Users.AddAsync(user);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return karyawan;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<bool> DeleteKaryawan(string nik)
        {
            try
            {
                var karyawan = await _context.Karyawan
               .Include(x => x.User)
               .FirstOrDefaultAsync(x => x.Nik == nik);

                if (karyawan == null)
                {
                    return false;
                }

                if (karyawan.User != null)
                {
                    karyawan.User.IsActive = false;
                    _context.Users.Update(karyawan.User);
                }

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error DeleteCustomer");

                throw;

            }
            
        }
        public async Task<IEnumerable<Karyawan>> GetKaryawan(string? role)
        {
            try
            {
                var query = _context.Karyawan
                    .Include(x => x.User)
                    .AsQueryable();//linq

                // STAFF hanya melihat user aktif
                if (role == "Staff")
                {
                    query = query.Where(
                        x => x.User != null &&
                             x.User.IsActive);
                }

                // ADMIN melihat semua
                // termasuk IsActive = false

                return await query
                    .OrderBy(x => x.Nik)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error GetAllKaryawan");

                throw;
            }
        }
        public async Task<Karyawan?> GetKaryawanByNik(string nik)
        {
            try
            {
                var data = await _context.Karyawan
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Nik == nik);

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching karyawan data by NIK: {ex.Message}");
                throw;
            }
        }

        
        public async Task<Karyawan> UpdateKaryawan(UpdateKaryawanRequest request)
        {
            try
            {
                var data = await _context.Karyawan
                    .Include(x => x.User)
                    .FirstOrDefaultAsync(x => x.Nik == request.Nik);

                if (data == null)
                    throw new Exception("Data karyawan tidak ditemukan");

                // Update data karyawan
                data.Nama = request.Nama;
                data.JenisKelamin = request.JenisKelamin;
                data.TempatLahir = request.TempatLahir;
                data.TanggalLahir = request.TanggalLahir;
                data.Status = request.Status;
                data.Alamat = request.Alamat;
                data.Email = request.Email;
                data.NoTelp = request.NoTelp;

                // Update foto jika ada foto baru
                if (!string.IsNullOrWhiteSpace(request.Photo))
                {
                    data.Photo = request.Photo;
                    data.PhotoPublicId = request.PhotoPublicId;
                }

                // Update data user
                var user = data.User;

                if (user == null)
                    throw new Exception("Data user tidak ditemukan");

                // Password hanya berubah jika diisi
                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(
                        request.Password
                    );
                }

                // Update status aktif
                user.IsActive = request.IsActive;

                await _context.SaveChangesAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error UpdateKaryawan");
                throw;
            }
        }
        public async Task<LoginResponse> Login(LoginRequest request)
        {
            try
            {
                // Cari user berdasarkan NIK
                var user = await _context.Users
                    .FirstOrDefaultAsync(x => x.Nik == request.Nik);

                if (user == null)
                    throw new Exception("NIK tidak ditemukan.");

                if (!user.IsActive)
                {
                    throw new UnauthorizedAccessException(
                        "Akun Anda tidak aktif. Hubungi Administrator."
                    );
                }

                // Verifikasi password
                if (!BCrypt.Net.BCrypt.Verify(
                        request.Password,
                        user.Password))
                {
                    throw new Exception("Password salah.");
                }

                // Cek user aktif
                if (!user.IsActive)
                    throw new Exception("User tidak aktif.");

                // Update LastLogin
                user.LastLogin = DateTime.Now;

                await _context.SaveChangesAsync();

                // Generate JWT berdasarkan user yang berhasil login
                var token = _jwtTokenGenerator.GenerateToken(
                    user.Nik,
                    user.Username,
                    user.Role);

                return new LoginResponse
                {
                    Nik = user.Nik,
                    Username = user.Username,
                    Role = user.Role,
                    Token = token
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Login User");
                throw;
            }
        }

    }
}
