using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UpSkill.Web.Models
{
    public class ClassRoom
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ClassName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; } = default!;

        public virtual ICollection<ClassStudent> Students { get; set; } = new List<ClassStudent>();
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}