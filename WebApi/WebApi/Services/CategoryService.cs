using CloudinaryDotNet.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebApi.DTO;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;

namespace WebApi.Services
{
    public class CategoryService : ICategory
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CategoryService> _logger;
        private readonly EncryptionService _encryption;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public CategoryService(AppDbContext context, ILogger<CategoryService> logger,
            EncryptionService encryption, JwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _logger = logger;
            _encryption = encryption;
            _jwtTokenGenerator = jwtTokenGenerator;
        }
        public async Task<Category> CreateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new ArgumentException(
                    "Nama Category wajib diisi.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.Categories.AddAsync(category);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return category;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteCategory(int CategoryID)
        {
            try
            {
                var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.CategoryId == CategoryID);

                if (category == null)
                {
                    return false;
                }

                if (category != null)
                {
                    category.IsActive = false;
                    _context.Update(category);
                }

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error DeleteCategory");
                throw;
            }
        }

        public async Task<IEnumerable<Category>> GetAllCategory()
        {
            try
            {
                var query = _context.Categories
                    .AsQueryable();
                return await query
                   .OrderBy(x => x.CategoryId)
                   .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error GetAllCategory");

                throw;
            }
        }

        public async Task<int> GetCategoryID()
        {
            try
            {
                var categoryid = _context.Categories
               .OrderByDescending(x => x.CategoryId)
               .Select(x => x.CategoryId)
               .FirstOrDefault();

                int categoryidBaru;

                // Jika belum ada data
                if (categoryid == 0)
                {
                    categoryidBaru = 1;
                }
                else
                {
                    // Tambah 1
                    //categoryid++;
                    categoryidBaru = categoryid++;                   
                }
                return categoryidBaru;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching CategoryId: {ex.Message}");
                throw;
            }
        }

        public async Task<Category?> GetCtaegoryByCategoryID(int CategoryID)
        {
            try
            {
                var data = await _context.Categories
                .FirstOrDefaultAsync(x => x.CategoryId == CategoryID);

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching category data by CategoryID: {ex.Message}");
                throw;
            }
        }

        public async Task<Category> UpdateCategory(UpdateCategoryRequest request)
        {
            try
            {
                var data = await _context.Categories
                     .FirstOrDefaultAsync(x => x.CategoryId == request.CategoryId);

                if (data == null)
                    throw new Exception("Data category tidak ditemukan");

                // Update data karyawan
                data.CategoryName = request.CategoryName;
                data.Description = request.Description;
                data.IsActive = request.IsActive;
               
                await _context.SaveChangesAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error UpdateCategory");
                throw;
            }
        }
    }
}
