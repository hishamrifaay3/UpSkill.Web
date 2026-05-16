using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models.ViewModel.AdminViewModel
{
    public class ManageStudentViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone, Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;


        [Required, DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string NewPassword { get; set; } = string.Empty;

        public bool IsDeleted { get; set; } // لمعرفة حالة الطالب (نشط أم في الأرشيف)
    }
}
