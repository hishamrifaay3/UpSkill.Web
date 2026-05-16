using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.CourseViewModel;
using UpSkill.Web.Services;

namespace UpSkill.Web.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;

        public CoursesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IFileService fileService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string categoryName = null, bool showArchived = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var query = _context.Courses
                .IgnoreQueryFilters()
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .Where(c => c.IsDeleted == showArchived);


            if (!string.IsNullOrEmpty(categoryName))
            {
                var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == categoryName);
                if (category != null)
                {
                    query = query.Where(c => c.CategoryId == category.Id);
                    ViewData["CategoryName"] = category.Name;
                }
            }
            else
            {
                ViewData["CategoryName"] = "كل الكورسات";
            }

            if (User.IsInRole("Instructor"))
            {
                query = query.Where(c => c.InstructorId == userId);
            }
            else if (User.IsInRole("Assistant"))
            {
                var instructorIds = await _context.InstructorAssistants
                    .Where(ia => ia.UserId == userId && !ia.IsDeleted)
                    .Select(ia => ia.InstructorId)
                    .ToListAsync();
                query = query.Where(c => instructorIds.Contains(c.InstructorId));
            }

            var courses = await query.AsNoTracking().ToListAsync();
            return View(courses);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var course = await _context.Courses
                .AsNoTracking()
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .Include(c => c.Lessons.OrderBy(l => l.Order))
                .Include(c => c.LiveSessions.OrderBy(l => l.Order))
                .Include(c => c.Reviews).ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (course == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var enrollment = await _context.Enrollments
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == id);

            ViewBag.IsEnrolled = (enrollment != null);
            ViewBag.EnrollmentStatus = enrollment?.Status;
            var courseClass = await _context.ClassRooms
                .AsNoTracking()
                .FirstOrDefaultAsync(cc => cc.CourseId == id);
            ViewBag.ClassId = courseClass?.Id;
            bool isAssistant = await _context.InstructorAssistants
                .AnyAsync(ia => ia.InstructorId == course.InstructorId && ia.UserId == userId && !ia.IsDeleted);
            bool canAccess = User.IsInRole("Admin") ||
                             course.InstructorId == userId ||
                             isAssistant ||
                             course.IsFree ||
                             (enrollment != null && enrollment.Status == EnrollmentStatus.Active);

            ViewBag.CanAccessContent = canAccess;
            ViewBag.IsAssistant = isAssistant; 

            return View(course);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Instructor,Manager")]
        public IActionResult Create()
        {
            var viewModel = new CourseCreateViewModel
            {
                Categories = _context.Categories
                    .OrderBy(c => c.Name)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            };
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor,Manager")]
        public async Task<IActionResult> Create(CourseCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var course = new Course
                {
                    Title = model.Title,
                    Description = model.Description,
                    Price = model.IsFree ? 0 : model.Price,
                    CategoryId = model.SelectedCategoryId,
                    InstructorId = userId!,
                    IsFree = model.IsFree,
                    Type = model.Type,
                    CreatedAt = DateTime.Now
                };

                if (model.ImageFile != null)
                {
                    course.ImageUrl = await _fileService.SaveFile(model.ImageFile, "CoursesImages");
                }

                _context.Add(course);
                await _context.SaveChangesAsync();
                if (course.Type == Course.CourseType.LiveSessions)
                {
                    var newClass = new ClassRoom
                    {
                        ClassName = $"Classroom - {course.Title}",
                        CourseId = course.Id,
                        CreatedAt = DateTime.Now
                    };
                    _context.ClassRooms.Add(newClass);
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = "Course Created Successfully!";
                return RedirectToAction(nameof(Index));
            }

            model.Categories = _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Instructor,Assistant,Manager")] 
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAssistant = await _context.InstructorAssistants
                .AnyAsync(ia => ia.InstructorId == course.InstructorId && ia.UserId == userId && !ia.IsDeleted);

            if (!User.IsInRole("Admin") && course.InstructorId != userId && !isAssistant)
                return Forbid();

            var viewModel = new CourseCreateViewModel
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                IsFree = course.IsFree,
                Type = course.Type,
                SelectedCategoryId = course.CategoryId,
                Categories = await _context.Categories.OrderBy(c => c.Name)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToListAsync()
            };

            ViewBag.CurrentImageUrl = course.ImageUrl;
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor,Assistant,Manager")]
        public async Task<IActionResult> Edit(int id, CourseCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var course = await _context.Courses.FindAsync(id);
                if (course == null) return NotFound();

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                bool isAssistant = await _context.InstructorAssistants
                    .AnyAsync(ia => ia.InstructorId == course.InstructorId && ia.UserId == userId && !ia.IsDeleted);

                if (!User.IsInRole("Admin") && course.InstructorId != userId && !isAssistant) return Forbid();

                course.Title = model.Title;
                course.Description = model.Description;
                course.Price = model.IsFree ? 0 : model.Price;
                course.IsFree = model.IsFree;
                course.Type = model.Type;
                course.CategoryId = model.SelectedCategoryId;

                if (model.ImageFile != null)
                {
                    if (!string.IsNullOrEmpty(course.ImageUrl)) _fileService.DeleteFile(course.ImageUrl);
                    course.ImageUrl = await _fileService.SaveFile(model.ImageFile, "CoursesImages");
                }

                _context.Update(course);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Course Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor,Manager")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var course = await _context.Courses.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!User.IsInRole("Admin") && course.InstructorId != userId) return Forbid();

            course.IsDeleted = !course.IsDeleted;
            course.DeletedAt = course.IsDeleted ? DateTime.Now : null;

            _context.Update(course);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = course.IsDeleted ? "Course Archived" : "Course Restored";
            return RedirectToAction(nameof(Index), new { showArchived = course.IsDeleted });
        }

        [Authorize]
        public async Task<IActionResult> Player(int courseId, int? lessonId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var enrollment = await _context.Enrollments
                .AnyAsync(e => e.CourseId == courseId && e.UserId == userId && e.Status == EnrollmentStatus.Active);

            var course = await _context.Courses
                .Include(c => c.Lessons.OrderBy(l => l.Order))
                .Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return NotFound();

            bool isAssistant = await _context.InstructorAssistants
                .AnyAsync(ia => ia.InstructorId == course.InstructorId && ia.UserId == userId && !ia.IsDeleted);

            bool hasAccess = User.IsInRole("Admin") || course.InstructorId == userId || isAssistant || enrollment;

            if (!hasAccess)
            {
                TempData["Error"] = "Access Denied. You must be enrolled.";
                return RedirectToAction("Details", new { id = courseId });
            }

            var lesson = lessonId.HasValue
                ? course.Lessons.FirstOrDefault(l => l.Id == lessonId)
                : course.Lessons.FirstOrDefault();

            ViewBag.CourseType = course.Type;

            var viewModel = new CoursePlayerViewModel
            {
                CourseId = course.Id,
                CourseTitle = course.Title,
                CurrentLesson = lesson,
                Lessons = course.Lessons.ToList()
            };

            return View(viewModel);
        }

        
    }
}