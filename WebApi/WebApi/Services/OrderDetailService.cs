using Microsoft.EntityFrameworkCore;
using WebApi.DTO;
using WebApi.Interfaces;
using WebApi.Models;

namespace WebApi.Services
{
    public class OrderDetailService : IOrderDetail
    {
        private readonly AppDbContext _context;
        private readonly ILogger<OrderDetailService> _logger;

        public OrderDetailService(AppDbContext context, ILogger<OrderDetailService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<List<OrderDetail>> CreateOrderDetail(OrderDetail[] orderDetail)
        {
            try
            {
                if (orderDetail == null || orderDetail.Length == 0)
                    throw new ArgumentException("Data kosong.");

                foreach (var item in orderDetail)
                {
                    var obj = new OrderDetail
                    {
                        OrderId = item.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        SubTotal = item.SubTotal
                    };

                    await _context.OrderDetails.AddAsync(obj);
                }

                await _context.SaveChangesAsync();

                return orderDetail.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Save OrderDetail");
                throw;
            }
        }

        public async Task<bool> DeleteOrderDetail(int OrderDetailId)
        {
            try
            {
                var order = await _context.OrderDetails
                    .FirstOrDefaultAsync(od =>
                        od.OrderDetailId == OrderDetailId && od.IsActive);

                if (order == null)
                    return false;

                order.IsActive = false;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error DeleteOrderDetail");
                throw;
            }
        }
        

        public async Task<IEnumerable<OrderDetail>> GetOrderDetail()
        {
            try
            {
                var orderDetails = await _context.OrderDetails
                .Where(od => od.IsActive)
                .Include(od => od.Product)
                .Include(od => od.Order)
                .ToListAsync();
                return orderDetails;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error GetOrderDetail");

                throw;
            }
        }

        public async Task<OrderDetail> GetOrderDetailByOrderDetailId(int OrderDetailId)
        {
            try
            {
                var data = await _context.OrderDetails
                .FirstOrDefaultAsync(x => x.OrderDetailId == OrderDetailId);

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching order data by OrderDetailId: {ex.Message}");
                throw;
            }
        }

        public async Task<int> GetOrderDetailId()
        {
            try
            {
                var orderDetailId = _context.OrderDetails
               .OrderByDescending(x => x.OrderDetailId)
               .Select(x => x.OrderDetailId)
               .FirstOrDefault();

                int orderDetailIdBaru;

                // Jika belum ada data
                if (orderDetailId == 0)
                {
                    orderDetailIdBaru = 1;
                }
                else
                {
                    // Tambah 1
                    //categoryid++;
                    orderDetailIdBaru = orderDetailId++;
                }
                return orderDetailIdBaru;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching OrderDetailId: {ex.Message}");
                throw;
            }
        }

        public async Task<OrderDetail> UpdateOrderDetail(UpdateOrderDetailRequest request)
        {
            try
            {
                var data = await _context.OrderDetails
                    .FirstOrDefaultAsync(x => x.OrderDetailId == request.OrderDetailId);

                if (data == null)
                    throw new Exception("Data orderdetail tidak ditemukan");

                // Update data Order Detail
                data.OrderId = request.OrderId;
                data.ProductId = request.ProductId;
                data.Quantity = request.Quantity;
                data.UnitPrice = request.UnitPrice;
                data.SubTotal = request.SubTotal;
              
                // Update status aktif
                data.IsActive = request.IsActive;

                await _context.SaveChangesAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error UpdateOrderDetail");
                throw;
            }
        }
    }
}
