using CloudinaryDotNet.Core;
using Microsoft.EntityFrameworkCore;
using WebApi.DTO;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;

namespace WebApi.Services
{
    public class OrderService : IOrder
    {
        private readonly AppDbContext _context;
        private readonly ILogger<OrderService> _logger;
        private readonly EncryptionService _encryption;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public OrderService(AppDbContext context, ILogger<OrderService> logger) { 
            _context = context;
            _logger = logger;
        }
        public async Task<Order> CreateOrder(Order order)
        {
            try
            {
                if (order == null)
                    throw new ArgumentNullException(nameof(order));

                // Validasi InvoiceNumber
                if (string.IsNullOrWhiteSpace(order.InvoiceNumber))
                    throw new Exception("Invoice Number wajib diisi.");

                // Simpan Order beserta OrderDetails
                await _context.Orders.AddAsync(order);

                // Simpan ke database
                await _context.SaveChangesAsync();

                return order;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error CreateOrder");
                throw;
            }
        }
        public async Task<IEnumerable<Order>> GetOrder()
        {
            try
            {
                var orders = await _context.Orders
                .Where(o => o.IsActive)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .ToListAsync();
                return orders;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error GetOrder");

                throw;
            }
        }
        public async Task<Order> GetOrderByOrderId(int orderId)
        {
            try
            {
                var data = await _context.Orders
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching order data by OrderId: {ex.Message}");
                throw;
            }
        }
        public async Task<int> GetOrderId()
        {
            try
            {
                var orderId = _context.Orders
               .OrderByDescending(x => x.OrderId)
               .Select(x => x.OrderId)
               .FirstOrDefault();

                int orderIdBaru;

                // Jika belum ada data
                if (orderId == 0)
                {
                    orderIdBaru = 1;
                }
                else
                {
                    // Tambah 1
                    //categoryid++;
                    orderIdBaru = orderId++;
                }
                return orderIdBaru;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching OrderId: {ex.Message}");
                throw;
            }
        }
        public async Task<Order> UpdateOrder(UpdateOrderRequest request)
        {
            try
            {
                var data = await _context.Orders
                    .FirstOrDefaultAsync(x => x.OrderId == request.OrderId);

                if (data == null)
                    throw new Exception("Data order tidak ditemukan");

                // Update data Order
                data.CustomerId = request.CustomerId;
                data.TransactionDate = request.TransactionDate;

                // InvoiceNumber tidak perlu diubah
                // karena setiap transaksi memiliki invoice unik.

                data.TotalAmount = request.TotalAmount;
                data.Discount = request.Discount;
                data.DiscountAmount = request.DiscountAmount;
                data.VATRate = request.VATRate;
                data.VATAmount = request.VATAmount;

                // Hitung GrandTotal
                data.GrandTotal =
                    data.TotalAmount
                    - data.DiscountAmount
                    + data.VATAmount;

                data.PaymentMethod = request.PaymentMethod;
                data.PaymentStatus = request.PaymentStatus;
                data.OrderStatus = request.OrderStatus;

                // Update status aktif
                data.IsActive = request.IsActive;

                await _context.SaveChangesAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error UpdateOrder");
                throw;
            }
        }
        public async Task<bool> DeleteOrder(int orderId)
        {
            try
            {
                var order = await _context.Orders
                    .FirstOrDefaultAsync(o =>
                        o.OrderId == orderId && o.IsActive);

                if (order == null)
                    return false;

                order.IsActive = false;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error DeleteOrder");
                throw;
            }
        }
    }
}
