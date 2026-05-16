using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models.ViewModel.ReviewViewModel
{
    public class SubmitReviewViewModel
    {
        [Required]
        public int Rating { get; set; } // من 1 لـ 5

        [Required(ErrorMessage = "Please write a comment")]
        [StringLength(500, MinimumLength = 5)]
        public string? Comment { get; set; }

        [Required]
        public ReviewType Type { get; set; } // Course, Instructor, or Platform

        // الحقول دي اختياري حسب نوع التقييم
        public int? CourseId { get; set; }
        public string? InstructorId { get; set; }
    }
}
