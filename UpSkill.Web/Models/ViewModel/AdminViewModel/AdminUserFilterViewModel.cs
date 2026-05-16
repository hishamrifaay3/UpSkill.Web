using Microsoft.AspNetCore.Mvc.Rendering;

namespace UpSkill.Web.Models.ViewModel.AdminViewModel
{
    public class AdminUserFilterViewModel
    {
        public List<UserViewModel> Users { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
        public List<SelectListItem> Courses { get; set; } = new();
        public List<SelectListItem> Instructors { get; set; } = new();
        public List<SelectListItem> Countries { get; set; } = new(); // فلتر الدول الجديد

        public string? SelectedCategoryId { get; set; }
        public string? SelectedCourseId { get; set; }
        public string? SelectedInstructorId { get; set; }
        public string? SelectedCountry { get; set; } // القيمة المختارة للدولة
        public string? UserStatus { get; set; }
    }
}
