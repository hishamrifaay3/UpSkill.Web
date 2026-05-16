namespace UpSkill.Web.Models.ViewModel.AdminViewModel
{
    public class InstructorListItemViewModel
    {
        public string InstructorId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? ProfilePicture { get; set; }
        public int CoursesCount { get; set; }
    }
}
