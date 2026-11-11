using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoWebApp.Repositories
{
    public class CartRepository : Repository<CartItem>, ICartRepository
    {
        public CartRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<int> GetCartCountByUserIdAsync(string userId)
        {
            return await _context.CartItems
                .Where(c => c.UserId == userId)
                .CountAsync();
        }
    }
}
