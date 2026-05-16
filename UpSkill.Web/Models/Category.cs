using System.ComponentModel.DataAnnotations;

namespace UpSkill.Web.Models
{
    public class Category:ISoftDelete
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Class course required")]
        [StringLength(50, ErrorMessage = "The title must not exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }

}