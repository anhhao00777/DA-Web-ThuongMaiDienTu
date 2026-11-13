using EcoWebApp.Models;

namespace EcoWebApp.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesWithProductsAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
    }
}
