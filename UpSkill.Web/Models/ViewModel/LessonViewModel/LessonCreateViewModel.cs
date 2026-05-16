using System.ComponentModel.DataAnnotations;
using UpSkill.Web.Models;

namespace UpSkill.Web.Models.ViewModel.LessonViewModel
{
    public class LessonCreateViewModel
    {
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public Course.CourseType CourseType { get; set; } // حقل جديد لتحديد النوع في الفيو

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Order { get; set; }

        // حقول الـ Recorded
        public IFormFile? VideoFile { get; set; }
        public IFormFile? PdfFile { get; set; }

        // حقول الـ Live
        [Display(Name = "Session Date & Time")]
        public DateTime? ScheduledAt { get; set; }

        [Display(Name = "Meeting Link (Zoom/Google Meet)")]
        public string? MeetingUrl { get; set; }
    }

}
