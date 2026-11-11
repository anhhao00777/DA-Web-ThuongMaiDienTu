using EcoWebApp.Models;

namespace EcoWebApp.Repositories
{
    public interface ICartRepository : IRepository<CartItem>
    {
        Task<int> GetCartCountByUserIdAsync(string userId);
    }
}
