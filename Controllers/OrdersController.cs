using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using PhoneStore.Services;
using PhoneStore.ViewModels;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;

namespace PhoneStore.Controllers;

public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailSender _emailSender;
    private readonly IVoucherService _voucherService;
    private readonly IConfiguration _configuration;

    public OrdersController(ApplicationDbContext context, IEmailSender emailSender, IVoucherService voucherService, IConfiguration configuration)
    {
        _context = context;
        _emailSender = emailSender;
        _voucherService = voucherService;
        _configuration = configuration;
    }

    // GET: Orders/Checkout
    public async Task<IActionResult> Checkout(string voucherCode)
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
            var cart = HttpContext.Session.GetString("Cart");
            if (!string.IsNullOrEmpty(cart))
            {
                var cartData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cart);
                if (cartData != null)
                {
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
        }
        if (!cartItems.Any())
        {
            return RedirectToAction("Index", "Cart");
        }
        decimal discount = 0;
        string voucherError = null;
        if (!string.IsNullOrEmpty(voucherCode) && userId != null)
        {
            var result = await _voucherService.ValidateAsync(userId, voucherCode, cartItems.Sum(i => i.Product.Price * i.Quantity), cartItems.Select(i => i.ProductId));
            if (result.IsValid)
                discount = result.DiscountAmount;
            else
                voucherError = result.Error;
        }
        ViewBag.DiscountAmount = discount;
        ViewBag.VoucherError = voucherError;
        ViewBag.VoucherCode = voucherCode;

        // Lấy danh sách voucher hợp lệ của user
        if (userId != null)
        {
            var cartTotal = cartItems.Sum(i => i.Product.Price * i.Quantity);
            Console.WriteLine($"[Checkout] User {userId}, tổng giỏ hàng: {cartTotal:N0}₫");
            
            // Kiểm tra tất cả voucher của user
            var allUserVouchers = await _voucherService.GetUserVouchersAsync(userId);
            Console.WriteLine($"[Checkout] User có tổng cộng {allUserVouchers.Count()} voucher");
            
            foreach (var uv in allUserVouchers)
            {
                Console.WriteLine($"[Checkout] Voucher {uv.Voucher.Code}: Active={uv.Voucher.IsActive}, Start={uv.Voucher.StartDate:yyyy-MM-dd}, End={uv.Voucher.EndDate:yyyy-MM-dd}, MinTotal={uv.Voucher.MinOrderTotal:N0}₫, Used={uv.Voucher.UsedCount}/{uv.Voucher.GlobalUsageLimit}, Redeemed={uv.RedeemedCount}/{uv.Voucher.PerUserUsageLimit}");
            }
            
            // Sử dụng method mới để lấy voucher hợp lệ
            var usableVouchers = await _voucherService.GetUserUsableVouchersAsync(userId, cartTotal);
            Console.WriteLine($"[Checkout] Tìm thấy {usableVouchers.Count()} voucher hợp lệ");
            
            // Log thông tin từng voucher
            foreach (var voucher in usableVouchers)
            {
                Console.WriteLine($"[Checkout] Voucher {voucher.Code}: MinOrderTotal={voucher.MinOrderTotal:N0}₫, Discount={voucher.DiscountValue} {(voucher.Type == VoucherType.FixedAmount ? "₫" : "%")}");
            }
            
            ViewBag.UsableVouchers = usableVouchers.ToList();
        }
        else
        {
            ViewBag.UsableVouchers = new List<PhoneStore.Models.Voucher>();
        }

        // Tính phí vận chuyển mặc định
        decimal shippingFee = 0;
        // Nếu có địa chỉ, tính phí theo địa chỉ
        if (!string.IsNullOrEmpty(ViewBag.ShippingAddress as string))
        {
            var addr = (ViewBag.ShippingAddress as string).ToLower();
            if (addr.Contains("hồ chí minh") || addr.Contains("ho chi minh") || addr.Contains("tp.hcm") || addr.Contains("tphcm"))
                shippingFee = 30000;
            else if (addr.Contains("hà nội") || addr.Contains("ha noi"))
                shippingFee = 60000;
            else
                shippingFee = 50000;
        }
        else
        {
            shippingFee = 30000; // mặc định nếu chưa nhập địa chỉ là HCM
        }
        return View(new CheckoutViewModel { CartItems = cartItems, ShippingFee = shippingFee });
    }

    // POST: Orders/Checkout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        try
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
                var cart = HttpContext.Session.GetString("Cart");
                if (!string.IsNullOrEmpty(cart))
                {
                    var cartData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(cart);
                    if (cartData != null)
                    {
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
            }
            // Tính phí vận chuyển dựa trên địa chỉ nhập vào
            decimal shippingFee = 0;
            if (!string.IsNullOrEmpty(model.ShippingAddress))
            {
                var addr = model.ShippingAddress.ToLower();
                if (addr.Contains("hồ chí minh") || addr.Contains("ho chi minh") || addr.Contains("tp.hcm") || addr.Contains("tphcm"))
                    shippingFee = 30000;
                else if (addr.Contains("hà nội") || addr.Contains("ha noi"))
                    shippingFee = 60000;
                else
                    shippingFee = 50000;
            }
            else
            {
                shippingFee = 30000;
            }
            if (!ModelState.IsValid)
            {
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    foreach (var error in errors)
                    {
                        Console.WriteLine($"[ModelState Error] Field: {key}, Error: {error.ErrorMessage}");
                    }
                }
                var vm = new CheckoutViewModel {
                    CartItems = cartItems,
                    CustomerName = model.CustomerName,
                    PhoneNumber = model.PhoneNumber,
                    Email = model.Email,
                    ShippingAddress = model.ShippingAddress,
                    Notes = model.Notes,
                    VoucherCode = model.VoucherCode,
                    paymentMethod = model.paymentMethod,
                    ShippingFee = shippingFee
                };
                return View(vm);
            }
            if (cartItems == null || !cartItems.Any())
            {
                ViewBag.OrderError = "Giỏ hàng của bạn đang trống.";
                var vm = new CheckoutViewModel { CartItems = cartItems, ShippingFee = shippingFee };
                return View(vm);
            }
            decimal discount = 0;
            if (!string.IsNullOrEmpty(model.VoucherCode) && userId != null)
            {
                var result = await _voucherService.ValidateAsync(userId, model.VoucherCode, cartItems.Sum(i => i.Product.Price * i.Quantity), cartItems.Select(i => i.ProductId));
                if (result.IsValid)
                    discount = result.DiscountAmount;
                else
                {
                    ViewBag.VoucherError = result.Error;
                    ViewBag.VoucherCode = model.VoucherCode;
                    ViewBag.DiscountAmount = 0;
                    ViewBag.CustomerName = model.CustomerName;
                    ViewBag.PhoneNumber = model.PhoneNumber;
                    ViewBag.Email = model.Email;
                    ViewBag.ShippingAddress = model.ShippingAddress;
                    ViewBag.Notes = model.Notes;
                    ViewBag.OrderError = "Mã voucher không hợp lệ.";
                    Console.WriteLine($"[Checkout] Voucher không hợp lệ: {result.Error}");
                    var vm = new CheckoutViewModel {
                        CartItems = cartItems,
                        CustomerName = model.CustomerName,
                        PhoneNumber = model.PhoneNumber,
                        Email = model.Email,
                        ShippingAddress = model.ShippingAddress,
                        Notes = model.Notes,
                        VoucherCode = model.VoucherCode,
                        paymentMethod = model.paymentMethod,
                        ShippingFee = shippingFee
                    };
                    return View(vm);
                }
            }
            
            var rawTotal = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);
            discount = Math.Min(discount, rawTotal); // Không cho giảm quá tổng tiền
            var finalTotal = Math.Max(0, rawTotal - discount) + shippingFee;

            // Tạo Order từ ViewModel
            var order = new Order
            {
                CustomerName = model.CustomerName,
                ShippingAddress = model.ShippingAddress,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                Notes = model.Notes,
                VoucherCode = model.VoucherCode,
                TotalAmount = finalTotal,
                UserId = userId ?? "anonymous",
                Status = "Pending",
                DiscountApplied = discount,
                ShippingFee = shippingFee,
                OrderItems = cartItems.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.Product.Price
                }).ToList()
            };
            
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            if (!string.IsNullOrEmpty(model.VoucherCode) && discount > 0 && userId != null)
            {
                await _voucherService.RedeemAsync(userId, model.VoucherCode, order.Id, discount);
            }

            // Xóa giỏ hàng ngay sau khi lưu đơn thành công
            if (userId != null)
            {
                var userCartItems = await _context.CartItems
                    .Where(ci => ci.UserId == userId)
                    .ToListAsync();
                _context.CartItems.RemoveRange(userCartItems);
                await _context.SaveChangesAsync();
            }
            else
            {
                HttpContext.Session.Remove("Cart");
            }

            // Gửi email xác nhận chạy nền (không chặn trang thanh toán nếu SMTP chậm hoặc bị chặn cổng trên cloud)
            if (!string.IsNullOrWhiteSpace(order.Email))
            {
                var recipientEmail = order.Email;
                var htmlMessage = GenerateOrderConfirmationEmail(order, cartItems);
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailSender.SendEmailAsync(recipientEmail, "Xác nhận đơn hàng - PhoneStore", htmlMessage);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Checkout] Gửi email nền thất bại: {ex.Message}");
                    }
                });
            }

            // Lưu OrderId vào Session để khách vãng lai chỉ xem được đúng đơn hàng của chính họ (chống IDOR)
            var existingIdsRaw = HttpContext.Session.GetString("GuestOrderIds") ?? "";
            var idSet = existingIdsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
            idSet.Add(order.Id.ToString());
            HttpContext.Session.SetString("GuestOrderIds", string.Join(",", idSet));

            Console.WriteLine($"[Checkout] Đặt hàng thành công #{order.Id}");
            if (model.paymentMethod == "bank")
            {
                return RedirectToAction("BankTransferInfo", new { orderId = order.Id });
            }
            return RedirectToAction(nameof(OrderConfirmation), new { id = order.Id });
        }
        catch (Exception ex)
        {
            ViewBag.OrderError = "Có lỗi xảy ra khi đặt hàng: " + ex.Message;
            Console.WriteLine($"[Checkout] Exception: {ex}");
            var vm = new CheckoutViewModel {
                CartItems = new List<CartItem>(),
                ShippingFee = 0
            };
            return View(vm);
        }
    }

    private bool CanAccessOrder(Order order)
    {
        if (User.IsInRole("Admin") || User.IsInRole("WarehouseStaff"))
            return true;

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(currentUserId) && order.UserId == currentUserId)
            return true;

        var guestIdsRaw = HttpContext.Session.GetString("GuestOrderIds") ?? "";
        var guestIds = guestIdsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries);
        return guestIds.Contains(order.Id.ToString());
    }

    // GET: Orders/OrderConfirmation/5
    public async Task<IActionResult> OrderConfirmation(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null || !CanAccessOrder(order))
        {
            return NotFound();
        }

        return View(order);
    }

    // GET: Orders/MyOrders
    [Authorize]
    public async Task<IActionResult> MyOrders()
    {
        var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    // GET: Orders/Details/5
    [Authorize]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string cancelReason)
    {
        var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        if (order == null)
        {
            return NotFound();
        }
        if (order.Status == "Cancelled" || order.Status == "Delivered")
        {
            TempData["CancelError"] = "Đơn hàng đã được giao hoặc đã hủy, không thể hủy.";
            return RedirectToAction("MyOrders");
        }
        
        // Kiểm tra lý do hủy đơn
        if (string.IsNullOrEmpty(cancelReason))
        {
            TempData["CancelError"] = "Vui lòng chọn lý do hủy đơn.";
            return RedirectToAction("MyOrders");
        }
        
        order.Status = "Cancelled";
        order.Notes = string.IsNullOrEmpty(order.Notes) ? 
            $"Lý do hủy: {cancelReason}" : 
            $"{order.Notes}\nLý do hủy: {cancelReason}";
        
        await _context.SaveChangesAsync();
        TempData["CancelSuccess"] = $"Đã hủy đơn hàng #{order.Id} thành công. Lý do: {cancelReason}";
        return RedirectToAction("MyOrders");
    }

    // Hiển thị thông tin chuyển khoản ngân hàng thủ công
    [HttpGet]
    public async Task<IActionResult> BankTransferInfo(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null || !CanAccessOrder(order))
        {
            return NotFound();
        }

        var bankInfo = _configuration.GetSection("BankTransfer");
        ViewBag.BankName = bankInfo["BankName"];
        ViewBag.AccountNumber = bankInfo["AccountNumber"];
        ViewBag.AccountHolder = bankInfo["AccountHolder"];
        ViewBag.Branch = bankInfo["Branch"];
        ViewBag.OrderId = orderId;
        return View();
    }

    private async Task LogActivity(string action, string? entity, int? entityId, string? description)
    {
        var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
        var userName = User.Identity?.Name;
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var log = new ActivityLog
        {
            UserId = userId,
            UserName = userName,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            Description = description,
            Timestamp = DateTime.Now,
            IpAddress = ip
        };
        _context.ActivityLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmReceived(int id)
    {
        var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        if (order == null)
        {
            return NotFound();
        }
        if (order.Status == "Delivered")
        {
            order.Status = "Completed";
            await _context.SaveChangesAsync();
        }
        // Ghi nhật ký hoạt động
        await LogActivity("ConfirmReceived", "Order", order.Id, $"Khách hàng xác nhận đã nhận hàng cho đơn #{order.Id}");
        var firstProductId = order.OrderItems.FirstOrDefault()?.ProductId;
        if (firstProductId != null)
        {
            return RedirectToAction("Details", "Products", new { id = firstProductId, tab = "reviews" });
        }
        return RedirectToAction("MyOrders");
    }

    [Authorize]
    public IActionResult Reorder(int id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return RedirectToAction("Login", "Account");
        var order = _context.Orders
            .Where(o => o.Id == id && o.UserId == userId)
            .Select(o => new { o.Id, o.OrderItems })
            .FirstOrDefault();
        if (order == null) return NotFound();
        foreach (var item in order.OrderItems)
        {
            var cartItem = _context.CartItems.FirstOrDefault(c => c.UserId == userId && c.ProductId == item.ProductId);
            if (cartItem != null)
            {
                cartItem.Quantity += item.Quantity;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    UserId = userId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                });
            }
        }
        _context.SaveChanges();
        TempData["SuccessMessage"] = "Đã thêm lại sản phẩm vào giỏ hàng!";
        return RedirectToAction("Index", "Cart");
    }

    private string GenerateOrderConfirmationEmail(Order order, List<CartItem> cartItems)
    {
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Order Confirmation</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 20px; background-color: #f8f9fa; }}
        .order-details {{ background-color: white; padding: 20px; margin: 20px 0; border-radius: 5px; }}
        .item {{ border-bottom: 1px solid #eee; padding: 10px 0; }}
        .total {{ font-weight: bold; font-size: 18px; text-align: right; margin-top: 20px; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Order Confirmation</h1>
            <p>Thank you for your order!</p>
        </div>
        
        <div class='content'>
            <div class='order-details'>
                <h2>Order #{order.Id}</h2>
                <p><strong>Order Date:</strong> {order.OrderDate:dd/MM/yyyy HH:mm}</p>
                <p><strong>Customer:</strong> {System.Net.WebUtility.HtmlEncode(order.CustomerName)}</p>
                <p><strong>Email:</strong> {System.Net.WebUtility.HtmlEncode(order.Email ?? "")}</p>
                <p><strong>Phone:</strong> {System.Net.WebUtility.HtmlEncode(order.PhoneNumber)}</p>
                <p><strong>Shipping Address:</strong> {System.Net.WebUtility.HtmlEncode(order.ShippingAddress)}</p>
                
                <h3>Order Items:</h3>";

        foreach (var item in cartItems)
        {
            html += $@"
                <div class='item'>
                    <p><strong>{System.Net.WebUtility.HtmlEncode(item.Product?.Name ?? "")}</strong></p>
                    <p>Quantity: {item.Quantity} x {item.Product?.Price:N0}₫ = {(item.Quantity * (item.Product?.Price ?? 0)):N0}₫</p>
                </div>";
        }

        html += $@"
                <div class='total'>
                    <p>Total Amount: ${order.TotalAmount:N2}</p>
                </div>
            </div>
            
            <div class='footer'>
                <p>Thank you for shopping with PhoneStore!</p>
                <p>If you have any questions, please contact our support team.</p>
            </div>
        </div>
    </div>
</body>
</html>";

        return html;
    }
} 