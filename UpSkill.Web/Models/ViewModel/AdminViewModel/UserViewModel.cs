namespace UpSkill.Web.Models.ViewModel.AdminViewModel
{
    public class UserViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty; // الإضافة الجديدة
        public string Country { get; set; } = "N/A";
        public int EnrolledCoursesCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}
