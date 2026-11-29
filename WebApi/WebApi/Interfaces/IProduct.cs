using WebApi.DTO;
using WebApi.Models;
namespace WebApi.Interfaces
{
    public interface IProduct
    {
        Task<IEnumerable<Product>> GetAllProduct();
        Task<Product?> GetProductByProductID(string ProductID);

        Task<Product> CreateProduct(Product product);

        Task<Product> UpdateProduct(UpdateProductRequest request);
        Task<string> GetProductID();
        Task<bool> DeleteProduct(string ProductID);
        Task<object> ImportExcel(IFormFile file);
    }
}
