using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace PhoneStore.ViewComponents
{
    public class CartBadgeViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public CartBadgeViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = ((ClaimsPrincipal)User).FindFirstValue(ClaimTypes.NameIdentifier);
            int cartItemCount = 0;
            
            if (!string.IsNullOrEmpty(userId))
            {
                cartItemCount = await _context.CartItems
                    .Where(c => c.UserId == userId)
                    .SumAsync(c => c.Quantity);
            }
            else
            {
                var cart = HttpContext.Session.GetString("Cart");
                if (!string.IsNullOrEmpty(cart))
                {
                    try
                    {
                        var cartData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cart);
                        if (cartData != null)
                        {
                            cartItemCount = cartData.Values.Sum();
                        }
                    }
                    catch
                    {
                        cartItemCount = 0;
                    }
                }
            }

            return View(cartItemCount);
        }
    }
} 