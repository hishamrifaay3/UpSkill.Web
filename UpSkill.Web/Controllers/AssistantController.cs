using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.AssistantViewModel;

[Authorize(Roles = "Admin,Manager")]
public class AssistantController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private const string AssistantRole = "InstructorAssistant";

    public AssistantController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string instructorId)
    {
        var query = _context.InstructorAssistants
            .Include(a => a.User)
            .Include(a => a.Instructor)
            .Where(a => !a.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrEmpty(instructorId))
        {
            query = query.Where(a => a.Instructor.Id == instructorId);

            var instructor = await _userManager.FindByIdAsync(instructorId);
            ViewBag.SelectedInstructor = instructor?.FullName;
            ViewBag.InstructorId = instructorId;
        }

        return View(await query.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create(string instructorId)
    {
        if (string.IsNullOrEmpty(instructorId)) return BadRequest("Instructor ID is required.");

        var instructor = await _userManager.FindByIdAsync(instructorId);
        if (instructor == null) return NotFound("Instructor not found.");

        ViewBag.InstructorName = instructor.FullName;

        return View(new CreateAssistantViewModel { InstructorId = instructorId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAssistantViewModel model)
    {
        var instructorUser = await _userManager.FindByIdAsync(model.InstructorId);
        if (instructorUser == null) return NotFound("Instructor not found.");

        if (!ModelState.IsValid)
        {
            ViewBag.InstructorName = instructorUser.FullName;
            return View(model);
        }

        // 1. توليد كود فريد للمساعد (Assistant ID)
        string newAssistantId = await GenerateAssistantId();

        var user = new ApplicationUser
        {
            UserName = newAssistantId, // الكود الرقمي الفريد للمساعد سيكون هو الـ UserName لتسجيل الدخول
            Email = model.Email,
            FullName = model.FullName,
            PhoneNumber = model.PhoneNumber,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            // إضافة المساعد إلى الـ Role المخصصة له
            await _userManager.AddToRoleAsync(user, AssistantRole);

            // إنشاء رابط العلاقة بين المدرس والمساعد الجديد
            var assistantLink = new InstructorAssistant
            {
                UserId = user.Id,                 // الـ ID الخاص بالمساعد الجديد (GUID)
                InstructorId = instructorUser.Id, // الـ ID الخاص بالمدرس (GUID) الحقيقي
                AssignedAt = DateTime.Now,
                IsDeleted = false
            };

            _context.InstructorAssistants.Add(assistantLink);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Assistant '{model.FullName}' created successfully with ID: {newAssistantId}";
            return RedirectToAction(nameof(Index), new { instructorId = model.InstructorId });
        }

        // إضافة الأخطاء الناتجة من نظام الـ Identity (مثل كلمة المرور ضعيفة أو الإيميل مكرر)
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }

        ViewBag.InstructorName = instructorUser.FullName;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var assistantLink = await _context.InstructorAssistants
            .Include(ia => ia.User)
            .Include(ia => ia.Instructor)
            .FirstOrDefaultAsync(ia => ia.Id == id);

        if (assistantLink == null) return NotFound();

        assistantLink.IsDeleted = true;
        _context.InstructorAssistants.Update(assistantLink);

        if (assistantLink.User != null)
        {
            await _userManager.RemoveFromRoleAsync(assistantLink.User, AssistantRole);
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Assistant moved to archive.";

        return RedirectToAction(nameof(Index), new { instructorId = assistantLink.Instructor.UserName });
    }

    public async Task<IActionResult> ArchivedAssistant()
    {
        var archived = await _context.InstructorAssistants
            .IgnoreQueryFilters()
            .Where(a => a.IsDeleted)
            .Include(a => a.User)
            .Include(a => a.Instructor)
            .AsNoTracking()
            .ToListAsync();

        return View(archived);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestoreAssistant(int id)
    {
        var assistant = await _context.InstructorAssistants
            .IgnoreQueryFilters()
            .Include(a => a.User)
            .Include(a => a.Instructor)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (assistant == null) return NotFound();

        assistant.IsDeleted = false;
        _context.Update(assistant);
        await _context.SaveChangesAsync();

        if (assistant.User != null)
        {
            await _userManager.AddToRoleAsync(assistant.User, AssistantRole);
        }

        TempData["SuccessMessage"] = "Assistant restored successfully!";
        return RedirectToAction(nameof(Index), new { instructorId = assistant.Instructor.UserName });
    }

    private async Task<string> GenerateAssistantId()
    {
        var lastAssistant = await _userManager.Users
            .Where(u => u.UserName.StartsWith("AST-"))
            .OrderByDescending(u => u.UserName)
            .FirstOrDefaultAsync();

        if (lastAssistant == null) return "AST-101";

        string lastIdStr = lastAssistant.UserName.Replace("AST-", "");
        if (int.TryParse(lastIdStr, out int lastIdInt))
        {
            return $"AST-{lastIdInt + 1}";
        }

        return "AST-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
    }
}