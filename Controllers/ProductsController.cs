using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using System.Security.Claims;
using System.Linq;
using Microsoft.Extensions.Localization;

namespace PhoneStore.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IStringLocalizer<ProductsController> _localizer;

    public ProductsController(ApplicationDbContext context, IStringLocalizer<ProductsController> localizer)
    {
        _context = context;
        _localizer = localizer;
    }

    // GET: Products
    public async Task<IActionResult> Index(int? categoryId, int? subcategoryId, string searchString, string sortOrder, string priceRange, List<string> brands, string brand, string category, List<string> colors, string rating, string storage)
    {
        ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentCategory"] = categoryId;
        ViewData["CurrentSubcategory"] = subcategoryId;
        ViewData["CurrentSort"] = sortOrder;
        ViewData["CurrentPriceRange"] = priceRange;
        ViewData["CurrentStorage"] = storage;

        var productsQuery = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Subcategory)
            .AsQueryable();

        // Filter by categoryId
        if (categoryId.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
        }

        // Filter by subcategoryId
        if (subcategoryId.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.SubcategoryId == subcategoryId);
        }

        // Filter by category name
        if (!string.IsNullOrEmpty(category))
        {
            var cat = await _context.Categories.FirstOrDefaultAsync(c => c.Name == category);
            if (cat != null)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == cat.Id);
                ViewData["CurrentCategory"] = cat.Id;
                categoryId = cat.Id;
            }
        }

        // Materialize in memory to support exact decimal sorting/filtering & case-insensitive Unicode search on SQLite
        IEnumerable<Product> products = await productsQuery.ToListAsync();

        // Filter by brand
        if (!string.IsNullOrEmpty(brand))
        {
            products = products.Where(p => string.Equals(p.Brand, brand, StringComparison.OrdinalIgnoreCase));
        }

        // Filter by storage
        if (!string.IsNullOrEmpty(storage))
        {
            products = products.Where(p => p.Storage != null && p.Storage.Contains(storage, StringComparison.OrdinalIgnoreCase));
        }

        // Case-insensitive search by name, model, category, or description
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var term = searchString.Trim();
            products = products.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (p.Model != null && p.Model.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                (p.Category != null && p.Category.Name.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                (p.Subcategory != null && p.Subcategory.Name.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                (p.Color != null && p.Color.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                (p.Description != null && p.Description.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        // Filter by price range (exact decimal numeric comparison)
        if (!string.IsNullOrEmpty(priceRange) && priceRange.Contains("-"))
        {
            var parts = priceRange.Split('-');
            if (decimal.TryParse(parts[0], out decimal min) && decimal.TryParse(parts[1], out decimal max))
            {
                products = products.Where(p => p.Price >= min && p.Price <= max);
            }
        }

        // Filter by brands (checkbox)
        if (brands != null && brands.Count > 0)
        {
            products = products.Where(p => p.Brand != null && brands.Contains(p.Brand));
        }

        // Filter by colors (checkbox)
        if (colors != null && colors.Count > 0)
        {
            products = products.Where(p => p.Color != null && colors.Any(c => p.Color.Contains(c, StringComparison.OrdinalIgnoreCase)));
        }

        // Filter by rating
        if (!string.IsNullOrEmpty(rating) && int.TryParse(rating, out int ratingValue))
        {
            var ratedProductIds = await _context.Reviews
                .GroupBy(r => r.ProductId)
                .Where(g => g.Average(r => r.Rating) >= ratingValue)
                .Select(g => g.Key)
                .ToListAsync();
            products = products.Where(p => ratedProductIds.Contains(p.Id));
        }

        // Sort (safe on SQLite for decimal Price!)
        products = sortOrder switch
        {
            "name_desc" => products.OrderByDescending(p => p.Name),
            "Price" => products.OrderBy(p => p.Price),
            "price_desc" => products.OrderByDescending(p => p.Price),
            "popular" => products.OrderByDescending(p => p.ViewCount),
            _ => products.OrderBy(p => p.Id)
        };

        // Get categories and subcategories for TopZone horizontal pill filter
        var categories = await _context.Categories
            .Include(c => c.Subcategories.Where(s => s.IsActive))
            .Where(c => c.IsActive)
            .OrderBy(c => c.Id)
            .ToListAsync();

        ViewBag.Categories = categories;
        if (categoryId.HasValue)
        {
            var currentCat = categories.FirstOrDefault(c => c.Id == categoryId.Value);
            ViewBag.CurrentCategoryObj = currentCat;
            ViewBag.Subcategories = currentCat?.Subcategories?.OrderBy(s => s.Id).ToList() ?? new List<Subcategory>();
        }
        else
        {
            ViewBag.CurrentCategoryObj = null;
            ViewBag.Subcategories = new List<Subcategory>();
        }

        return View(products.ToList());
    }

    private string GetLocalizedCategoryName(string categoryName)
    {
        return categoryName switch
        {
            "Điện thoại" => _localizer["Phones"],
            "Máy tính bảng" => _localizer["Tablets"],
            "Phụ kiện" => _localizer["Accessories"],
            "Thiết bị đeo" => _localizer["Wearables"],
            _ => categoryName
        };
    }

    // GET: Products/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        // Tăng lượt xem
        product.ViewCount++;
        await _context.SaveChangesAsync();

        // Get related products
        var relatedProducts = await _context.Products
            .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id)
            .Take(4)
            .ToListAsync();
        ViewBag.RelatedProducts = relatedProducts;

        // Lấy đánh giá và điểm trung bình
        var reviews = await _context.Reviews
            .Where(r => r.ProductId == product.Id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        ViewBag.Reviews = reviews;
        ViewBag.AverageRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 1) : 0;

        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int productId, int rating, string comment)
    {
        var userName = User.FindFirstValue(ClaimTypes.Name) ?? "Ẩn danh";
        var product = await _context.Products.FindAsync(productId);
        
        if (product == null)
        {
            return NotFound();
        }
        
        var review = new Review
        {
            ProductId = productId,
            UserName = userName,
            Rating = rating,
            Comment = comment,
            CreatedAt = DateTime.UtcNow
        };
        
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        
        TempData["SuccessMessage"] = "Đánh giá của bạn đã được gửi!";
        return RedirectToAction(nameof(Details), new { id = productId });
    }

    [HttpGet]
    public JsonResult Suggest(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return Json(Array.Empty<object>());
        }
        var cleanTerm = term.Trim();
        var suggestions = _context.Products
            .AsNoTracking()
            .ToList()
            .Where(p => p.Name.Contains(cleanTerm, StringComparison.OrdinalIgnoreCase)
                     || (p.Model != null && p.Model.Contains(cleanTerm, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(p => p.ViewCount)
            .Take(6)
            .Select(p => new {
                id = p.Id,
                name = p.Name,
                price = p.Price.ToString("N0") + "₫",
                image = p.ImageUrl
            })
            .ToList();
        return Json(suggestions);
    }
} 