using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Data;
using UpSkill.Web.Models;

namespace UpSkill.Web.Controllers
{
    [Authorize(Roles = "Admin,Manager")] 
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

  
        [HttpGet]
        public async Task<IActionResult> Index(bool showArchived = false)
        {
            var categories = await _context.Categories
                .IgnoreQueryFilters()
                .Where(c => c.IsDeleted == showArchived)
                .OrderBy(c => c.Name) 
                .AsNoTracking()
                .ToListAsync();

            ViewBag.ShowArchived = showArchived;
            return View(categories);
        }



        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create([Bind("Id,Name")] Category category)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Categories.AnyAsync(c => c.Name == category.Name))
                {
                    ModelState.AddModelError("Name", "This category name already exists.");
                    return View(category);
                }

                _context.Add(category);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Category '{category.Name}' created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Category category)
        {
            if (id != category.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Category updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

 
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var category = await _context.Categories
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return NotFound();

            category.IsDeleted = !category.IsDeleted;
            category.DeletedAt = category.IsDeleted ? DateTime.Now : null; // تسجيل وقت الحذف أو تصفيره عند الاسترجاع

            _context.Update(category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = category.IsDeleted
                ? $"Category '{category.Name}' has been moved to archive."
                : $"Category '{category.Name}' has been restored successfully.";

            // التوجيه بناءً على الحالة الحالية
            return RedirectToAction(nameof(Index), new { showArchived = category.IsDeleted });
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}