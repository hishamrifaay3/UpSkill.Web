using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models.ViewModel.AssistantViewModel
{
    public class EditAssistantViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? InstructorId { get; set; } = string.Empty;

        // الحقول الجديدة (اختيارية: لو سابها فاضية الباسورد مش هيتغير)
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        public string? ConfirmPassword { get; set; }
    }
}
