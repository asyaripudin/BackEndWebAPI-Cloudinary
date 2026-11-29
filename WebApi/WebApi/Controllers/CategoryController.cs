using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.DTO;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CustomerService> _logger;
        private readonly ICategory _category;

        public CategoryController(AppDbContext context, ILogger<CustomerService> logger, ICategory category)
        {
            _context = context;
            _logger = logger;
            _category = category;
        }

        [Authorize]
        [HttpGet("GetCategory")]
        public async Task<IActionResult> GetCategory()
        {
            try
            {
                _logger.LogInformation("Panggil GetAllCategory");
                var data = await _category.GetAllCategory();

                if (data == null || !data.Any())
                {
                    _logger.LogWarning(
                        "Data category kosong");

                    return NotFound(
                        "Data category tidak ditemukan");
                }

                _logger.LogInformation(
                    "Berhasil mengambil data category");

                return Ok(data);

            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data category");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }
        [Authorize]
        [HttpGet("CategoryId")]
        public async Task<IActionResult> GetCategoryId()
        {
            try
            {
                _logger.LogInformation(
              "GetCategoryId endpoint dipanggil");

                var categoryid = await _category.GetCategoryID();
                if (categoryid == 0)
                {
                    _logger.LogWarning(
                        "Data CategoryId kosong");
                    return NotFound(
                        "Data CategoryId tidak ditemukan");
                }
                _logger.LogInformation(
                    "Berhasil mengambil data CategoryId");
                return Ok(categoryid);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                ex,
                "Terjadi error saat mengambil data CategoryId");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }
        [Authorize]
        [HttpGet("GetCategoryByCategoryId/{CategoryId}")]
        public async Task<IActionResult> GetCategoryByCategoryId(int CategoryId)
        {
            try
            {
                _logger.LogInformation("Panggil GetCategoryByCategoryId");
                var result = await _category.GetCtaegoryByCategoryID(CategoryId);

                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data category berdasasarkan CategoryId");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }

        }
        [Authorize]
        [HttpPost("Add")]
        public async Task<IActionResult> AddCategory([FromBody] Category category)
        {
            try
            {
                _logger.LogInformation("Panggil CreateCategory");

                var save = await _category.CreateCategory(category);

                return CreatedAtAction(
                    nameof(GetCategoryId),
                    new { id = save.CategoryId },
                    save
                );
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validasi Category gagal");

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Terjadi error saat simpan data category");

                return StatusCode(500, new
                {
                    message = "Internal Server Error"
                });
            }
        }
        [Authorize]
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm] UpdateCategoryRequest request)
        {
            try
            {
                _logger.LogInformation("Baca data Category");
                var existingCategory =
                    await _category.UpdateCategory(request);
                if (existingCategory == null)
                {
                    return NotFound("Data category tidak ditemukan.");
                }
                _logger.LogInformation(
                   "Update CategoryId: {CategoryId}, CategoryName: {CategoryName}, Description: {CategoryDescription}, IsActive: {IsActive}",
                   request.CategoryId,
                   request.CategoryName,
                   request.Description,
                   request.IsActive
                  
               );

                var update = await _category.UpdateCategory(request);
                return Ok(update);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat edit data category"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }

        }
        [Authorize(Roles = "Admin")]
        [HttpPut("Delete/{categoryId}")]
        public async Task<IActionResult> Delete(int categoryId)
        {
            try
            {
                _logger.LogInformation(
                "DeleteCategory endpoint dipanggil");

                var delete = await _category.DeleteCategory(categoryId);
                if (!delete)
                {
                    _logger.LogWarning(
                        "Gagal menghapus data category");
                    return BadRequest(
                        "Gagal menghapus data category");
                }
                _logger.LogInformation(
                    "Berhasil menghapus data category");
                return Ok(new
                {
                    success = true,
                    message = "Data category berhasil dihapus"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
               ex,
               "Terjadi error saat menghapus data category");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }
    }
}
