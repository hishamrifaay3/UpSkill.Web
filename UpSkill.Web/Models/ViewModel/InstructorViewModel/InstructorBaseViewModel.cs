namespace UpSkill.Web.Models.ViewModel.InstructorViewModel
{
    public class InstructorBaseViewModel
    {
        public string InstructorId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public double AverageRating { get; set; }
    }
}
