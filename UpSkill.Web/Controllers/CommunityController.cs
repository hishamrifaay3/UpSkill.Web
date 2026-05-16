using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.CommunityViewModel;

namespace UpSkill.Web.Controllers
{
    [Authorize]
    public class CommunityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommunityController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int classRoomId)
        {
            var userId = _userManager.GetUserId(User);

            var isMember = await _context.ClassStudents.AnyAsync(cs => cs.ClassRoomId == classRoomId && cs.UserId == userId) ||
                           await _context.ClassRooms.AnyAsync(cr => cr.Id == classRoomId && cr.Course.InstructorId == userId) ||
                           User.IsInRole("Admin");

            if (!isMember) return Forbid();

            var classRoom = await _context.ClassRooms
                .Include(cr => cr.Course)
                .Include(cr => cr.Posts).ThenInclude(p => p.User)
                .Include(cr => cr.Posts).ThenInclude(p => p.Comments).ThenInclude(c => c.User)
                .FirstOrDefaultAsync(cr => cr.Id == classRoomId);

            if (classRoom == null) return NotFound();

            var viewModel = new CommunityIndexViewModel
            {
                ClassRoomId = classRoom.Id,
                CourseTitle = classRoom.Course.Title,
                Posts = classRoom.Posts.OrderByDescending(p => p.CreatedAt).Select(p => new PostViewModel
                {
                    Id = p.Id,
                    Content = p.Content,
                    CreatedAt = p.CreatedAt,
                    AuthorName = p.User?.FullName ?? "Unknown",
                    AuthorImage = p.User?.ProfilePicture ?? "/images/default-avatar.png",
                    CanDelete = p.UserId == userId || User.IsInRole("Admin") || classRoom.Course.InstructorId == userId,
                    Comments = p.Comments.OrderBy(c => c.CreatedAt).Select(c => new CommentViewModel
                    {
                        Id = c.Id,
                        Content = c.Text,
                        CreatedAt = c.CreatedAt,
                        AuthorName = c.User?.FullName ?? "Unknown",
                        CanDelete = c.UserId == userId || User.IsInRole("Admin") || classRoom.Course.InstructorId == userId
                    }).ToList()
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(int classRoomId, string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return RedirectToAction("Index", new { classRoomId });

            var post = new Post
            {
                Content = content,
                ClassRoomId = classRoomId,
                UserId = _userManager.GetUserId(User),
                CreatedAt = DateTime.Now
            };

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { classRoomId });
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment(int postId, int classRoomId, string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return RedirectToAction("Index", new { classRoomId });

            var comment = new Comment
            {
                Text = content,
                PostId = postId,
                UserId = _userManager.GetUserId(User),
                CreatedAt = DateTime.Now
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { classRoomId });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePost(int postId, int classRoomId)
        {
            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (post.UserId == userId || User.IsInRole("Admin"))
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", new { classRoomId });
        }
    }
}