using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public class Course : ISoftDelete
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "الوصف مطلوب")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }
        public bool IsFree { get; set; } = false;

        [Required]
        public string InstructorId { get; set; } = string.Empty;
        public virtual ApplicationUser Instructor { get; set; } = default!;

        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }
        public DateTime? CreatedAt { get; set; }

        public CourseType Type { get; set; } = CourseType.Recorded;
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public virtual ICollection<LiveSession> LiveSessions { get; set; } = new List<LiveSession>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();

        public enum CourseType { Recorded, LiveSessions }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}