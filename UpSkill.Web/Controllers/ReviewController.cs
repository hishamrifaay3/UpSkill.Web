using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.ReviewViewModel;

namespace UpSkill.Web.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> SubmitReview(SubmitReviewViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            bool alreadyReviewed = model.Type switch
            {
                ReviewType.Course => await _context.Reviews
                    .AnyAsync(r => r.Type == ReviewType.Course && r.CourseId == model.CourseId && r.UserId == userId),

                ReviewType.Platform => await _context.Reviews
                    .AnyAsync(r => r.Type == ReviewType.Platform && r.UserId == userId && r.CreatedAt > DateTime.Now.AddMonths(-6)),

                ReviewType.Instructor => await _context.Reviews
                    .AnyAsync(r => r.Type == ReviewType.Instructor && r.InstructorId == model.InstructorId && r.UserId == userId),

                _ => false
            };

            if (alreadyReviewed)
            {
                TempData["Error"] = "You have already submitted a review.";
            }
            else
            {
                var review = new Review
                {
                    UserId = userId,
                    Rating = model.Rating,
                    Comment = model.Comment,
                    Type = model.Type,
                    CourseId = model.CourseId,
                    InstructorId = model.InstructorId,
                    CreatedAt = DateTime.Now,
                    IsVisible = true
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Review submitted successfully!";
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ModerateReview(int reviewId, string action)
        {
            var review = await _context.Reviews.FindAsync(reviewId);
            if (review == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            bool isAuthorized = await CanUserModerate(user, review);

            if (!isAuthorized)
            {
                TempData["Error"] = "Access Denied: You don't have permission.";
                return Forbid();
            }

            if (action == "Delete")
            {
                _context.Reviews.Remove(review);
                TempData["Success"] = "Review deleted permanently.";
            }
            else if (action == "ToggleHidden")
            {
                review.IsVisible = !review.IsVisible;
                _context.Update(review);
                TempData["Success"] = review.IsVisible ? "Review is now visible." : "Review is now hidden.";
            }

            await _context.SaveChangesAsync();
            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }
        private async Task<bool> CanUserModerate(ApplicationUser user, Review review)
        {
            if (await _userManager.IsInRoleAsync(user, "Admin") ||
                await _userManager.IsInRoleAsync(user, "Manager") ||
                await _userManager.IsInRoleAsync(user, "AdminAssistant"))
            {
                return true;
            }

            if (review.Type == ReviewType.Platform) return false;

            if (review.Type == ReviewType.Instructor || review.Type == ReviewType.Course)
            {
                string? targetInstructorId = null;

                if (review.Type == ReviewType.Instructor)
                {
                    targetInstructorId = review.InstructorId;
                }
                else
                {
                    var course = await _context.Courses.AsNoTracking()
                        .FirstOrDefaultAsync(c => c.Id == review.CourseId);

                    targetInstructorId = course?.InstructorId;
                }


                if (string.IsNullOrEmpty(targetInstructorId)) return false;


                if (user.Id == targetInstructorId) return true;


                bool isAssistant = await _context.InstructorAssistants
                    .AnyAsync(ia => ia.InstructorId == targetInstructorId
                                 && ia.UserId == user.Id
                                 && !ia.IsDeleted);

                if (isAssistant) return true;
            }

            return false;
        }
    }
}