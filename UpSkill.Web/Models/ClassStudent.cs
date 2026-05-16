using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UpSkill.Web.Models
{
    public class ClassStudent
    {
        [Key]
        public int Id { get; set; }

        // تم توحيد الاسم ليكون ClassRoomId
        public int ClassRoomId { get; set; }

        [ForeignKey("ClassRoomId")] // تأكد أن الاسم هنا يطابق الخاصية أعلاه
        public virtual ClassRoom ClassRoom { get; set; } = default!;

        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = default!;

        public DateTime JoinedAt { get; set; } = DateTime.Now;
    }
}