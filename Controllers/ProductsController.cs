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
    public async Task<IActionResult> Index(int? categoryId, string searchString, string sortOrder, string priceRange, List<string> brands, string brand, string category, List<string> colors, string rating)
    {
        ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentCategory"] = categoryId;

        var products = from p in _context.Products
                      select p;

        // Filter by categoryId
        if (categoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == categoryId);
        }

        // Filter by category name (from Home/Index.cshtml)
        if (!string.IsNullOrEmpty(category))
        {
            var cat = await _context.Categories.FirstOrDefaultAsync(c => c.Name == category);
            if (cat != null)
            {
                products = products.Where(p => p.CategoryId == cat.Id);
                ViewData["CurrentCategory"] = cat.Id;
            }
        }

        // Filter by brand (from Home/Index.cshtml)
        if (!string.IsNullOrEmpty(brand))
        {
            products = products.Where(p => p.Brand == brand);
        }

        // Search by name
        if (!String.IsNullOrEmpty(searchString))
        {
            products = products.Where(p => p.Name.Contains(searchString) || p.Brand.Contains(searchString));
        }

        // Filter by price range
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
            products = products.Where(p => brands.Contains(p.Brand));
        }

        // Filter by colors (checkbox)
        if (colors != null && colors.Count > 0)
        {
            products = products.Where(p => colors.Contains(p.Color));
        }

        // Filter by rating
        if (!string.IsNullOrEmpty(rating) && int.TryParse(rating, out int ratingValue))
        {
            products = products.Where(p => _context.Reviews
                .Where(r => r.ProductId == p.Id)
                .Any() && _context.Reviews
                .Where(r => r.ProductId == p.Id)
                .Average(r => r.Rating) >= ratingValue);
        }

        // Sort
        switch (sortOrder)
        {
            case "name_desc":
                products = products.OrderByDescending(p => p.Name);
                break;
            case "Price":
                products = products.OrderBy(p => p.Price);
                break;
            case "price_desc":
                products = products.OrderByDescending(p => p.Price);
                break;
            default:
                products = products.OrderBy(p => p.Name);
                break;
        }

        // Get categories for filter sidebar
        var categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
        
        // Localize category names
        foreach (var cat in categories)
        {
            cat.Name = GetLocalizedCategoryName(cat.Name);
        }
        
        ViewBag.Categories = categories;

        return View(await products.ToListAsync());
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
        var suggestions = _context.Products
            .Where(p => p.Name.Contains(term))
            .OrderByDescending(p => p.UpdatedAt)
            .Take(5)
            .Select(p => new {
                id = p.Id,
                name = p.Name,
                image = p.ImageUrl
            })
            .ToList();
        return Json(suggestions);
    }
} 