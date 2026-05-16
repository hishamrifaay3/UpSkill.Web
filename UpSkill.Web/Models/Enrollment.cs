using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public enum EnrollmentStatus
    {
        Pending,    // قيد الانتظار (لحد ما الأدمن يراجع التحويل)
        Active,     // نشط (الطالب يقدر يشوف الكورس)
        Rejected,   // مرفوض (لو فيه مشكلة في الدفع)
        Expired     // منتهي (لو الكورس له مدة محددة)
    }
    public class Enrollment
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        [Required]
        public int CourseId { get; set; }
        public virtual Course? Course { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;
        public string? PaymentScreenshotUrl { get; set; }
        public string? TransactionNumber { get; set; }
        public string? AdminNotes { get; set; }
    }
}