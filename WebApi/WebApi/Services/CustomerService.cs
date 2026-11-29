using Microsoft.EntityFrameworkCore;
using System.Data;
using WebApi.DTO;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Models.WebApi.Models;
namespace WebApi.Services
{
    public class CustomerService : ICustomer
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CustomerService> _logger;
        private readonly EncryptionService _encryption;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public CustomerService(AppDbContext context, ILogger<CustomerService> logger, EncryptionService encryption, JwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _logger = logger;
            _encryption = encryption;
            _jwtTokenGenerator = jwtTokenGenerator;
        }


        public async Task<Customer?> GetCustomerByCustomerID(string CustomerID)
        {
            try
            {
                var data = await _context.Customers
                .FirstOrDefaultAsync(x => x.CustomerId == CustomerID);

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching customer data by CustomerID: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<Customer>> GetAllCustomer()
        {
            try
            {
                var query = _context.Customers
                    .AsQueryable();
                return await query
                   .OrderBy(x => x.CustomerId)
                   .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error GetAllCustomer");

                throw;
            }
        }
        public async Task<Customer> CreateCustomer(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.CustomerName))
            {
                throw new ArgumentException(
                    "Nama customer wajib diisi.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.Customers.AddAsync(customer);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return customer;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<string> GetCustomerID()
        {
            try
            {
                var customerid = _context.Customers
               .OrderByDescending(x => x.CustomerId)
               .Select(x => x.CustomerId)
               .FirstOrDefault();

                string customeridBaru;

                // Jika belum ada data
                if (string.IsNullOrEmpty(customerid))
                {
                    customeridBaru = "C-" + "000001";
                }
                else
                {
                    // Ambil 6 digit terakhir
                    int nomorUrut = int.Parse(customerid.Substring(2, 6));

                    // Tambah 1
                    nomorUrut++;

                    // Format otomatis jadi 6 digit
                    customeridBaru = "C-" + nomorUrut.ToString("D6");
                }
                return customeridBaru;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching CustomerID: {ex.Message}");
                throw;
            }
        }

        public async Task<Customer> UpdateCustomer(UpdateCustomerRequest request)
        {
            try
            {
                var data = await _context.Customers
                     .FirstOrDefaultAsync(x => x.CustomerId == request.CustomerId);

                if (data == null)
                    throw new Exception("Data customer tidak ditemukan");

                // Update data karyawan
                data.CustomerName = request.CustomerName;
                data.Address = request.Address;
                data.Phone = request.Phone;
                data.Email = request.Email;
                data.IsActive = request.IsActive ?? true;
                
                await _context.SaveChangesAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error UpdateCustomer");
                throw;
            }
        }
        public async Task<bool> DeleteCustomer(string CustomerID)
        {
            try
            {
                var customer = await _context.Customers
                .FirstOrDefaultAsync(x => x.CustomerId == CustomerID);

                if (customer == null)
                {
                    return false;
                }

                if (customer != null)
                {
                    customer.IsActive = false;
                    _context.Update(customer);
                }

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error DeleteCustomer");
                throw;
            }
        }
    }
}
