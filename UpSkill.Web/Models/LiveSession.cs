using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public class LiveSession
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
        [Required]
        public DateTime ScheduledAt { get; set; }
        [Url]
        public string? MeetingUrl { get; set; }
        public int Order { get; set; }
        public int CourseId { get; set; }
        public virtual Course Course { get; set; } = default!;
    }
}