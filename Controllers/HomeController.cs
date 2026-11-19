using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using Microsoft.Extensions.Localization;

namespace PhoneStore.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IStringLocalizer<HomeController> _localizer;

    public HomeController(ApplicationDbContext context, IStringLocalizer<HomeController> localizer)
    {
        _context = context;
        _localizer = localizer;
    }

    public IActionResult Index()
    {
        // Get theme from middleware
        ViewBag.Theme = HttpContext.Items["Theme"] as string ?? "dark";
        
        var appleCategories = _context.Categories
            .Include(c => c.Products)
            .Include(c => c.Subcategories)
            .Where(c => c.IsActive)
            .OrderBy(c => c.Id)
            .ToList();

        var featuredProducts = _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsFeatured)
            .OrderBy(p => p.Id)
            .Take(12)
            .ToList();

        var reviews = _context.Reviews
            .OrderByDescending(r => r.Id)
            .Take(6)
            .ToList();

        ViewBag.AppleCategories = appleCategories;
        ViewBag.Reviews = reviews;
        return View(featuredProducts);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Contact()
    {
        ViewBag.Title = _localizer["ContactTitle"];
        ViewBag.Message = _localizer["ContactMessage"];
        return View();
    }

    public IActionResult About()
    {
        ViewBag.Title = _localizer["AboutTitle"];
        ViewBag.Message = _localizer["AboutMessage"];
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewBag.Title = _localizer["ErrorTitle"];
        ViewBag.Message = _localizer["ErrorMessage"];
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
