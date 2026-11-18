using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace EcoWebApp.Controllers {
    public class HomeController : Controller {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) {
            _context = context;
        }
        public async Task<IActionResult> Index() {
            var products = await _context.Products.Where(p => (p.Stock > 0)).OrderBy(p => p.CreatedAt).Take(15).ToListAsync();
            return View(products);
        }

        public IActionResult Privacy() {
            return View();
        }
        [Authorize]
        [HttpGet]
        public IActionResult Profile() {
            var user = _context.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
            if(user == null) {
                return RedirectToAction("Index");
            }
            var userInput = new UserInput {
                FullName = user.FullName,
                Phone = user.Phone,
                Address = user.Address
            };
            return View(userInput);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(UserInput userInput) {
            if (!ModelState.IsValid) {
                return View(userInput);
            }

            var user = _context.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
            if (user == null) {
                return RedirectToAction("Index");
            }

            user.FullName = userInput.FullName;
            user.Phone = userInput.Phone;
            user.Address = userInput.Address;

            _context.Update(user);
            await _context.SaveChangesAsync();

            ViewBag.Message = "Cập nhật thông tin thành công!";

            return View(userInput);
        }

        [HttpGet]
        public async Task<IActionResult> Search(ProductSearchInput input) {
            

            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

            var productsQuery = _context.Products.Where(p => p.Stock > 0);
            ProductSearchViewModel viewModel;
            // Check if all search parameters are empty or null
            //if (string.IsNullOrWhiteSpace(input.Keyword)
            //    && string.IsNullOrWhiteSpace(input.Category)
            //    && !input.MinPrice.HasValue
            //    && !input.MaxPrice.HasValue) {
            //    viewModel = new ProductSearchViewModel {
            //        SearchInput = input,
            //        Results = new List<Product>(),
            //        Categories = new SelectList(categories, "Name", "Name", input.Category),
            //        TotalPages = 0
            //    };
            //    return View(viewModel);
            //}

            if (!string.IsNullOrWhiteSpace(input.Keyword)) {
                var keyword = input.Keyword.Trim();
                productsQuery = productsQuery.Where(p => p.Name.Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(input.Category)) {
                productsQuery = productsQuery.Where(p => p.Category != null && p.Category.Name == input.Category);
            }

            if (input.MinPrice.HasValue) {
                productsQuery = productsQuery.Where(p => p.Price >= input.MinPrice.Value);
            }

            if (input.MaxPrice.HasValue) {
                productsQuery = productsQuery.Where(p => p.Price <= input.MaxPrice.Value);
            }

            var sortBy = input.SortBy?.Trim().ToLowerInvariant();
            var orderedProducts = sortBy switch {
                "price_asc" => productsQuery.OrderBy(p => p.Price),
                "price_desc" => productsQuery.OrderByDescending(p => p.Price),
                "name_asc" => productsQuery.OrderBy(p => p.Name),
                "name_desc" => productsQuery.OrderByDescending(p => p.Name),
                "newest" => productsQuery.OrderByDescending(p => p.CreatedAt),
                _ => productsQuery.OrderBy(p => p.CreatedAt)
            };

            input.PageIndex = Math.Max(1, input.PageIndex);
            input.PageSize = Math.Clamp(input.PageSize, 1, 100);
            var paginatedProducts = await PaginatedList<Product>.CreateAsync(
                orderedProducts.Include(p => p.Category).AsNoTracking(),
                input.PageIndex,
                input.PageSize);
            ViewBag.Query = input.Keyword;

            viewModel = new ProductSearchViewModel {
                SearchInput = input,
                Results = paginatedProducts.ToList(),
                Categories = new SelectList(categories, "Name", "Name", input.Category),
                TotalPages = paginatedProducts.TotalPages
            };

            return View(viewModel);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
