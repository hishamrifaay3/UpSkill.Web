using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public class Student : ISoftDelete
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser User { get; set; } = default!;
        [Required]
        public string Country { get; set; } = string.Empty;
        public int Points { get; set; } = 0;
        public string? EducationLevel { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}