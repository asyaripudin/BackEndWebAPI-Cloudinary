using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using WebApi.DTO;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomer _customer;
        private readonly ILogger<CustomerController> _logger;
        private readonly EncryptionService _encryption;
        private readonly Cloudinary _cloudinary;
        public CustomerController(ICustomer customer, Cloudinary cloudinary, ILogger<CustomerController> logger, EncryptionService encryption)
        {
            _customer = customer;
            _logger = logger;
            _encryption = encryption;
            _cloudinary = cloudinary;
        }

        [Authorize]
        [HttpGet("GetCustomer")]
        public async Task <IActionResult>GetCustomer()
        {
            try
            {
                _logger.LogInformation("Panggil GetAllCustomer");
                var data = await _customer.GetAllCustomer();

                if (data == null || !data.Any())
                {
                    _logger.LogWarning(
                        "Data customer kosong");

                    return NotFound(
                        "Data customer tidak ditemukan");
                }

                _logger.LogInformation(
                    "Berhasil mengambil data customer");

                return Ok(data);

            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data customer");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }            
        }

        [Authorize]
        [HttpGet("GetCustomerByCustomerID/{CustomerID}")]
        public async Task<IActionResult> GetCustomerByCustomerID(string CustomerID)
        {
            try
            {
                _logger.LogInformation("Panggil GetCustomerByCustomerID");
                var result = await _customer.GetCustomerByCustomerID(CustomerID);

                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data customer berdasasarkan CustomerID");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
            
        }

        [Authorize]
        [HttpGet("CustomerID")]
        public async Task<IActionResult>GetCustomerID()
        {
            try
            {
                _logger.LogInformation(
              "GetCustomerID endpoint dipanggil");

                var customerid = await _customer.GetCustomerID();
                if (customerid == null)
                {
                    _logger.LogWarning(
                        "Data CustomerID kosong");
                    return NotFound(
                        "Data CustomerID tidak ditemukan");
                }
                _logger.LogInformation(
                    "Berhasil mengambil data CustomerID");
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
        public async Task<IActionResult> AddCustomer([FromBody] Customer customer)
        {
            try
            {
                _logger.LogInformation("Panggil CreateCustomer");
                var save = await _customer
                    .CreateCustomer(customer);
                return Ok(save);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat simpan data customer");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize]
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm] UpdateCustomerRequest request)
        {
            try
            {
                _logger.LogInformation("Baca data Customer");
                var existingCustomer =
                    await _customer.UpdateCustomer(request);
                if (existingCustomer == null)
                {
                    return NotFound("Data customer tidak ditemukan.");
                }
                _logger.LogInformation(
                   "Update CustomerId: {CustomerId}, CustomerName: {CustomerName}, Address: {Address}, Phone: {Phone}, Email: {Email}",
                   request.CustomerId,
                   request.CustomerName,
                   request.Address,
                   request.Phone,
                   request.Email
               );

                var update = await _customer.UpdateCustomer(request);
                return Ok(update);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat edit data customer"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Delete/{customerId}")]
        public async Task<IActionResult> Delete(string customerId)
        {
            try
            {
                _logger.LogInformation(
                "DeleteCustomer endpoint dipanggil");

                var delete = await _customer.DeleteCustomer(customerId);
                if (!delete)
                {
                    _logger.LogWarning(
                        "Gagal menghapus data customer");
                    return BadRequest(
                        "Gagal menghapus data customer");
                }
                _logger.LogInformation(
                    "Berhasil menghapus data customer");
                return Ok(new
                {
                    success = true,
                    message = "Data customer berhasil dihapus"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
               ex,
               "Terjadi error saat menghapus data customer");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

    }
}
