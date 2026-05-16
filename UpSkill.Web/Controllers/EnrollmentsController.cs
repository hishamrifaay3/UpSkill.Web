using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UpSkill.Web.Data;
using UpSkill.Web.Models;
using UpSkill.Web.Models.ViewModel.EnrollmentViewModel;
using UpSkill.Web.Services;

namespace UpSkill.Web.Controllers
{
    [Authorize]
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public EnrollmentsController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<IActionResult> MyCourses()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var enrolledCourses = await _context.Enrollments
                .Where(e => e.UserId == userId && e.Status == EnrollmentStatus.Active)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Instructor)
                .OrderByDescending(e => e.EnrollmentDate)
                .Select(e => e.Course)
                .ToListAsync();

            return View(enrolledCourses);
        }

        [HttpPost]

        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var course = await _context.Courses
                .Include(c => c.ClassRooms)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return NotFound();

            var existing = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (existing != null)
            {
                if (existing.Status == EnrollmentStatus.Active)
                    return RedirectToAction("Player", "Courses", new { courseId = courseId });

                if (existing.Status == EnrollmentStatus.Pending && !string.IsNullOrEmpty(existing.PaymentScreenshotUrl))
                {
                    TempData["Info"] = "طلبك قيد المراجعة حالياً، سيتم التفعيل فور التأكد من الدفع.";
                    return RedirectToAction("Details", "Courses", new { id = courseId });
                }

                // لو كان Pending ولم يرفع الصورة بعد يروح يكمل دفع
                return RedirectToAction(nameof(PaymentCheckout), new { enrollmentId = existing.Id });
            }

            // إنشاء اشتراك جديد بحالة معلقة مبدئياً للكورسات المدفوعة
            var enrollment = new Enrollment
            {
                UserId = userId!,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                Status = course.IsFree ? EnrollmentStatus.Active : EnrollmentStatus.Pending
            };

            _context.Enrollments.Add(enrollment);

            if (enrollment.Status == EnrollmentStatus.Active)
            {
                await AddStudentToClassRoom(courseId, userId!);
                TempData["Success"] = "تم الاشتراك في الكورس بنجاح!";
            }

            await _context.SaveChangesAsync();

            if (course.IsFree) return RedirectToAction(nameof(MyCourses));

            return RedirectToAction(nameof(PaymentCheckout), new { enrollmentId = enrollment.Id });
        }

        [HttpGet]
        public async Task<IActionResult> PaymentCheckout(int enrollmentId)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == enrollmentId);

            if (enrollment == null) return NotFound();

            if (enrollment.Status == EnrollmentStatus.Active)
                return RedirectToAction(nameof(MyCourses));

            var viewModel = new PaymentUploadViewModel
            {
                EnrollmentId = enrollment.Id,
                CourseTitle = enrollment.Course?.Title ?? "الكورس المختار",
                Price = enrollment.Course?.Price ?? 0
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UploadPayment(PaymentUploadViewModel model)
        {
            ModelState.Remove(nameof(model.CourseTitle));
            ModelState.Remove(nameof(model.Price));

            if (!ModelState.IsValid)
            {
                return View("PaymentCheckout", model);
            }
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == model.EnrollmentId);

            if (enrollment == null)
            {
                return NotFound();
            }

            if (model.Screenshot == null || model.Screenshot.Length == 0)
            {
                ModelState.AddModelError("Screenshot", "عذراً، لم يتم استقبال ملف الصورة بشكل صحيح. يرجى المحاولة مجدداً.");
                model.CourseTitle = enrollment.Course?.Title ?? "";
                model.Price = enrollment.Course?.Price ?? 0;
                return View("PaymentCheckout", model);
            }

            try
            {
                string folderName = "Payments";
                string savedFileName = await _fileService.SaveFile(model.Screenshot, folderName);

                enrollment.PaymentScreenshotUrl = savedFileName;
                enrollment.TransactionNumber = model.TransactionNumber;
                enrollment.Status = EnrollmentStatus.Pending; 

                _context.Enrollments.Update(enrollment);
                await _context.SaveChangesAsync();

                TempData["Success"] = "تم إرسال إيصال الدفع بنجاح! سيتم مراجعته وتفعيل الكورس لك خلال ساعات.";
                return RedirectToAction("Details", "Courses", new { id = enrollment.CourseId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "حدث خطأ غير متوقع أثناء حفظ البيانات: " + ex.Message);
                model.CourseTitle = enrollment.Course?.Title ?? "";
                model.Price = enrollment.Course?.Price ?? 0;
                return View("PaymentCheckout", model);
            }
        }


        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> PendingRequests()
        {
            var requests = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Where(e => e.Status == EnrollmentStatus.Pending && e.PaymentScreenshotUrl != null)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();

            return View(requests);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> ProcessRequest(int enrollmentId, string actionType)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == enrollmentId);

            if (enrollment == null) return NotFound();

            if (actionType == "approve")
            {
                enrollment.Status = EnrollmentStatus.Active;
                await AddStudentToClassRoom(enrollment.CourseId, enrollment.UserId);
                TempData["Success"] = "تم تفعيل الاشتراك بنجاح.";
            }
            else if (actionType == "reject")
            {
                enrollment.Status = EnrollmentStatus.Rejected;
                TempData["Warning"] = "تم رفض الطلب.";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(PendingRequests));
        }


        [Authorize(Roles = "Admin,Instructor,Manager")]
        public async Task<IActionResult> CourseStudents(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) return NotFound();

            var students = await _context.Enrollments
                .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active)
                .Include(e => e.User)
                .Select(e => e.User)
                .ToListAsync();

            ViewBag.CourseTitle = course.Title;
            return View(students);
        }

        private async Task AddStudentToClassRoom(int courseId, string userId)
        {
            var classRoom = await _context.ClassRooms.FirstOrDefaultAsync(c => c.CourseId == courseId);
            if (classRoom != null)
            {
                var alreadyInClass = await _context.ClassStudents
                    .AnyAsync(cs => cs.ClassRoomId == classRoom.Id && cs.UserId == userId);

                if (!alreadyInClass)
                {
                    _context.ClassStudents.Add(new ClassStudent
                    {
                        ClassRoomId = classRoom.Id,
                        UserId = userId,
                        JoinedAt = DateTime.Now
                    });
                }
            }
        }
    }
}