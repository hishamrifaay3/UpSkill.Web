using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "التعليق لا يمكن أن يكون فارغاً")]
        [StringLength(1500)]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public int PostId { get; set; }
        public virtual Post Post { get; set; } = default!;

        [Required]
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser User { get; set; } = default!;

        public bool IsHidden { get; set; } = false;
    }
}