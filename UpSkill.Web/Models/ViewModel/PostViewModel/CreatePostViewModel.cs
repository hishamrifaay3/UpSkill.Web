using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models.ViewModel.PostViewModel
{
    public class CreatePostViewModel
    {
        [Required]
        public int ClassRoomId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "محتوى المنشور مطلوب")]
        public string Content { get; set; } = string.Empty;

        // رفع من الجهاز (الملفات الحقيقية)
        public IFormFile? ImageFile { get; set; }
        public IFormFile? VideoFile { get; set; }

        // رابط عادي (نص)
        public string? AttachmentUrl { get; set; }
        public string? AttachmentName { get; set; }
    }
}
