using Azure.Core;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;
using WebApi.DTO;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Models.WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KaryawanController : ControllerBase
    {
        private readonly IKaryawan _karyawanService;
        private readonly ILogger<KaryawanController> _logger;
        private readonly EncryptionService _encryption;
        private readonly Cloudinary _cloudinary;

        public KaryawanController(IKaryawan karyawanService, Cloudinary cloudinary, ILogger<KaryawanController> logger, EncryptionService encryption)
        {
            _karyawanService = karyawanService;
            _logger = logger;
            _encryption = encryption;
            _cloudinary = cloudinary;
        }

        [Authorize]
        [HttpGet("GetKaryawan")]
        public async Task<IActionResult> GetKaryawan()
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;

                _logger.LogInformation("GetKaryawan dipanggil oleh Role: {Role}", role);


                var data = await _karyawanService.GetKaryawan(role ?? "");

                if (data == null || !data.Any())
                {
                    _logger.LogWarning(
                        "Data karyawan kosong");

                    return NotFound(
                        "Data karyawan tidak ditemukan");
                }

                _logger.LogInformation(
                    "Berhasil mengambil data karyawan");

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data karyawan");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [HttpGet("Nik")]
        public async Task<IActionResult> GetNik()
        {
            try
            {
                _logger.LogInformation(
               "GetNik endpoint dipanggil");

                var nik = await _karyawanService.GetNik();
                if (nik == null)
                {
                    _logger.LogWarning(
                        "Data NIK kosong");
                    return NotFound(
                        "Data NIK tidak ditemukan");
                }
                _logger.LogInformation(
                    "Berhasil mengambil data NIK");
                return Ok(nik);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                ex,
                "Terjadi error saat mengambil data NIK");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [Authorize]
        [HttpGet("EncryptNik/{nik}")]
        public IActionResult EncryptNik(string nik)
        {
            var result =
                _encryption.Encrypt(nik);

            return Ok(new
            {
                encryptedNik = result
            });
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [Authorize]
        [HttpGet("DecryptNik/{encryptedNik}")]
        public IActionResult DecryptNik(string encryptedNik)
        {
            var nik = _encryption.Decrypt(encryptedNik);

            return Ok(new
            {
                nik = nik
            });
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddKaryawan([FromForm] Karyawan karyawan, IFormFile? photo)
        {
            try
            {
                if (photo != null && photo.Length > 0)
                {
                    // Validasi ukuran foto maksimal 1 MB
                    if (photo.Length > 1024 * 1024)
                    {
                        return BadRequest(
                            "Ukuran foto maksimal 1 MB.");
                    }

                    // Validasi ekstensi foto
                    var allowedExtensions = new[]
                    {
                        ".jpg",
                        ".jpeg",
                        ".png"
                    };

                    var extension = Path.GetExtension(
                        photo.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        return BadRequest(
                            "Format foto tidak valid.");
                    }

                    // Upload foto ke Cloudinary
                    using var stream = photo.OpenReadStream();

                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(
                            photo.FileName,
                            stream
                        ),

                        // Folder khusus ASP.NET Core
                        Folder = "karyawan-aspnet",

                        // Nama file menggunakan NIK
                        PublicId = karyawan.Nik,

                        // Mengizinkan overwrite jika file sudah ada
                        Overwrite = true,

                        // Optimasi kualitas dan format gambar
                        Transformation = new Transformation()
                            .Quality("auto")
                            .FetchFormat("auto")
                    };

                    _logger.LogInformation(
                        "Upload foto karyawan: NIK={Nik}, FileName={FileName}, Size={Size}",
                        karyawan.Nik,
                        photo.FileName,
                        photo.Length
                    );
                    var uploadResult = await _cloudinary.UploadAsync(
                        uploadParams
                    );

                    // Periksa hasil upload
                    if (uploadResult.Error != null)
                    {
                        _logger.LogError(
                             "Cloudinary upload error: {Error}",
                             uploadResult.Error.Message
                         );

                        return StatusCode(502, new
                        {
                            message = "Gagal mengupload foto baru.",
                            detail = uploadResult.Error.Message
                        });
                    }

                    // Simpan URL foto ke database
                    karyawan.Photo = uploadResult.SecureUrl.ToString();
                }

                // Simpan data karyawan
                var save = await _karyawanService
                    .CreateKaryawan(karyawan);

                return Ok(save);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat menambahkan data karyawan"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }
        }

        [Authorize]
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm] UpdateKaryawanRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Nik))
                {
                    return BadRequest("NIK wajib diisi.");
                }
                // 1. Ambil data karyawan lama
                var existingKaryawan =
                    await _karyawanService.GetKaryawanByNik(request.Nik);

                if (existingKaryawan == null)
                {
                    return NotFound("Data karyawan tidak ditemukan.");
                }
                var photo = request.PhotoFile;
                _logger.LogInformation(
                    "Update Karyawan - NIK: {Nik}, Photo: {PhotoName}, PhotoLength: {PhotoLength}",
                    request.Nik,
                    photo?.FileName ?? "NULL",
                    photo?.Length ?? 0
                );
                // Simpan URL dan Public ID foto lama
                var oldPhotoPublicId = existingKaryawan.PhotoPublicId;

                // 2. Jika ada foto baru
                if (photo != null && photo.Length > 0)
                {
                    // Validasi ukuran maksimal 1 MB
                    if (photo.Length > 1024 * 1024)
                    {
                        return BadRequest(
                            "Ukuran foto maksimal 1 MB.");
                    }

                    // Validasi ekstensi
                    var allowedExtensions = new[]
                    {
                        ".jpg",
                        ".jpeg",
                        ".png"
                    };

                    var extension = Path.GetExtension(
                        photo.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        return BadRequest(
                            "Format foto tidak valid.");
                    }

                    // 3. Upload foto baru ke Cloudinary
                    using var stream = photo.OpenReadStream();

                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(
                            photo.FileName,
                            stream
                        ),

                        Folder = "karyawan",

                        // Gunakan ID unik agar foto lama
                        // tidak tertimpa sebelum database berhasil diupdate
                        PublicId = $"{request.Nik}_{Guid.NewGuid():N}",

                        Overwrite = false,

                        Transformation = new Transformation()
                            .Quality("auto")
                            .FetchFormat("auto")
                    };

                    var uploadResult = await _cloudinary.UploadAsync(
                        uploadParams
                    );

                    // 4. Periksa hasil upload
                    if (uploadResult.Error != null)
                    {
                        var errorMessage = uploadResult.Error.Message;

                        _logger.LogError(
                            "Cloudinary Update Error: {Error}",
                            errorMessage
                        );

                        return StatusCode(502, new
                        {
                            message = "Gagal mengupload foto baru.",
                            detail = errorMessage,
                            nik = request.Nik
                        });
                    }

                    // Simpan URL dan Public ID foto baru
                    request.Photo = uploadResult.SecureUrl.ToString();

                    request.PhotoPublicId = uploadResult.PublicId;
                }

                // 5. Update data karyawan ke database
                _logger.LogInformation(
                    "Update Nik: {Nik}, Photo: {Photo}, PhotoPublicId: {PhotoPublicId}",
                    request.Nik,
                    request.Photo,
                    request.PhotoPublicId
                );

                var update = await _karyawanService.UpdateKaryawan(request);

                // 6. Setelah database berhasil diupdate,
                // hapus foto lama dari Cloudinary
                if (photo != null &&
                    photo.Length > 0 &&
                    !string.IsNullOrEmpty(oldPhotoPublicId))
                {
                    var deletionParams = new DeletionParams(
                        oldPhotoPublicId
                    );

                    var deletionResult = await _cloudinary.DestroyAsync(
                        deletionParams
                    );

                    if (deletionResult.Result != "ok")
                    {
                        _logger.LogWarning(
                            "Foto lama gagal dihapus dari Cloudinary. PublicId: {PublicId}",
                            oldPhotoPublicId
                        );
                    }
                }

                return Ok(update);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat edit data karyawan"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Delete/{nik}")]
        public async Task<IActionResult> Delete(string nik)
        {
            try
            {
                _logger.LogInformation(
                "DeleteKaryawan endpoint dipanggil");

                var delete = await _karyawanService.DeleteKaryawan(nik);
                if (!delete)
                {
                    _logger.LogWarning(
                        "Gagal menghapus data karyawan");
                    return BadRequest(
                        "Gagal menghapus data karyawan");
                }
                _logger.LogInformation(
                    "Berhasil menghapus data karyawan");
                return Ok(new
                {
                    success = true,
                    message = "Data karyawan berhasil dihapus"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
               ex,
               "Terjadi error saat menghapus data karyawan");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize]
        [HttpGet("GetKaryawanByNik/{nik}")]
        public async Task<IActionResult> GetKaryawanByNik(string nik)
        {
            var result = await _karyawanService.GetKaryawanByNik(nik);

            if (result == null)
                return NotFound();

            return Ok(result);

        }
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
                {
                    try
                    {
                        _logger.LogInformation("Proses Login");

                        var login = await _karyawanService.Login(request);

                        if (string.IsNullOrWhiteSpace(login.Token))
                        {
                            return Unauthorized(new
                            {
                                message = "Token JWT gagal dibuat."
                            });
                        }

                        Response.Cookies.Append("access_token", login.Token,
                            new CookieOptions
                            {
                                HttpOnly = true,
                                Secure = true,
                                SameSite = SameSiteMode.None,
                                Expires = DateTimeOffset.UtcNow.AddHours(1),
                                Path = "/"
                            });

                        return Ok(new
                        {
                            login.Nik,
                            login.Username,
                            login.Role,
                            login.Token
                        });
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        _logger.LogWarning(ex, "Login ditolak: akun tidak aktif.");

                        return StatusCode(403, new
                        {
                            message = ex.Message
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Terjadi error saat login user");

                        return StatusCode(500, new
                        {
                            message = "Internal Server Error"
                        });
                    }
                }

       
        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("access_token", new CookieOptions
            {
                Path = "/",
                Secure = true,
                SameSite = SameSiteMode.None
            });
            return Ok(new
            {
                message = "Logout berhasil."
            });
        }
        [Authorize]
        [HttpGet("Me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                Nik = User.FindFirst("Nik")?.Value,
                Username = User.FindFirst(ClaimTypes.Name)?.Value,
                Role = User.FindFirst(ClaimTypes.Role)?.Value
            });
        }

    }
}
