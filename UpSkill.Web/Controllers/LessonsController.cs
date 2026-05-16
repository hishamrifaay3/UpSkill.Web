using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.LessonViewModel;
using UpSkill.Web.Services;

namespace UpSkill.Web.Controllers
{
    [Authorize(Roles = "Admin,Instructor,Manager")] 
    public class LessonsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public LessonsController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int courseId)
        {
            var course = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == courseId);
            if (course == null) return NotFound();
            int nextOrder = 1;
            if (course.Type == Course.CourseType.Recorded)
            {
                var maxOrder = await _context.Lessons
                    .Where(l => l.CourseId == courseId && !l.IsDeleted)
                    .MaxAsync(l => (int?)l.Order) ?? 0;
                nextOrder = maxOrder + 1;
            }

            var model = new LessonCreateViewModel
            {
                CourseId = courseId,
                CourseTitle = course.Title,
                CourseType = course.Type,
                Order = nextOrder,
                ScheduledAt = DateTime.Now.AddDays(1) 
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LessonCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var course = await _context.Courses.FindAsync(model.CourseId);
            if (course == null) return NotFound();

            if (course.Type == Course.CourseType.LiveSessions)
            {
                var liveSession = new LiveSession
                {
                    Title = model.Title,
                    Description = model.Description,
                    ScheduledAt = model.ScheduledAt ?? DateTime.Now,
                    MeetingUrl = model.MeetingUrl,
                    CourseId = model.CourseId
                };
                _context.LiveSessions.Add(liveSession);
            }
            else
            {
                string? videoName = model.VideoFile != null ? await _fileService.SaveFile(model.VideoFile, "Videos") : null;
                string? pdfName = model.PdfFile != null ? await _fileService.SaveFile(model.PdfFile, "Resources") : null;

                var lesson = new Lesson
                {
                    Title = model.Title,
                    Description = model.Description,
                    VideoUrl = videoName,
                    PdfUrl = pdfName,
                    Order = model.Order,
                    CourseId = model.CourseId
                };
                _context.Lessons.Add(lesson);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Courses", new { id = model.CourseId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, int courseId)
        {
            var course = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == courseId);
            if (course == null) return NotFound();

            var viewModel = new LessonEditViewModel { CourseId = courseId, CourseType = course.Type };

            if (course.Type == Course.CourseType.LiveSessions)
            {
                var session = await _context.LiveSessions.FindAsync(id);
                if (session == null) return NotFound();

                viewModel.Id = session.Id;
                viewModel.Title = session.Title;
                viewModel.Description = session.Description;
                viewModel.ScheduledAt = session.ScheduledAt;
                viewModel.MeetingUrl = session.MeetingUrl;
            }
            else
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if (lesson == null) return NotFound();

                viewModel.Id = lesson.Id;
                viewModel.Title = lesson.Title;
                viewModel.Description = lesson.Description;
                viewModel.Order = lesson.Order;
                viewModel.ExistingVideoUrl = lesson.VideoUrl;
                viewModel.ExistingPdfUrl = lesson.PdfUrl;
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, LessonEditViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid) return View(model);

            if (model.CourseType == Course.CourseType.LiveSessions)
            {
                var session = await _context.LiveSessions.FindAsync(id);
                if (session == null) return NotFound();

                session.Title = model.Title;
                session.Description = model.Description;
                session.ScheduledAt = model.ScheduledAt ?? DateTime.Now;
                session.MeetingUrl = model.MeetingUrl;

                _context.Update(session);
            }
            else
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if (lesson == null) return NotFound();

                lesson.Title = model.Title;
                lesson.Description = model.Description;
                lesson.Order = model.Order;


                if (model.NewVideoFile != null)
                {
                    if (!string.IsNullOrEmpty(lesson.VideoUrl)) _fileService.DeleteFile(lesson.VideoUrl);

                    lesson.VideoUrl = await _fileService.SaveFile(model.NewVideoFile, "Videos");
                }

                if (model.NewPdfFile != null)
                {
                    if (!string.IsNullOrEmpty(lesson.PdfUrl)) _fileService.DeleteFile(lesson.PdfUrl);

                    lesson.PdfUrl = await _fileService.SaveFile(model.NewPdfFile, "Resources");
                }

                _context.Update(lesson);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Courses", new { id = model.CourseId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int courseId)
        {
            var course = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == courseId);
            if (course == null)
            {
                TempData["Error"] = "الكورس غير موجود.";
                return RedirectToAction("Index", "Courses"); 
            }

            if (course.Type == Course.CourseType.LiveSessions)
            {
                var session = await _context.LiveSessions.FindAsync(id);
                if (session == null)
                {
                    TempData["Error"] = "المحاضرة المباشرة غير موجودة.";
                    return RedirectToAction("Details", "Courses", new { id = courseId });
                }

                _context.LiveSessions.Remove(session);
            }
            else
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if (lesson == null)
                {
                    TempData["Error"] = "الدرس غير موجود.";
                    return RedirectToAction("Details", "Courses", new { id = courseId });
                }

                lesson.IsDeleted = true;
                lesson.DeletedAt = DateTime.Now;
                _context.Lessons.Update(lesson);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم الحذف بنجاح.";
            return RedirectToAction("Details", "Courses", new { id = courseId });
        }
    }
}