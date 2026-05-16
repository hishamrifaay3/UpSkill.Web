using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models.ViewModel.LessonViewModel
{
    public class LessonEditViewModel
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course.CourseType CourseType { get; set; } // ضروري لتحديد المسار في الـ POST

        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Order { get; set; }

        // حقول المسجل (Recorded)
        public string? ExistingVideoUrl { get; set; }
        public string? ExistingPdfUrl { get; set; }
        public IFormFile? NewVideoFile { get; set; }
        public IFormFile? NewPdfFile { get; set; }

        // حقول المباشر (Live)
        [Display(Name = "Session Date & Time")]
        public DateTime? ScheduledAt { get; set; }

        [Display(Name = "Meeting Link")]
        public string? MeetingUrl { get; set; }
    }
}
