
using EcoWebApp;
using EcoWebApp.Areas.Admin.Models;
using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductManagerController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductManagerController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PRODUCTS
    public async Task<IActionResult> Index(ProductSearchInput input)    
    {
        ProductSearchViewModel viewModel;
        // get with deleted
        var productsQuery = _context.Products.IgnoreQueryFilters(); 
        var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();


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
        //return View(await _context.Products.Include(p => p.Category).ToListAsync());
    }

    // GET: PRODUCTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // GET: PRODUCTS/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
        return View();
    }

    // POST: PRODUCTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductInput product)
    {
        if (ModelState.IsValid)
        {
            var newProduct = new Product {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                Author = product.Author,
                Publisher = product.Publisher,
                CreatedAt = DateTime.Now
            };
            var imgUrl = await SaveImageAsync(product.Image);
            newProduct.ImageUrl = imgUrl;

            _context.Add(newProduct);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // GET: PRODUCTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
        ProductInput view = new() { 
            Name = product.Name,
            Description = product.Description != null ? product.Description : "",
            Price = product.Price,
            Stock = product.Stock,
            CategoryId = product.CategoryId,
            Author = product.Author,
            Publisher = product.Publisher
        };
        return View(view);
    }

    // POST: PRODUCTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, ProductInput product)
    {
        if (id == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var existingProduct = await _context.Products.FindAsync(id);
                if (existingProduct == null)
                {
                    return NotFound();
                }

                // Update the existing product with values from the input
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.Stock = product.Stock;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.Author = product.Author;
                existingProduct.Publisher = product.Publisher;

                // Save the updated image URL if a new image is uploaded
                if (product.Image != null)
                {
                    var imgUrl = await SaveImageAsync(product.Image);
                    existingProduct.ImageUrl = imgUrl;
                }

                _context.Update(existingProduct);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                    return NotFound();
                
            }
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // GET: PRODUCTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // POST: PRODUCTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var product = await _context.Products.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id);
        if (product != null)
        {
            product.IsDeleted = !product.IsDeleted; // xóa mềm - switch
            _context.Products.Update(product);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    private string GetUniqueFileName(string fileName) {
        fileName = Path.GetFileName(fileName);
        return string.Concat("Product_", Guid.NewGuid().ToString().AsSpan(0, 4), Path.GetExtension(fileName));
    }
    private async Task<string> SaveImageAsync(IFormFile imageFile) {
        if (imageFile == null || imageFile.Length == 0) {
            return string.Empty;
        }
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "uploads", "products");
        if (!Directory.Exists(uploadsFolder)) {
            Directory.CreateDirectory(uploadsFolder);
        }
        var uniqueFileName = GetUniqueFileName(imageFile.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);
        using (var fileStream = new FileStream(filePath, FileMode.Create)) {
            await imageFile.CopyToAsync(fileStream);
        }
        return "/img/uploads/products/" + uniqueFileName; // Return the relative path to be stored in the database
    }
    private bool ProductExists(int? id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
}
