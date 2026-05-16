using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public class Post
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "محتوى المنشور مطلوب")]
        [StringLength(5000, MinimumLength = 1)]
        public string Content { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? AttachmentName { get; set; }
        public string? VideoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public int ClassRoomId { get; set; }
        public virtual ClassRoom ClassRoom { get; set; } = default!;

        [Required]
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser User { get; set; } = default!;

        public bool IsHidden { get; set; } = false;
        public bool IsPinned { get; set; } = false;

        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}