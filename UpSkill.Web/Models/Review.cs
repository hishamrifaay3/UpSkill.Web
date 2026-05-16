using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public enum ReviewType { Course, Instructor, Platform }

    public class Review
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ReviewType Type { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser User { get; set; } = default!;

        public string? InstructorId { get; set; }
        public virtual ApplicationUser? Instructor { get; set; }

        public int? CourseId { get; set; }
        public virtual Course? Course { get; set; }
        public bool IsVisible { get; set; } = true;
    }
}