using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UpSkill.Web.Models.ViewModel.CourseViewModel
{
    public class CourseCreateViewModel
    {
        public int Id { get; set; } // مفيد في عملية الـ Edit

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(100, MinimumLength = 5)]
        [Display(Name = "عنوان الكورس")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "الوصف مطلوب")]
        [MinLength(20)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "السعر مطلوب")]
        [Range(0, 10000)]
        public decimal Price { get; set; }

        public bool IsFree { get; set; }

        [Required(ErrorMessage = "يجب اختيار القسم")]
        public int SelectedCategoryId { get; set; }

        [Required(ErrorMessage = "يجب اختيار نوع الكورس")]
        public Course.CourseType Type { get; set; }

        [Display(Name = "صورة الكورس")]
        public IFormFile? ImageFile { get; set; } // تم نقله هنا لسهولة التعامل

        public IEnumerable<SelectListItem>? Categories { get; set; }
    }
}