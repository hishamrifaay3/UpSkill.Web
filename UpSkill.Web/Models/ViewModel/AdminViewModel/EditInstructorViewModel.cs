using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models.ViewModel.AdminViewModel
{
    public class EditInstructorViewModel
    {
        public string Id { get; set; } = string.Empty;
        [Required] public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string PhoneNumber { get; set; } = string.Empty;
        [Required] public string Country { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public IFormFile? ImageFile { get; set; }
        public IFormFile? VideoFile { get; set; }
        public string? ExistingImageUrl { get; set; }
        public string? ExistingVideoUrl { get; set; }

        // --- الحقول الجديدة لتغيير الباسورد (اختيارية) ---
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        public string? ConfirmPassword { get; set; }
    }
}
