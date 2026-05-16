namespace UpSkill.Web.Models.ViewModel.CommunityViewModel
{
    public class CommunityIndexViewModel
    {
        public int ClassRoomId { get; set; }
        public string CourseTitle { get; set; }
        public List<PostViewModel> Posts { get; set; } = new List<PostViewModel>();
    }
}
