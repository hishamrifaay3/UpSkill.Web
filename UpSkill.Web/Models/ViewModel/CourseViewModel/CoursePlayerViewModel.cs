namespace UpSkill.Web.Models.ViewModel.CourseViewModel
{
    public class CoursePlayerViewModel
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public Lesson? CurrentLesson { get; set; }
        public List<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
