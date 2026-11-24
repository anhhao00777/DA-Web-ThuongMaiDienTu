using EcoWebApp.Data;
using EcoWebApp.Models;
using EcoWebApp.Models.DTOs;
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
            var products = await _context.Products.Where(p => (p.Stock > 0)).Include(p=>p.Category).OrderByDescending(p => p.CreatedAt).Take(15).AsNoTracking().ToListAsync();
            var viewModel = new HomeViewModel {
                Products = products
            };
            return View(viewModel);
        }

        public IActionResult Privacy() {
            return View();
        }
        public IActionResult NotFoundPage() {
            return View();
        }

        public async Task<IActionResult> ViewMore(int ?page) {
            int pageIndex = (int)(page !=null ? page : 1);
            var products = _context.Products.Where(p => (p.Stock > 0)).OrderByDescending(p => p.CreatedAt);

            var paginatedProducts = await PaginatedList<Product>.CreateAsync(
                products.Include(p=>p.Category).AsNoTracking(),
                pageIndex,
                15);

            var pageControl = new PageControlViewModel {
                TotalPages = paginatedProducts.TotalPages,
                CurrentPage = pageIndex,
                Controller = "Home",
                Action = "ViewMore"
            };
            var viewModel = new HomeViewModel {
                PageControl = pageControl,
                Products = [.. paginatedProducts]
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Search(ProductSearchInput input) {
            ProductSearchViewModel viewModel;

            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

            var productsQuery = _context.Products.Where(p => p.Stock > 0);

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
                "oldest" => productsQuery.OrderBy(p => p.CreatedAt),
                _ => productsQuery.OrderByDescending(p => p.CreatedAt)
            };

            input.PageIndex = Math.Max(1, input.PageIndex);
            input.PageSize = Math.Clamp(input.PageSize, 10, 50);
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
