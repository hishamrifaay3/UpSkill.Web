using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models.ViewModel.AdminViewModel
{
    public class CreateInstructorViewModel
    {
        [Required(ErrorMessage = "Full name is required"), Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone, Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required")]
        public string Country { get; set; } = string.Empty;

        [Display(Name = "Biography")]
        public string? Bio { get; set; }

        [Display(Name = "Introduction Video")]
        public IFormFile? VideoFile { get; set; }

        [Display(Name = "Personal Image")]
        public IFormFile? ImageFile { get; set; }
    }
}
