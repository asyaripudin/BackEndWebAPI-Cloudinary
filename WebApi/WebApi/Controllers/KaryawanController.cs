using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AllowAnonymous]
    public class KaryawanController : ControllerBase
    {
        private readonly IKaryawan _karyawanService;
        private readonly ILogger<KaryawanController> _logger;
        private readonly EncryptionService _encryption;

        public KaryawanController(IKaryawan karyawanService, ILogger<KaryawanController> logger, EncryptionService encryption)
        {
            _karyawanService = karyawanService;
            _logger = logger;
            _encryption = encryption;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("token")]
        public IActionResult GetToken()
        {
            var token = JwtTokenGenerator.GenerateToken();

            return Ok(token);
        }

        //[Authorize]
        [HttpGet("GetKaryawan")]
        public async Task<IActionResult> GetKaryawan()
        {
            try
            {
                _logger.LogInformation(
               "GetKaryawan endpoint dipanggil");
                var token = JwtTokenGenerator.GenerateToken();

                var data = await _karyawanService.GetAllKaryawan(token);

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
                var token = JwtTokenGenerator.GenerateToken();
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
        public async Task<IActionResult> AddKaryawan(
        [FromForm] Karyawan karyawan,IFormFile? photo)
        {
            try
            {
                if (photo != null && photo.Length > 0)
                {

                    if (photo.Length > 1024 * 1024)
                    {
                        return BadRequest(
                            "Ukuran foto maksimal 1 MB.");
                    }


                    var allowedExtensions = new[]
                    {
                        ".jpg",
                        ".jpeg",
                        ".png",
                        ".gif",
                        "tif"
                    };


                    var extension =
                        Path.GetExtension(photo.FileName)
                        .ToLower();


                    if (!allowedExtensions.Contains(extension))
                    {
                        return BadRequest(
                            "Format foto tidak valid.");
                    }


                    var uploadPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "uploads");


                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }


                    var fileName =
                        $"{karyawan.Nik}{extension}";


                    var filePath =
                        Path.Combine(uploadPath, fileName);


                    using var stream =
                        new FileStream(
                            filePath,
                            FileMode.Create);


                    await photo.CopyToAsync(stream);


                    karyawan.Photo = fileName;
                }

                var token = JwtTokenGenerator.GenerateToken();
                var save =
                    await _karyawanService
                    .CreateKaryawan(karyawan);


                return Ok(save);

            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat menambahkan data karyawan");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }
        //public async Task<IActionResult> AddKaryawan([FromForm] Karyawan karyawan,IFormFile? photo)
        //{
        //    try
        //    {
        //        if (photo != null && photo.Length > 0)
        //        {
        //            var uploadPath = Path.Combine(
        //                Directory.GetCurrentDirectory(),
        //                "wwwroot",
        //                "uploads");

        //            if (!Directory.Exists(uploadPath))
        //                Directory.CreateDirectory(uploadPath);

        //            var extension = Path.GetExtension(photo.FileName);
        //            var fileName = $"{karyawan.Nik}{extension}";

        //            var filePath = Path.Combine(uploadPath, fileName);

        //            using var stream = new FileStream(filePath, FileMode.Create);
        //            await photo.CopyToAsync(stream);

        //            karyawan.Photo = fileName;
        //        }
        //        var token = JwtTokenGenerator.GenerateToken();
        //        var save = await _karyawanService.CreateKaryawan(karyawan);
        //        return Ok(save);

        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(
        //        ex,
        //        "Terjadi error saat menambahkan data karyawan");
        //        return StatusCode(
        //            500,
        //            "Internal Server Error");
        //    }
        //}

        [Authorize]
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm] UpdateKaryawanRequest request, IFormFile? photo)
        {
            try
            {
                if (photo != null)
                {
                    var fileName = request.Nik + Path.GetExtension(photo.FileName);

                    var path = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/uploads",
                        fileName
                    );

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }

                    request.Photo = fileName;

                }
                _logger.LogInformation("Update Nik: {Nik}, Photo: {Photo}",
                
                request.Nik,request.Photo);

                var update = await _karyawanService.UpdateKaryawan(request);
                return Ok(update);
            }
            catch (Exception ex)
            {
                _logger.LogError(
               ex,
               "Terjadi error saat edit data karyawan");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Delete/{nip}")]
        public async Task<IActionResult> Delete(string nip)
        {
            try
            {
                _logger.LogInformation(
                "DeleteKaryawan endpoint dipanggil");
                var token = JwtTokenGenerator.GenerateToken();
                var delete = await _karyawanService.DeleteKaryawan(nip);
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
        [HttpGet("GetKaryawanByNik/{nik}")]
        public async Task<IActionResult> GetKaryawanByNik(string nik)
        {
            var result = await _karyawanService.GetKaryawanByNik(nik);

            if (result == null)
                return NotFound();

            return Ok(result);

        }

        [AllowAnonymous]
        [HttpPost("Login/{nik}/{password}")]
        public async Task<IActionResult> Login(string nik, string password)
        {
            try
            {
                _logger.LogInformation("Proses Login");

                var token = JwtTokenGenerator.GenerateToken();

                var request = new LoginRequest
                {
                    Nik = nik,
                    Password = password
                };

                var login = await _karyawanService.Login(request, token);

                return Ok(login);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Terjadi error saat login user");
                return StatusCode(500, "Internal Server Error");
            }
        }
        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new
            {
                message = "Logout berhasil. Silakan hapus token JWT di client."
            });
        }
        //[HttpPost("Upload")]
        //public async Task<IActionResult> Upload(IFormFile file, [FromForm] string nik)
        //{
        //    _logger.LogInformation("Upload endpoint dipanggil");
        //    if (file == null || file.Length == 0)
        //    {
        //        return BadRequest("File tidak ditemukan.");
        //    }

        //    var result = await _karyawanService.UploadFile(file, nik);

        //    if (!result.Success)
        //    {
        //        return StatusCode(500, result.Message);
        //    }

        //    return Ok(result);
        //}
    }
}
