using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.InstructorViewModel;

namespace UpSkill.Web.Controllers
{
    public class InstructorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InstructorsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var instructorIds = (await _userManager.GetUsersInRoleAsync("Instructor"))
                                .Select(u => u.Id).ToList();

            var instructors = await _context.Users
                .Where(u => instructorIds.Contains(u.Id))
                .Include(u => u.InstructorProfile)
                .Select(user => new InstructorCardViewModel
                {
                    InstructorId = user.Id,
                    FullName = user.FullName,
                    Bio = user.InstructorProfile.Bio,
                    ProfilePictureUrl = user.InstructorProfile.ProfilePictureUrl,
                    AverageRating = _context.Reviews
                        .Where(r => r.InstructorId == user.Id && r.Type == ReviewType.Instructor)
                        .Average(r => (double?)r.Rating) ?? 0,

                    CoursesCount = _context.Courses.Count(c => c.InstructorId == user.Id),
                    TopCourses = _context.Courses
                        .Where(c => c.InstructorId == user.Id)
                        .OrderByDescending(c => c.Id)
                        .Select(c => c.Title)
                        .Take(3)
                        .ToList()
                })
                .ToListAsync();

            return View(instructors);
        }
        [HttpGet]
        public async Task<IActionResult> Profile(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var instructor = await _context.Users
                .Include(u => u.InstructorProfile)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (instructor == null) return NotFound();

            var courses = await _context.Courses
                .Where(c => c.InstructorId == id && !c.IsDeleted)
                .ToListAsync();

            var instructorReviews = await _context.Reviews
                .Where(r => r.InstructorId == id && r.Type == ReviewType.Instructor)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var viewModel = new InstructorDetailsViewModel
            {
                InstructorId = instructor.Id,
                FullName = instructor.FullName,
                Bio = instructor.InstructorProfile?.Bio,
                ProfilePictureUrl = instructor.InstructorProfile?.ProfilePictureUrl,
                AverageRating = instructorReviews.Any() ? instructorReviews.Average(r => r.Rating) : 0,
                Email = instructor.Email!,
                PhoneNumber = instructor.PhoneNumber ?? "Not Provided",
                IntroVideoUrl = instructor.InstructorProfile?.IntroVideoUrl,
                Courses = courses,
                Feedbacks = instructorReviews
            };

            return View(viewModel);
        }
    }
}