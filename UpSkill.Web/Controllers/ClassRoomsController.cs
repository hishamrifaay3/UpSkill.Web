using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.PostViewModel;
using UpSkill.Web.Services;

namespace UpSkill.Web.Controllers
{
    [Authorize]
    public class ClassRoomsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public ClassRoomsController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            IFileService _fileService = fileService;
        }

        public async Task<IActionResult> Details(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var classRoom = await _context.ClassRooms
                .Include(c => c.Course).ThenInclude(course => course.LiveSessions)
                .Include(c => c.Course.Instructor)
                .Include(c => c.Students).ThenInclude(cs => cs.User)
                .Include(c => c.Posts.OrderByDescending(p => p.IsPinned).ThenByDescending(p => p.CreatedAt)).ThenInclude(p => p.User)
                .Include(c => c.Posts).ThenInclude(p => p.Comments.OrderBy(comm => comm.CreatedAt)).ThenInclude(comm => comm.User)
                .FirstOrDefaultAsync(c => c.CourseId == courseId);

            if (classRoom == null) return NotFound("Classroom not found for this course.");

            bool isAdmin = User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("AdminAssistant");
            bool isInstructor = classRoom.Course.InstructorId == userId;
            bool isAssistant = await _context.InstructorAssistants
                .AnyAsync(ia => ia.InstructorId == classRoom.Course.InstructorId && ia.UserId == userId && !ia.IsDeleted);
            bool isEnrolled = classRoom.Students.Any(s => s.UserId == userId);

            if (!isAdmin && !isInstructor && !isAssistant && !isEnrolled)
            {
                TempData["ErrorMessage"] = "You do not have permission to access this classroom.";
                return Forbid();
            }

            ViewBag.CanManage = isAdmin || isInstructor || isAssistant;
            ViewBag.CurrentUserId = userId;
            ViewBag.IsAdminOrInstructor = isAdmin || isInstructor|| isAssistant;

            return View(classRoom);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(CreatePostViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "بيانات المنشور غير صالحة.";
                return RedirectToAction("Details", new { courseId = model.CourseId });
            }

            var post = new Post
            {
                Content = model.Content,
                ClassRoomId = model.ClassRoomId,
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                CreatedAt = DateTime.Now,
                AttachmentUrl = model.AttachmentUrl,
                AttachmentName = string.IsNullOrWhiteSpace(model.AttachmentName) ? "رابط مرفق" : model.AttachmentName
            };

  
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                post.ImageUrl = await _fileService.SaveFile(model.ImageFile, "AdditionalImages");
            }


            if (model.VideoFile != null && model.VideoFile.Length > 0)
            {

                post.VideoUrl = await _fileService.SaveFile(model.ImageFile, "AdditionalVideos");
            }

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { courseId = model.CourseId });
        }


        [HttpPost]
        public async Task<IActionResult> TogglePinPost(int postId, int courseId)
        {
            var post = await _context.Posts.Include(p => p.ClassRoom).ThenInclude(c => c.Course).FirstOrDefaultAsync(p => p.Id == postId);
            if (post == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("AdminAssistant");
            bool isInstructor = post.ClassRoom.Course.InstructorId == userId;
            bool isAssistant = await _context.InstructorAssistants
                .AnyAsync(ia => ia.InstructorId == post.ClassRoom.Course.InstructorId && ia.UserId == userId && !ia.IsDeleted);

            if (isAdmin || isInstructor || isAssistant)
            {
                post.IsPinned = !post.IsPinned;
                await _context.SaveChangesAsync();
                TempData["Success"] = post.IsPinned ? "تم تثبيت المنشور بنجاح." : "تم إلغاء التثبيت.";
            }

            return RedirectToAction("Details", new { courseId });
        }


        [HttpPost]
        public async Task<IActionResult> CreateComment(int postId, string content, int courseId)
        {
            if (string.IsNullOrWhiteSpace(content)) return RedirectToAction("Details", new { courseId });

            var comment = new Comment
            {
                Text = content,
                PostId = postId,
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                CreatedAt = DateTime.Now
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { courseId });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePost(int postId, int courseId)
        {
            var post = await _context.Posts.Include(p => p.ClassRoom).ThenInclude(c => c.Course).FirstOrDefaultAsync(p => p.Id == postId);
            if (post == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("AdminAssistant");
            bool isInstructor = post.ClassRoom.Course.InstructorId == userId;
            bool isAssistant = await _context.InstructorAssistants
                .AnyAsync(ia => ia.InstructorId == post.ClassRoom.Course.InstructorId && ia.UserId == userId && !ia.IsDeleted);

            if (post.UserId == userId || isAdmin || isInstructor || isAssistant)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف المنشور بنجاح.";
            }

            return RedirectToAction("Details", new { courseId });
        }
    }
}