namespace UpSkill.Web.Models.ViewModel.CommunityViewModel
{
    public class PostViewModel
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string AuthorName { get; set; }
        public string AuthorImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool CanDelete { get; set; } // عشان نظهر زر المسح للصاحب البوست أو المدرس
        public List<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();
    }
}
