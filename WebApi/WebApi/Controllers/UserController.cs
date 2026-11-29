using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Services;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using WebApi.Models.WebApi.Models;
using Microsoft.EntityFrameworkCore;
using WebApi.DTO;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class UserController : ControllerBase
    {
        private readonly IUser _userService;
        private readonly ILogger<UserController> _logger;
        private readonly EncryptionService _encryption;

        public UserController(IUser userService, EncryptionService encryption, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
            _encryption = encryption;
        }

        [Authorize]
        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser()
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;

                _logger.LogInformation("GetUser dipanggil oleh Role: {Role}", role);


                var data = await _userService.GetUser(role ?? "");

                if (data == null || !data.Any())
                {
                    _logger.LogWarning(
                        "Data user kosong");

                    return NotFound(
                        "Data user tidak ditemukan");
                }

                _logger.LogInformation(
                    "Berhasil mengambil data user");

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
        [Authorize]
        [HttpGet("GetKaryawanByNik/{nik}")]
        public async Task<IActionResult> GetUserByNik(string nik)
        {
            var result = await _userService.GetUserByNik(nik);

            if (result == null)
                return NotFound();

            return Ok(result);

        }

        [Authorize]
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm] UpdateUserRequest request)
        {
            try
            {
                // 1. Validasi NIK
                if (string.IsNullOrWhiteSpace(request.Nik))
                {
                    return BadRequest("NIK wajib diisi.");
                }

                // 2. Ambil data user berdasarkan NIK
                var existingUser = await _userService.GetUserByNik(request.Nik);

                if (existingUser == null)
                {
                    return NotFound("Data user tidak ditemukan.");
                }

                // 3. Logging informasi update
                _logger.LogInformation(
                    "Update user dengan NIK: {Nik}, Username: {Username}, Role: {Role}, IsActive: {IsActive}",
                    request.Nik,
                    request.Username,
                    request.Role,
                    request.IsActive
                );

                // 4. Proses update user
                var update = await _userService.UpdateUser(request);

                // 5. Return response
                return Ok(new
                {
                    Message = "Data user berhasil diperbarui.",
                    Data = update
                });

            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat edit data user"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }
        }
       
    }
}