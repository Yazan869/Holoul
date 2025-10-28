using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Holoul.ViewModel
{
    public class CategoryCreateViewModel
    {
        [Required(ErrorMessage = "اسم الصنف مطلوب")]
        [StringLength(100, ErrorMessage = "اسم الصنف يجب أن لا يتجاوز 100 حرف")]
        [Display(Name = "اسم الصنف")]
        public string CategoryName { get; set; }

        [StringLength(500, ErrorMessage = "الوصف يجب أن لا يتجاوز 500 حرف")]
        [Display(Name = "الوصف")]
        public string Description { get; set; }

        [Display(Name = "صورة الصنف")]
        public IFormFile? ImageFile { get; set; }
    }
}