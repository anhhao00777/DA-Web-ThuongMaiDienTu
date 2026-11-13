using EcoWebApp.Models;

namespace EcoWebApp.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product?> GetByIdWithCategoryAsync(int id);
        Task<IEnumerable<Product>> GetHomeProductsAsync(int count = 15);
        Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count = 10);
        Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId);
    }
}
