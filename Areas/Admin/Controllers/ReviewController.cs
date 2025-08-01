using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using System.Linq;
using System.Threading.Tasks;
using PhoneStore.Models;
using X.PagedList;

namespace PhoneStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? productId, int? rating, int page = 1, int pageSize = 10)
        {
            var reviews = _context.Reviews.Include(r => r.Product).AsQueryable();
            if (productId.HasValue)
            {
                reviews = reviews.Where(r => r.ProductId == productId);
            }
            if (rating.HasValue)
            {
                reviews = reviews.Where(r => r.Rating == rating);
            }
            var products = await _context.Products.OrderBy(p => p.Name).ToListAsync();
            ViewBag.Products = products;
            ViewBag.SelectedProductId = productId;
            ViewBag.SelectedRating = rating;
            var pagedReviews = await reviews.OrderByDescending(r => r.CreatedAt).ToPagedListAsync(page, pageSize);
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = pagedReviews.PageCount;
            return View(pagedReviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
                await LogActivity("DeleteReview", "Review", review.Id, $"Admin xóa đánh giá sản phẩm: {review.ProductId} - {review.UserName}");
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ExportToExcel(int? productId, int? rating)
        {
            var reviews = _context.Reviews.Include(r => r.Product).AsQueryable();
            if (productId.HasValue)
            {
                reviews = reviews.Where(r => r.ProductId == productId);
            }
            if (rating.HasValue)
            {
                reviews = reviews.Where(r => r.Rating == rating);
            }
            var data = await reviews.OrderByDescending(r => r.CreatedAt).ToListAsync();
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Sản phẩm,Người đánh giá,Số sao,Nhận xét,Ngày");
            foreach (var r in data)
            {
                csv.AppendLine($"\"{r.Product?.Name}\",\"{r.UserName}\",{r.Rating},\"{r.Comment?.Replace("\"", "''") ?? ""}\",{r.CreatedAt:dd/MM/yyyy HH:mm}");
            }
            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "reviews.csv");
        }

        private async Task LogActivity(string action, string? entity, int? entityId, string? description)
        {
            var userId = User.Identity?.Name ?? "Unknown";
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var log = new ActivityLog
            {
                UserId = userId,
                UserName = userId,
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
    }
} 