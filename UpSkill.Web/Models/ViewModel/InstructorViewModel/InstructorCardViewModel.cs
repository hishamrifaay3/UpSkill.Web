namespace UpSkill.Web.Models.ViewModel.InstructorViewModel
{
    public class InstructorCardViewModel: InstructorBaseViewModel
    {
        public int CoursesCount { get; set; }
        public List<string> TopCourses { get; set; } = new List<string>();
    }
}
