using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;

namespace PhoneStore.Controllers
{
    public class AccessoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccessoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Accessories
        public async Task<IActionResult> Index(string searchString, string sortOrder, string brand, string priceRange, List<string> colors, string rating)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentSort"] = sortOrder;
            ViewData["CurrentBrand"] = brand;
            ViewData["CurrentPriceRange"] = priceRange;

            var products = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Category.Name.Contains("Accessory") || p.Category.Name.Contains("Phụ kiện"));

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Name.Contains(searchString) || p.Brand.Contains(searchString));
            }

            // Brand filter
            if (!string.IsNullOrEmpty(brand))
            {
                products = products.Where(p => p.Brand == brand);
            }

            // Price range filter
            if (!string.IsNullOrEmpty(priceRange))
            {
                var priceParts = priceRange.Split('-');
                if (priceParts.Length == 2 && decimal.TryParse(priceParts[0], out decimal minPrice) && decimal.TryParse(priceParts[1], out decimal maxPrice))
                {
                    products = products.Where(p => p.Price >= minPrice && p.Price <= maxPrice);
                }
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

            // Get categories for filter
            ViewBag.Categories = await _context.Categories
                .Where(c => c.IsActive && (c.Name.Contains("Accessory") || c.Name.Contains("Phụ kiện")))
                .ToListAsync();

            return View(await products.ToListAsync());
        }

        // GET: Accessories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // Get related products
            ViewBag.RelatedProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id)
                .Take(4)
                .ToListAsync();

            // Get reviews
            var reviews = await _context.Reviews
                .Where(r => r.ProductId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewBag.Reviews = reviews;
            ViewBag.AverageRating = reviews.Any() ? reviews.Average(r => r.Rating).ToString("F1") : "0.0";

            return View(product);
        }
    }
} 