namespace UpSkill.Web.Models.ViewModel.InstructorViewModel
{
    public class InstructorDetailsViewModel : InstructorBaseViewModel
    {
        public string? IntroVideoUrl { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public List<Course> Courses { get; set; } = new();
        public List<Review> Feedbacks { get; set; } = new();
    }
}
