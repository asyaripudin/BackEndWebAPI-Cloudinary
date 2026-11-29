using CloudinaryDotNet.Core;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using WebApi.DTO;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;

namespace WebApi.Services
{
    public class ProductService : IProduct
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CustomerService> _logger;
        private readonly EncryptionService _encryption;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public ProductService(AppDbContext context, ILogger<CustomerService> logger, EncryptionService encryption, JwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _logger = logger;
            _encryption = encryption;
            _jwtTokenGenerator = jwtTokenGenerator;
        }
        public async Task<Product> CreateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                throw new ArgumentException(
                    "Nama product wajib diisi.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.Products.AddAsync(product);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return product;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteProduct(string ProductID)
        {
            try
            {
                var data = await _context.Products
                .FirstOrDefaultAsync(x => x.ProductId == ProductID);

                if (data == null)
                {
                    return false;
                }

                if (data != null)
                {
                    data.IsActive = false;
                    _context.Update(data);
                }

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error DeleteProduct");
                throw;
            }
        }

        public async Task<IEnumerable<Product>> GetAllProduct()
        {
            try
            {
                var query = _context.Products
                    .AsQueryable();
                    return await query
                   .OrderBy(x => x.ProductId)
                   .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error GetAllProduct");

                throw;
            }
        }

        public async Task<Product?> GetProductByProductID(string ProductID)
        {
            try
            {
                var data = await _context.Products
                .FirstOrDefaultAsync(x => x.ProductId == ProductID);

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching product data by ProductID: {ex.Message}");
                throw;
            }
        }

        public async Task<string> GetProductID()
        {
            try
            {
                var productid = _context.Products
               .OrderByDescending(x => x.ProductId)
               .Select(x => x.ProductId)
               .FirstOrDefault();

                string productidBaru;

                // Jika belum ada data
                if (string.IsNullOrEmpty(productid))
                {
                    productidBaru = "P-" + "000001";
                }
                else
                {
                    // Ambil 6 digit terakhir
                    int nomorUrut = int.Parse(productid.Substring(2, 6));

                    // Tambah 1
                    nomorUrut++;

                    // Format otomatis jadi 6 digit
                    productidBaru = "P-" + nomorUrut.ToString("D6");
                }
                return productidBaru;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching ProductID: {ex.Message}");
                throw;
            }

        }

        public async Task<object> ImportExcel(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    throw new Exception("File Excel belum dipilih.");

                using var stream = new MemoryStream();

                await file.CopyToAsync(stream);
                stream.Position = 0;

                ExcelPackage.License.SetNonCommercialPersonal("Developer");

                using var package = new ExcelPackage(stream);

                var worksheet = package.Workbook.Worksheets[0];

                if (worksheet.Dimension == null)
                    throw new Exception("File Excel tidak memiliki data.");

                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++)
                {
                    var productCode = worksheet.Cells[row, 1].Text;
                    var productName = worksheet.Cells[row, 2].Text;
                    var categoryId = worksheet.Cells[row, 3].Text;
                    var price = worksheet.Cells[row, 4].Text;
                    var stock = worksheet.Cells[row, 5].Text;

                    // Proses validasi dan penyimpanan Product
                }

                return new
                {
                    Success = true,
                    Message = "Import Product berhasil."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ImportExcel Product");
                throw;
            }
        }

        public async Task<Product> UpdateProduct(UpdateProductRequest request)
        {
            try
            {
                var data = await _context.Products
                     .Include(x => x.Category)
                     .FirstOrDefaultAsync(x => x.ProductId == request.ProductId);

                if (data == null)
                    throw new Exception("Data product tidak ditemukan");

                // Update data karyawan
                data.ProductName = request.ProductName;
                data.CategoryId = request.CategoryId;
                data.Price = request.Price;
                data.Stock = request.Stock;
                data.Description = request.Description;
                data.Photo = request.Photo;
                data.IsActive = request.IsActive;
                // Update foto jika ada foto baru
                if (!string.IsNullOrWhiteSpace(request.Photo))
                {
                    data.Photo = request.Photo;
                    data.PhotoPublicId = request.PhotoPublicId;
                }
                await _context.SaveChangesAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error UpdateKaryawan");
                throw;
            }
        }
    }
}
