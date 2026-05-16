using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.AdminViewModel;
using UpSkill.Web.Services;

namespace UpSkill.Web.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;

        public AdminController(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IFileService fileService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
        }

        #region Dashboard & User Management
        public async Task<IActionResult> UserDashboard(AdminUserFilterViewModel filter)
        {
            var studentsQuery = _context.Students
                .Include(s => s.User)
                .ThenInclude(u => u.Enrollments)
                .ThenInclude(e => e.Course)
                .AsQueryable();

            if (filter.UserStatus == "Enrolled")
                studentsQuery = studentsQuery.Where(s => s.User.Enrollments.Any());
            else if (filter.UserStatus == "NotEnrolled")
                studentsQuery = studentsQuery.Where(s => !s.User.Enrollments.Any());

            if (!string.IsNullOrEmpty(filter.SelectedCountry))
                studentsQuery = studentsQuery.Where(s => s.Country == filter.SelectedCountry);

            if (!string.IsNullOrEmpty(filter.SelectedInstructorId))
                studentsQuery = studentsQuery.Where(s => s.User.Enrollments.Any(e => e.Course!.InstructorId == filter.SelectedInstructorId));

            filter.Users = await studentsQuery.Select(s => new UserViewModel
            {
                UserId = s.UserId,
                FullName = s.User.FullName,
                Email = s.User.Email ?? "",
                PhoneNumber = s.User.PhoneNumber ?? "N/A",
                Country = s.Country ?? "N/A",
                EnrolledCoursesCount = s.User.Enrollments.Count,
                TotalSpent = s.User.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Sum(e => e.Course != null ? e.Course.Price : 0)
            }).ToListAsync();

            filter.Instructors = await _context.Users
                .Where(u => _context.Courses.Any(c => c.InstructorId == u.Id))
                .Select(i => new SelectListItem { Value = i.Id, Text = i.FullName }).ToListAsync();

            filter.Categories = await _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToListAsync();
            filter.Courses = await _context.Courses.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Title }).ToListAsync();
            filter.Countries = GetArabCountries().Select(c => new SelectListItem { Value = c, Text = c }).ToList();

            ViewBag.ActualStudentsCount = await studentsQuery.CountAsync();

            return View(filter);
        }
        #endregion

        #region Instructor Management
        public async Task<IActionResult> ManageInstructors()
        {
            var instructors = await _context.InstructorProfiles
                .Include(p => p.User)
                .Select(p => new InstructorListItemViewModel
                {
                    InstructorId = p.UserId,
                    FullName = p.User.FullName,
                    Email = p.User.Email ?? "N/A",
                    PhoneNumber = p.User.PhoneNumber ?? "N/A",
                    Country = p.Country ?? "N/A",
                    ProfilePicture = p.ProfilePictureUrl,
                    CoursesCount = _context.Courses.Count(c => c.InstructorId == p.UserId)
                }).ToListAsync();

            return View(instructors);
        }

        [HttpGet]
        public IActionResult CreateInstructor()
        {
            ViewBag.Countries = GetArabCountries();
            return View(new CreateInstructorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateInstructor(CreateInstructorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Countries = GetArabCountries();
                return View(model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                string uniqueUserName = "INST-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

                var user = new ApplicationUser
                {
                    UserName = uniqueUserName, 
                    Email = model.Email,
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    CreatedAt = DateTime.Now,
                    EmailConfirmed = true 
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Instructor");

                    string? imageUrl = model.ImageFile != null ? await _fileService.SaveFile(model.ImageFile, "InstructorImages") : null;
                    string? videoUrl = model.VideoFile != null ? await _fileService.SaveFile(model.VideoFile, "InstructorVideos") : null;

                    var instructorProfile = new InstructorProfile
                    {
                        UserId = user.Id,
                        Bio = model.Bio,
                        ProfilePictureUrl = imageUrl,
                        IntroVideoUrl = videoUrl,
                        Country = model.Country
                    };

                    _context.InstructorProfiles.Add(instructorProfile);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["SuccessMessage"] = $"Instructor created successfully! ID: {uniqueUserName}";
                    return RedirectToAction(nameof(ManageInstructors));
                }

                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "An error occurred during creation.");
            }

            ViewBag.Countries = GetArabCountries();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditInstructor(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var profile = await _context.InstructorProfiles.FirstOrDefaultAsync(p => p.UserId == id);

            if (user == null || profile == null) return NotFound();

            var model = new EditInstructorViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                Country = profile.Country ?? "",
                Bio = profile.Bio,
                ExistingImageUrl = profile.ProfilePictureUrl,
                ExistingVideoUrl = profile.IntroVideoUrl
            };

            ViewBag.Countries = GetArabCountries();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInstructor(EditInstructorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Countries = GetArabCountries();
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            var profile = await _context.InstructorProfiles.FirstOrDefaultAsync(p => p.UserId == model.Id);

            if (user == null || profile == null) return NotFound();

 
            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Email = model.Email;
          

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                await _userManager.RemovePasswordAsync(user);
                await _userManager.AddPasswordAsync(user, model.NewPassword);
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                if (model.ImageFile != null)
                {
                    if (!string.IsNullOrEmpty(profile.ProfilePictureUrl))
                        _fileService.DeleteFile(profile.ProfilePictureUrl);

                    profile.ProfilePictureUrl = await _fileService.SaveFile(model.ImageFile, "InstructorImages");
                }

                if (model.VideoFile != null)
                {
                    if (!string.IsNullOrEmpty(profile.IntroVideoUrl))
                        _fileService.DeleteFile(profile.IntroVideoUrl);

                    profile.IntroVideoUrl = await _fileService.SaveFile(model.VideoFile, "InstructorVideos");
                }

                profile.Bio = model.Bio;
                profile.Country = model.Country;

                _context.InstructorProfiles.Update(profile);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Instructor updated successfully!";
                return RedirectToAction(nameof(ManageInstructors));
            }

            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            ViewBag.Countries = GetArabCountries();
            return View(model);
        }
        #endregion

        #region Student Management
        [HttpGet]
        public async Task<IActionResult> ManageStudents(bool showArchived = false)
        {
            var studentsQuery = await _context.Students
                .IgnoreQueryFilters()
                .Include(s => s.User)
                .Where(s => s.IsDeleted == showArchived)
                .Select(s => new ManageStudentViewModel
                {
                    Id = s.UserId,
                    FullName = s.User.FullName,
                    Email = s.User.Email!,
                    PhoneNumber = s.User.PhoneNumber ?? "N/A",
                    IsDeleted = s.IsDeleted
                }).ToListAsync();

            ViewBag.ShowArchived = showArchived;
            return View(studentsQuery);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStudentStatus(string id)
        {
            var student = await _context.Students.IgnoreQueryFilters().FirstOrDefaultAsync(s => s.UserId == id);
            if (student == null) return NotFound();

            student.IsDeleted = !student.IsDeleted;
            student.DeletedAt = student.IsDeleted ? DateTime.Now : null;

            _context.Students.Update(student);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = student.IsDeleted ? "Student Archived" : "Student Restored";
            return RedirectToAction(nameof(ManageStudents), new { showArchived = !student.IsDeleted });
        }
        #endregion

        #region Helpers
        private List<string> GetArabCountries() => new List<string> {
            "Egypt", "Saudi Arabia", "UAE", "Kuwait", "Qatar", "Bahrain", "Oman",
            "Jordan", "Lebanon", "Palestine", "Syria", "Iraq", "Morocco", "Algeria",
            "Tunisia", "Libya", "Sudan", "Yemen", "Mauritania", "Somalia", "Djibouti"
        };
        #endregion
    }
}