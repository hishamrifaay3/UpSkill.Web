using Microsoft.EntityFrameworkCore;
using UpSkill.Web.Data;

namespace UpSkill.Web.Services
{
    public class FileCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<FileCleanupService> _logger;

        public FileCleanupService(IServiceProvider serviceProvider, ILogger<FileCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("بدء عملية تنظيف الملفات المهجورة...");

                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var fileService = scope.ServiceProvider.GetRequiredService<IFileService>();

                    // 1. تحديد التاريخ (منذ 30 يوم)
                    var thresholdDate = DateTime.Now.AddDays(-30);

                    // 2. جلب الكورسات الممسوحة التي تجاوزت المدة
                    var deletedCourses = await context.Courses
                        .IgnoreQueryFilters() // عشان يشوف الـ IsDeleted = true
                        .Where(c => c.IsDeleted && c.DeletedAt <= thresholdDate && c.ImageUrl != null)
                        .ToListAsync();

                    foreach (var course in deletedCourses)
                    {
                        // حذف الملف فيزيائياً
                        fileService.DeleteFile(course.ImageUrl!);

                        // مسح المسار من الداتابيز عشان ميتكررش الحذف
                        course.ImageUrl = null;
                    }

                    await context.SaveChangesAsync();

                    // يمكنك تكرار المنطق لباقي الـ Entities (دروس، صور مدرسين...)
                }

                // تنفيذ العملية كل 24 ساعة (أو مرة في الشهر حسب رغبتك)
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }
}
