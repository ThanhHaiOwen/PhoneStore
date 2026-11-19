using Microsoft.AspNetCore.Mvc;

namespace PhoneStore.Controllers
{
    public class AccessoriesController : Controller
    {
        public IActionResult Index(string? searchString, string? sortOrder, string? priceRange)
        {
            return RedirectToAction("Index", "Products", new { categoryId = 6, searchString, sortOrder, priceRange });
        }

        public IActionResult Details(int? id)
        {
            return RedirectToAction("Details", "Products", new { id });
        }
    }
}
