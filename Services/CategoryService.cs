using Microsoft.EntityFrameworkCore;
using EcoWebApp.Data;
using EcoWebApp.Models;

namespace EcoWebApp.Services
{
    public class CategoryService : ICategoryService
    {
        public async Task<IEnumerable<Category>> GetAllCategoriesWithProductsAsync()
        {
            return await GetAllAsync();
        }
        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await GetByIdAsync(id);
        }


        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách danh mục đang hoạt động
        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .Where(c => !c.IsDeleted)
                .Include(c => c.Products!.Where(p => !p.IsDeleted))
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        // Lấy danh mục theo ID
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }

        // Thêm danh mục
        public async Task<(bool Success, string ErrorMessage)> CreateAsync(Category category)
        {
            if (category == null)
            {
                return (false, "Dữ liệu danh mục không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                return (false, "Tên danh mục không được để trống.");
            }

            var normalizedName = category.Name.Trim();

            if (normalizedName.Length > 100)
            {
                return (false, "Tên danh mục không được vượt quá 100 ký tự.");
            }

            if (!string.IsNullOrEmpty(category.Description) && category.Description.Trim().Length > 500)
            {
                return (false, "Mô tả danh mục không được vượt quá 500 ký tự.");
            }

            // Kiểm tra tên danh mục trùng
            bool isDuplicate = await _context.Categories
                .AnyAsync(c => !c.IsDeleted && c.Name.ToLower() == normalizedName.ToLower());

            if (isDuplicate)
            {
                return (false, $"Tên danh mục \"{normalizedName}\" đã tồn tại trong hệ thống.");
            }

            category.Name = normalizedName;
            category.Description = category.Description?.Trim();
            category.IsDeleted = false;
            category.CreatedAt = DateTime.Now;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }

        // Cập nhật danh mục
        public async Task<(bool Success, string ErrorMessage)> UpdateAsync(Category category)
        {
            if (category == null)
            {
                return (false, "Dữ liệu danh mục không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                return (false, "Tên danh mục không được để trống.");
            }

            var normalizedName = category.Name.Trim();

            if (normalizedName.Length > 100)
            {
                return (false, "Tên danh mục không được vượt quá 100 ký tự.");
            }

            if (!string.IsNullOrEmpty(category.Description) && category.Description.Trim().Length > 500)
            {
                return (false, "Mô tả danh mục không được vượt quá 500 ký tự.");
            }

            var existing = await GetByIdAsync(category.Id);

            if (existing == null)
            {
                return (false, "Không tìm thấy danh mục cần cập nhật.");
            }

            // Kiểm tra trùng tên với danh mục khác
            bool isDuplicate = await _context.Categories
                .AnyAsync(c => !c.IsDeleted
                    && c.Id != category.Id
                    && c.Name.ToLower() == normalizedName.ToLower());

            if (isDuplicate)
            {
                return (false, $"Tên danh mục \"{normalizedName}\" đã được sử dụng bởi danh mục khác.");
            }

            existing.Name = normalizedName;
            existing.Description = category.Description?.Trim();

            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }

        // Xóa danh mục
        public async Task<(bool Success, string ErrorMessage)> DeleteAsync(int id)
        {
            var category = await GetByIdAsync(id);

            if (category == null)
            {
                return (false, "Danh mục không tồn tại hoặc đã bị xóa.");
            }

            // Kiểm tra danh mục có sản phẩm đang hoạt động không
            int productCount = await _context.Products
                .CountAsync(p => p.CategoryId == id && !p.IsDeleted);

            if (productCount > 0)
            {
                return (false, $"Không thể xóa danh mục \"{category.Name}\" vì đang có {productCount} sản phẩm thuộc danh mục này.");
            }

            // Xóa mềm danh mục (đổi tên kèm ID để giải phóng UNIQUE constraint nếu tạo lại tên cũ, đồng thời giữ tổng độ dài <= 100 ký tự)
            string suffix = $"_deleted_{category.Id}";
            int maxBaseLength = 100 - suffix.Length;
            string baseName = category.Name.Length > maxBaseLength
                ? category.Name.Substring(0, maxBaseLength)
                : category.Name;

            category.Name = $"{baseName}{suffix}";
            category.IsDeleted = true;

            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }
    }
}