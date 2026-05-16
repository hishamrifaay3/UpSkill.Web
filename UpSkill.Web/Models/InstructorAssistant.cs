using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UpSkill.Web.Models
{
    public class InstructorAssistant:ISoftDelete
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = default!;

        [Required]
        public string InstructorId { get; set; } = string.Empty;
        [ForeignKey("InstructorId")]
        public virtual ApplicationUser Instructor { get; set; } = default!;

        public DateTime AssignedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;

    }
}
