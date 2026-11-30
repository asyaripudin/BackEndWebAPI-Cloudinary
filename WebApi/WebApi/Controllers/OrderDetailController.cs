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
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderDetail _orderDetail;
        private readonly ILogger<OrderDetailService> _logger;
        private readonly EncryptionService _encryption;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public OrderDetailController(IOrderDetail orderDetail, ILogger<OrderDetailService> logger, EncryptionService encryption, JwtTokenGenerator jwtTokenGenerator)
        {
            _orderDetail = orderDetail;
            _logger = logger;
            _encryption = encryption;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        [Authorize]
        [HttpGet("GetOrderDetail")]
        public async Task<IActionResult> GetOrder()
        {
            try
            {
                _logger.LogInformation("Panggil GetOrderDetail");
                var data = await _orderDetail.GetOrderDetail();

                if (data == null || !data.Any())
                {
                    _logger.LogWarning(
                        "Data order kosong");

                    return NotFound(
                        "Data order detail tidak ditemukan");
                }

                _logger.LogInformation(
                    "Berhasil mengambil data order detail");

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data order detail");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize]
        [HttpGet("GetOrderDetailByOrderDetailId/{OrderDetailId}")]
        public async Task<IActionResult> GetOrderByOrderId(int OrderDetailId)
        {
            try
            {
                _logger.LogInformation("Panggil GetOrderByOrderId");
                var result = await _orderDetail.GetOrderDetailByOrderDetailId(OrderDetailId);

                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat mengambil data customer berdasasarkan OrderDetailId");

                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize]
        [HttpGet("OrderDetailId")]
        public async Task<IActionResult> GetOrderDetailId()
        {
            try
            {
                _logger.LogInformation(
              "GetOrderId endpoint dipanggil");

                var orderDetailId = await _orderDetail.GetOrderDetailId();
                if (orderDetailId == 0)
                {
                    _logger.LogWarning(
                        "Data OrderDetailId kosong");
                    return NotFound(
                        "Data OrderDetailId tidak ditemukan");
                }
                _logger.LogInformation(
                    "Berhasil mengambil data OrderDetailId");
                return Ok(orderDetailId);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                ex,
                "Terjadi error saat mengambil data OrderDetailId");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

        [Authorize]
        [HttpPost("Add")]
        public async Task<IActionResult> SaveOrderDetail([FromBody] OrderDetail[] orderDetail)
        {
            try
            {
                var result = await _orderDetail
                    .CreateOrderDetail(orderDetail);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error SaveOrderDetail");

                return StatusCode(500, new
                {
                    message = "Gagal menyimpan OrderDetail."
                });
            }
        }

        [Authorize]
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm] UpdateOrderDetailRequest request)
        {
            try
            {
                _logger.LogInformation("Baca data OrderDetail");
                var updateOrderDetail =
                    await _orderDetail.UpdateOrderDetail(request);
                if (updateOrderDetail == null)
                {
                    return NotFound("Data order detail tidak ditemukan.");
                }
                _logger.LogInformation(
                   "Update OrderDetailId: {OrderDetailId}, OrderId: {OrderId}, ProductId: {ProductId}, Quantity: {Quantity}, UnitPrice: {UnitPrice}, " +
                   "SubTotal: {SubTotal}, IsActive: {IsActive}",
                   request.OrderDetailId,
                   request.OrderId,
                   request.ProductId,
                   request.Quantity,
                   request.UnitPrice,
                   request.SubTotal,
                   request.IsActive 
                );
                                
                return Ok(updateOrderDetail);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Terjadi error saat edit data order detail"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("Delete/{OrderDetailId}")]
        public async Task<IActionResult> Delete(int OrderDetailId)
        {
            try
            {
                _logger.LogInformation(
                "DeleteOrderDetail endpoint dipanggil");

                var delete = await _orderDetail.DeleteOrderDetail(OrderDetailId);
                if (!delete)
                {
                    _logger.LogWarning(
                        "Gagal menghapus data order detail");
                    return BadRequest(
                        "Gagal menghapus data order detail");
                }
                _logger.LogInformation(
                    "Berhasil menghapus data order detail");
                return Ok(new
                {
                    success = true,
                    message = "Data order detail berhasil dihapus"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
               ex,
               "Terjadi error saat menghapus data order detail");
                return StatusCode(
                    500,
                    "Internal Server Error");
            }
        }

    }
}
