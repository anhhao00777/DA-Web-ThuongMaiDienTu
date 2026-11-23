using EcoWebApp.Data;
using Microsoft.EntityFrameworkCore;

namespace EcoWebApp.Services
{
    public class CategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return false;
            }

            // Không cho phép xóa danh mục đang có sản phẩm (chưa bị xóa mềm)
            if (category.Products != null && category.Products.Any(p => !p.IsDeleted))
            {
                throw new InvalidOperationException("Không thể xóa danh mục đang có sản phẩm.");
            }

            category.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}