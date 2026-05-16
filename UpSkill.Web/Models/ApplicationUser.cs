using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UpSkill.Web.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Full Name is Required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public string? ProfilePicture { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone]
        public override string? PhoneNumber { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // --- الربط الجديد لدعم نظام المساعدين (Instructor Assistants) ---

        /// <summary>
        /// إذا كان هذا المستخدم مساعداً، فهذا الحقل يخزن معرف المدرس الذي يتبعه
        /// </summary>
        public string? InstructorId { get; set; }

        [ForeignKey("InstructorId")]
        public virtual ApplicationUser? Mentor { get; set; }

        /// <summary>
        /// قائمة المساعدين التابعين لهذا المستخدم (في حال كان هو المدرس)
        /// </summary>
        public virtual ICollection<ApplicationUser> Assistants { get; set; } = new List<ApplicationUser>();


        // --- Relationships (العلاقات السابقة) ---

        public virtual InstructorProfile? InstructorProfile { get; set; }

        public virtual Student? StudentProfile { get; set; }

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public virtual ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();

        public virtual ICollection<Review> ReviewsWritten { get; set; } = new List<Review>();

        public virtual ICollection<ClassStudent> ClassEnrollments { get; set; } = new List<ClassStudent>();
    }
}