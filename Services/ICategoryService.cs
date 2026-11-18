using EcoWebApp.Models;

namespace EcoWebApp.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesWithProductsAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        
        
        // 2. Bổ sung các hàm CRUD cho TM-11
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<(bool Success, string ErrorMessage)> CreateAsync(Category category);
        Task<(bool Success, string ErrorMessage)> UpdateAsync(Category category);
        Task<(bool Success, string ErrorMessage)> DeleteAsync(int id);
    }
}