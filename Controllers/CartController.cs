using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using System.Security.Claims;

namespace PhoneStore.Controllers;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Cart
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = new List<CartItem>();

        if (userId != null)
        {
            cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId)
                .ToListAsync();
        }
        else
        {
            // For anonymous users, we'll use session
            var cart = HttpContext.Session.GetString("Cart");
            if (!string.IsNullOrEmpty(cart))
            {
                var cartData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cart);
                foreach (var item in cartData)
                {
                    var product = await _context.Products.FindAsync(item.Key);
                    if (product != null)
                    {
                        cartItems.Add(new CartItem
                        {
                            ProductId = item.Key,
                            Product = product,
                            Quantity = item.Value,
                            UserId = "anonymous"
                        });
                    }
                }
            }
        }

        return View(cartItems);
    }

    // POST: Cart/AddToCart
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
            }
            return NotFound();
        }

        if (userId != null)
        {
            // For authenticated users, save to database
            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var cartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = quantity,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
        }
        else
        {
            // For anonymous users, use session
            var cart = HttpContext.Session.GetString("Cart");
            var cartData = !string.IsNullOrEmpty(cart) 
                ? System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cart) 
                : new Dictionary<int, int>();

            if (cartData.ContainsKey(productId))
            {
                cartData[productId] += quantity;
            }
            else
            {
                cartData[productId] = quantity;
            }

            HttpContext.Session.SetString("Cart", System.Text.Json.JsonSerializer.Serialize(cartData));
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.Headers["Accept"].ToString().Contains("application/json"))
        {
            int totalCount = 0;
            if (userId != null)
            {
                totalCount = await _context.CartItems.Where(ci => ci.UserId == userId).SumAsync(ci => ci.Quantity);
            }
            else
            {
                var cartStr = HttpContext.Session.GetString("Cart");
                if (!string.IsNullOrEmpty(cartStr))
                {
                    var cData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cartStr);
                    totalCount = cData != null ? cData.Values.Sum() : 0;
                }
            }

            return Json(new { 
                success = true, 
                message = "Đã thêm vào giỏ hàng thành công!",
                cartCount = totalCount,
                productId = product.Id,
                productName = product.Name,
                productPrice = product.Price.ToString("N0") + " ₫",
                productImage = !string.IsNullOrEmpty(product.ImageUrl) ? product.ImageUrl : "/images/products/default.png"
            });
        }
        TempData["SuccessMessage"] = "Sản phẩm đã được thêm vào giỏ hàng!";
        return RedirectToAction(nameof(Index));
    }

    // POST: Cart/UpdateQuantity
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId != null)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == productId);

            if (cartItem != null)
            {
                if (quantity <= 0)
                {
                    _context.CartItems.Remove(cartItem);
                }
                else
                {
                    cartItem.Quantity = quantity;
                    cartItem.UpdatedAt = DateTime.UtcNow;
                }
                await _context.SaveChangesAsync();
            }
        }
        else
        {
            var cart = HttpContext.Session.GetString("Cart");
            if (!string.IsNullOrEmpty(cart))
            {
                var cartData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cart);
                if (quantity <= 0)
                {
                    cartData.Remove(productId);
                }
                else
                {
                    cartData[productId] = quantity;
                }
                HttpContext.Session.SetString("Cart", System.Text.Json.JsonSerializer.Serialize(cartData));
            }
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.Headers["Accept"].ToString().Contains("application/json"))
        {
            return Json(new { success = true });
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: Cart/RemoveFromCart
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId != null)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == productId);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
        }
        else
        {
            var cart = HttpContext.Session.GetString("Cart");
            if (!string.IsNullOrEmpty(cart))
            {
                var cartData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cart);
                cartData.Remove(productId);
                HttpContext.Session.SetString("Cart", System.Text.Json.JsonSerializer.Serialize(cartData));
            }
        }

        TempData["SuccessMessage"] = "Sản phẩm đã được xóa khỏi giỏ hàng!";
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.Headers["Accept"].ToString().Contains("application/json"))
        {
            return Json(new { success = true });
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: Cart/ClearCart
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearCart()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId != null)
        {
            var cartItems = await _context.CartItems
                .Where(ci => ci.UserId == userId)
                .ToListAsync();

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();
        }
        else
        {
            HttpContext.Session.Remove("Cart");
        }

        TempData["SuccessMessage"] = "Giỏ hàng đã được làm trống!";
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.Headers["Accept"].ToString().Contains("application/json"))
        {
            return Json(new { success = true });
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Cart/GetCartCount
    [HttpGet]
    public async Task<IActionResult> GetCartCount()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int count = 0;

        if (userId != null)
        {
            count = await _context.CartItems
                .Where(ci => ci.UserId == userId)
                .SumAsync(ci => ci.Quantity);
        }
        else
        {
            var cart = HttpContext.Session.GetString("Cart");
            if (!string.IsNullOrEmpty(cart))
            {
                var cartData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cart);
                count = cartData.Values.Sum();
            }
        }

        return Json(new { count });
    }
} 