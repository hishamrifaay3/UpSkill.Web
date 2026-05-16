using System.ComponentModel.DataAnnotations;
using UpSkill.Web.Models;

public class InstructorProfile : ISoftDelete
{
    public int Id { get; set; }

    public string? Bio { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string? IntroVideoUrl { get; set; }
    [Required(ErrorMessage = "يرجى اختيار الدولة")]
    public string Country { get; set; } = string.Empty;

    public string UserId { get; set; } = default!;
    public virtual ApplicationUser User { get; set; } = default!;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
}