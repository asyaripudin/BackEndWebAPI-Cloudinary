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
       
        public OrderService(AppDbContext context, ILogger<OrderService> logger) { 
            _context = context;
            _logger = logger;
        }

        public async Task<OrderResponse> CreateOrder(Order order)
        {
            try
            {
                if (order == null)
                    throw new ArgumentNullException(nameof(order));

                string invoiceNumber = await InvoiceNumber();
                order.InvoiceNumber = invoiceNumber;

                if (string.IsNullOrWhiteSpace(order.InvoiceNumber))
                    throw new Exception("Invoice Number wajib diisi.");

                _logger.LogInformation(
                    "Mulai menyimpan Order: {InvoiceNumber}",
                    order.InvoiceNumber);

                await _context.Orders.AddAsync(order);

                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Order berhasil disimpan. OrderId: {OrderId}",
                    order.OrderId);
          

                // Mapping Entity ke DTO
                var response = new OrderResponse
                {
                    OrderId = order.OrderId,
                    InvoiceNumber = order.InvoiceNumber,
                    CustomerId = order.CustomerId,
                    TransactionDate = order.TransactionDate,
                    TotalAmount = order.TotalAmount,                  
                    GrandTotal = order.GrandTotal,
                    PaymentMethod = order.PaymentMethod,
                    OrderStatus = order.OrderStatus,
                    PaymentStatus = order.PaymentStatus                   
                };

                return response;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Database error: {Message}",
                    ex.InnerException?.Message);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error CreateOrder");
                throw;
            }
        }
        public async Task<IEnumerable<OrderResponse>> GetOrder()
        {
            try
            {
                var orders = await _context.Orders
                    .Where(o => o.IsActive)
                    .Select(o => new OrderResponse
                    {
                        OrderId = o.OrderId,
                        InvoiceNumber = o.InvoiceNumber,
                        CustomerId = o.CustomerId,
                        TransactionDate = o.TransactionDate,

                        TotalAmount = o.TotalAmount,
                        Discount = o.Discount,
                        DiscountAmount = o.DiscountAmount,
                        VatRate = o.VATRate,
                        VatAmount = o.VATAmount,
                        GrandTotal = o.GrandTotal,

                        PaymentMethod = o.PaymentMethod,
                        OrderStatus = o.OrderStatus,
                        PaymentStatus = o.PaymentStatus,
                        IsActive = o.IsActive,

                        OrderDetails = o.OrderDetails
                            .Select(d => new OrderDetailResponse
                            {
                                OrderDetailId = d.OrderDetailId,
                                ProductId = d.ProductId,
                                UnitPrice = d.UnitPrice,
                                Qty = d.Quantity,
                                TotalPrice = d.SubTotal
                            }).ToList()
                    })
                    .ToListAsync();

                return orders;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error GetOrder");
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

                int orderIdBaru=0;

                // Jika belum ada data
                if (orderId == 0)
                {
                    orderIdBaru = 1;
                }
                else
                {
                    // Tambah 1
                    orderIdBaru = orderId+1;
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
        public async Task<string> InvoiceNumber()
        {
          
            try
            {
                var invoiceNumber = _context.Orders
               .OrderByDescending(x => x.InvoiceNumber)
               .Select(x => x.InvoiceNumber)
               .FirstOrDefault();

                string tahun = DateTime.Now.Year.ToString();
                string bulan = DateTime.Now.Month.ToString();
                string tanggal =DateTime.Now.Day.ToString();
                if (tanggal.Length < 2)
                {
                    tanggal = "0" + tanggal;
                }
                string invoiceNumberBaru="";

                // Jika belum ada data
                if (string.IsNullOrEmpty(invoiceNumber))
                {
                    invoiceNumberBaru = tahun + bulan + tanggal + "000001";
                }
                else
                {
                    // Ambil 6 digit terakhir
                    int nomorUrut = int.Parse(invoiceNumber.Substring(8, 6));

                    // Tambah 1
                    nomorUrut++;

                    // Format otomatis jadi 6 digit
                    invoiceNumberBaru = tahun + bulan + tanggal + nomorUrut.ToString("D6");
                }
                return invoiceNumberBaru;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching InvoiceNumber: {ex.Message}");
                throw;
            }
        }    
    }
}
