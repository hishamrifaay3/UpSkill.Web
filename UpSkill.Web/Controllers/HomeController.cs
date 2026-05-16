using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.HomeViewModel;

namespace UpSkill.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Where(r => r.Type == ReviewType.Platform)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .ToListAsync();
            var latestCourses = await _context.Courses
                .Where(c => !c.IsDeleted)
                .Include(c => c.Instructor)
                .OrderByDescending(c => c.Id)
                .Take(3)
                .ToListAsync();

            int totalCourses = await _context.Courses.CountAsync(c => !c.IsDeleted);
            int totalStudents = await _context.Users.CountAsync();

            bool hasEnrolledCourses = false;
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                hasEnrolledCourses = await _context.Enrollments
                    .AnyAsync(e => e.UserId == userId && e.Status == EnrollmentStatus.Active);
            }

            var viewModel = new HomeIndexViewModel
            {
                PlatformReviews = reviews,
                LatestCourses = latestCourses,
                TotalCourses = totalCourses,
                TotalStudents = totalStudents,
                HasEnrolledCourses = hasEnrolledCourses
            };

            return View(viewModel);
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}