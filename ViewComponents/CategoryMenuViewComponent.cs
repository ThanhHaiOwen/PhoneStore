using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using Microsoft.Extensions.Localization;

namespace PhoneStore.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer<CategoryMenuViewComponent> _localizer;

        public CategoryMenuViewComponent(ApplicationDbContext context, IStringLocalizer<CategoryMenuViewComponent> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.Subcategories.Where(s => s.IsActive))
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Localizer = _localizer;
            return View(categories);
        }
    }
} 