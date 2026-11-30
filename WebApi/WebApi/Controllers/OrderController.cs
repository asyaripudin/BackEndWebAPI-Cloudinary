using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTO;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrder _order;
        private readonly ILogger<OrderService> _logger;
        private readonly EncryptionService _encryption;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        public OrderController(IOrder order,ILogger<OrderService> logger, EncryptionService encryption, 
            JwtTokenGenerator jwtTokenGenerator) 
        { 
            _order = order;
            _logger = logger;
            _encryption = encryption;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        [Authorize]
        [HttpGet("InvoiceNumber")]
        public async Task<IActionResult> GetInvoiceNumber()
        {
            try
            {
                _logger.LogInformation(
               "GetInvoiceNumber endpoint dipanggil");

                var invoiceNumber = await _order.InvoiceNumber();
                if (invoiceNumber == null)
                {
                    _logger.LogWarning(
                        "Data InvoiceNumber kosong");
                    return NotFound(
                        "Data InvoiceNumber tidak ditemukan");
                }
                _logger.LogInformation(
                    "Berhasil mengambil data InvoiceNumber");
                return Ok(invoiceNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(
               ex,
               "Terjadi error saat mengambil InvoiceNumber");
                return StatusCode(
                    500,
                    "Internal Server Error");

            }
        }

        [Authorize]
        [HttpGet("GetOrder")]
        public async Task<IActionResult> GetOrder()
        {
            try
            {
                _logger.LogInformation("Panggil GetOrder");

                var data = await _order.GetOrder();

                if (data == null || !data.Any())
                {
                    return NotFound("Data order tidak ditemukan");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Terjadi error saat mengambil data order");

                return StatusCode(500, "Internal Server Error");
            }
        }

        [Authorize]
        [HttpGet("GetOrderByOrderId/{OrderId}")]
        public async Task<IActionResult> GetOrderByOrderId(int OrderId)
        {
            try
            {
                _logger.LogInformation("Panggil GetOrderByOrderId");
                var result = await _order.GetOrderByOrderId(OrderId);

                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data customer berdasarkan OrderId");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize]
        [HttpGet("OrderId")]
        public async Task<IActionResult> GetOrderId()
        {
            try
            {
                _logger.LogInformation(
              "GetOrderId endpoint dipanggil");

                var orderId = await _order.GetOrderId();
                if (orderId == 0)
                {
                    _logger.LogWarning(
                        "Data OrderId kosong");
                    return NotFound(
                        "Data OrderId tidak ditemukan");
                }
                _logger.LogInformation(
                    "Berhasil mengambil data OrderId");
                return Ok(orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                ex,
                "Terjadi error saat mengambil data OrderId");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize]
        [HttpPost("Add")]
        public async Task<IActionResult> AddOrder([FromBody] Order order)
        {
            try
            {
                _logger.LogInformation("Panggil CreateOrder");

                var save = await _order.CreateOrder(order);

                return CreatedAtAction(
                    nameof(GetOrderId),
                    new { id = save.OrderId },
                    save
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat simpan data order");

                return StatusCode(500, new
                {
                    message = "Gagal menyimpan Order."
                });
            }
        }

        [Authorize]
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm] UpdateOrderRequest request)
        {
            try
            {
                _logger.LogInformation("Baca data Order");
                var updateOrder =
                    await _order.UpdateOrder(request);
                if (updateOrder == null)
                {
                    return NotFound("Data order tidak ditemukan.");
                }
                _logger.LogInformation(
                   "Update OrderId: {OrderId}, CustomerId: {CustomerId}, TransactionDate: {TransactionDate}, InvoiceNumber: {InvoiceNumber}, TotalAmount: {TotalAmount}, " +
                   "Discount: {Discount}, DiscountAmount: {DiscountAmount}, VATRate: {VATRate}, VATAmount: {VATAmount}, GrandTotal: {GrandTotal}, " +
                   "PaymentMethod: {PaymentMethod}, PaymentStatus: {PaymentStatus}, OrderStatus: {OrderStatus}",
                   request.OrderId,
                   request.CustomerId,
                   request.TransactionDate,
                   request.InvoiceNumber,
                   request.TotalAmount,
                   request.Discount,
                   request.DiscountAmount,
                   request.VATRate,
                   request.VATAmount,
                   request.GrandTotal,
                   request.PaymentMethod,
                   request.PaymentStatus,
                   request.OrderStatus
                );

                return Ok(updateOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat edit data order"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Delete/{OrderId}")]
        public async Task<IActionResult> Delete(int OrderId)
        {
            try
            {
                _logger.LogInformation(
                "DeleteOrder endpoint dipanggil");

                var delete = await _order.DeleteOrder(OrderId);
                if (!delete)
                {
                    _logger.LogWarning(
                        "Gagal menghapus data order");
                    return BadRequest(
                        "Gagal menghapus data order");
                }
                _logger.LogInformation(
                    "Berhasil menghapus data order");
                return Ok(new
                {
                    success = true,
                    message = "Data order berhasil dihapus"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
               ex,
               "Terjadi error saat menghapus data order");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }
    }
}
