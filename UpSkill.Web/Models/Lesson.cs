using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public class Lesson : ISoftDelete
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public string? VideoUrl { get; set; }
        public string? PdfUrl { get; set; }
        public int Order { get; set; }

        [Required]
        public int CourseId { get; set; }
        public virtual Course Course { get; set; } = default!;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}