using WebApi.DTO;
using WebApi.Models;

namespace WebApi.Interfaces
{
    public interface ICategory
    {
        Task<IEnumerable<Category>> GetAllCategory();
        Task<Category?> GetCtaegoryByCategoryID(int CategoryID);

        Task<Category> CreateCategory(Category category);

        Task<Category> UpdateCategory(UpdateCategoryRequest request);
        Task<int> GetCategoryID();
        Task<bool> DeleteCategory(int CategoryID);
    }
}
