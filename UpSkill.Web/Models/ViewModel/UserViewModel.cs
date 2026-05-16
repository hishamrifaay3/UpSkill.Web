namespace UpSkill.Web.Models.ViewModel
{
    public class UserViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int EnrolledCoursesCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}
