using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WebApi.Controllers;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Models.WebApi.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;
using BCrypt.Net;

namespace WebApi.Services
{
    public class KaryawanService : IKaryawan
    {
        private readonly AppDbContext _context;
        private readonly ILogger<KaryawanService> _logger;
        private readonly EncryptionService _encryption;

        public KaryawanService(AppDbContext context, ILogger<KaryawanService> logger, EncryptionService encryption)
        {
            _context = context;
            _logger = logger;
            _encryption = encryption;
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
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.Karyawan.AddAsync(karyawan);

                var user = new Users
                {
                    Nik = karyawan.Nik,
                    Username = karyawan?.Nama?.Replace(" ", "").ToLower(),      // atau Email, sesuai kebutuhan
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

        public async Task<IEnumerable<Karyawan>> GetAllKaryawan(string token)
        {
            
            try
            {
                return await _context.Karyawan
                .Include(x => x.User)
                .Where(x => x.User != null && x.User.IsActive)
                .OrderBy(x => x.Nik)
                .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching karyawan data: {ex.Message}");

                return new List<Karyawan>();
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

                data.Nama = request.Nama;
                data.JenisKelamin = request.JenisKelamin;
                data.TempatLahir = request.TempatLahir;
                data.TanggalLahir = request.TanggalLahir;
                data.Status = request.Status;
                data.Alamat = request.Alamat;
                data.Email = request.Email;
                data.NoTelp = request.NoTelp;

                var user = await _context.Users.FirstOrDefaultAsync(x => x.Nik == request.Nik);

                if (user == null)
                {
                    _logger.LogError(
                        "Data user tidak ditemukan. NIK: {Nik}",
                        request.Nik);

                    throw new Exception("Data user tidak ditemukan");
                }

                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    
                    user.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);
                }

                // Update photo jika ada foto baru
                if (!string.IsNullOrEmpty(request.Photo))
                {
                    data.Photo = request.Photo;
                }

                if (data.User != null)
                {
                    data.User.IsActive = request.IsActive;
                }

                await _context.SaveChangesAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error UpdateKaryawan");
                throw;
            }
        }
        public async Task<LoginRequest> Login(LoginRequest request, string token)
        {
            try
            {
                // Cari user berdasarkan NIK saja
                var user = await _context.Users
                    .FirstOrDefaultAsync(x => x.Nik == request.Nik);

                if (user == null)
                    throw new Exception("NIK tidak ditemukan.");

                // Verifikasi password
                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                    throw new Exception("Password salah.");

                // Update LastLogin
                user.LastLogin = DateTime.Now;

                await _context.SaveChangesAsync();

                // Jika berhasil
                return new LoginRequest
                {
                    Nik = user.Nik,
                    Password = null,   // Jangan mengembalikan password ke client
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
        //public async Task<UploadResult> UploadFile(IFormFile file, string nik)
        //{
        //    try
        //    {
        //        var folder = Path.Combine(
        //            Directory.GetCurrentDirectory(),
        //            "wwwroot",
        //            "uploads");

        //        if (!Directory.Exists(folder))
        //        {
        //            Directory.CreateDirectory(folder);
        //        }

        //        var extension = Path.GetExtension(file.FileName);
        //        var fileName = $"{nik}{extension}";

        //        var filePath = Path.Combine(folder, fileName);
        //        _logger.LogInformation(filePath);
        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await file.CopyToAsync(stream);
        //        }

        //        return new UploadResult
        //        {
        //            Success = true,
        //            FileName = fileName,
        //            Url = $"/uploads/{fileName}",
        //            Message = "Upload berhasil"
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error UploadFile");

        //        return new UploadResult
        //        {
        //            Success = false,
        //            Message = ex.Message
        //        };
        //    }
        //}

    }
}
