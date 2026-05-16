using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models.ViewModel.EnrollmentViewModel
{
    public class PaymentUploadViewModel
    {
        [Required]
        public int EnrollmentId { get; set; }

        // تم جعلها nullable لضمان عدم اعتراض الـ ModelState أثناء الـ Post
        public string? CourseTitle { get; set; }
        public decimal Price { get; set; }

        [Required(ErrorMessage = "يرجى إدخال رقم الموبايل الذي قمت بالتحويل منه.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "يرجى إدخال رقم موبايل مصري صحيح مكون من 11 رقم.")]
        public string TransactionNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "يرجى رفع صورة إيصال التحويل الواضحة.")]
        public IFormFile Screenshot { get; set; } = null!;
    }
}