namespace UpSkill.Web.Models.ViewModel.HomeViewModel
{
    public class HomeIndexViewModel
    {
        public List<Review> PlatformReviews { get; set; }
        public List<Course> LatestCourses { get; set; }
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public bool HasEnrolledCourses { get; set; }
    }
}
