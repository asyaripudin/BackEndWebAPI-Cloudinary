using CloudinaryDotNet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using WebApi.DTO;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProduct _product;
        private readonly ILogger<KaryawanController> _logger;
        private readonly EncryptionService _encryption;
        private readonly Cloudinary _cloudinary;

        public ProductController(IProduct product, ILogger<KaryawanController> logger, EncryptionService encryption, Cloudinary cloudinary)
        {
            _product = product;
            _logger = logger;
            _encryption = encryption;
            _cloudinary = cloudinary;
        }

        [Authorize]
        [HttpGet("GetProduct")]
        public async Task<IActionResult> GetProduct()
        {
            try
            {
                _logger.LogInformation("Panggil GetAllCustomer");
                var data = await _product.GetAllProduct();

                if (data == null || !data.Any())
                {
                    _logger.LogWarning(
                        "Data product kosong");

                    return NotFound(
                        "Data product tidak ditemukan");
                }

                _logger.LogInformation(
                    "Berhasil mengambil data product");

                return Ok(data);

            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data product");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }
        [Authorize]
        [HttpGet("GetProductByProductID/{ProductID}")]
        public async Task<IActionResult> GetProductByProductID(string ProductID)
        {
            try
            {
                _logger.LogInformation("Panggil GetCustomerByCustomerID");
                var result = await _product.GetProductByProductID(ProductID);

                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data Product berdasasarkan ProductID");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }

        }
        [Authorize]
        [HttpGet("ProductID")]
        public async Task<IActionResult> GetProdctID()
        {
            try
            {
                _logger.LogInformation(
              "GetProdctID endpoint dipanggil");

                var customerid = await _product.GetProductID();
                if (customerid == null)
                {
                    _logger.LogWarning(
                        "Data ProductID kosong");
                    return NotFound(
                        "Data ProductID tidak ditemukan");
                }
                _logger.LogInformation(
                    "Berhasil mengambil data ProductID");
                return Ok(customerid);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                ex,
                "Terjadi error saat mengambil data CustomerID");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }
        [Authorize]
        [HttpPost("Add")]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            try
            {
                _logger.LogInformation("Panggil CreateCustomer");
                var save = await _product
                    .CreateProduct(product);
                return Ok(save);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat simpan data product");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize]
        [HttpPost("ImportExcel")]
        public async Task<IActionResult> ImportExcel(IFormFile file)
        {
            try
            {
                var result = await _product.ImportExcel(file);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }
        [Authorize]
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm] UpdateProductRequest request)
        {
            try
            {
                _logger.LogInformation("Baca data Product");
                var existingProduct =
                    await _product.UpdateProduct(request);
                if (existingProduct == null)
                {
                    return NotFound("Data product tidak ditemukan.");
                }
                _logger.LogInformation(
                   "Update ProductId: {ProductId}, ProductName: {ProductName}, CategoryId: {CategoryId}," + 
                   "Description: {Description}, Stock: {Stock}, Price: {Price}, IsActive: {IsActive}, Photo: {Photo}",
                   request.ProductId,
                   request.ProductName,
                   request.CategoryId,
                   request.Description,
                   request.Price,
                   request.Stock,
                   request.IsActive,
                   request.Photo
               );
                var update = await _product.UpdateProduct(request);
                return Ok(update);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat edit data product"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Delete/{productId}")]
        public async Task<IActionResult> Delete(string productId)
        {
            try
            {
                _logger.LogInformation("Soft Delete Product: {ProductId}", productId);

                var result = await _product.DeleteProduct(productId);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Data product tidak ditemukan."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Data product berhasil dinonaktifkan."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Soft Delete Product");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal Server Error"
                });
            }
        }

    }
}
