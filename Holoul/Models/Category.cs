using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace Holoul.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "اسم الصنف مطلوب")]
    [StringLength(100, ErrorMessage = "اسم الصنف يجب أن لا يتجاوز 100 حرف")]
    [Display(Name = "اسم الصنف")]
    public string CategoryName { get; set; } = null!;

    [StringLength(500, ErrorMessage = "الوصف يجب أن لا يتجاوز 500 حرف")]
    [Display(Name = "الوصف")]
    public string Description { get; set; } = null!;

    [Display(Name = "صورة الصنف")]

    public string CategoryImage { get; set; } = null!;

    [NotMapped]
    public IFormFile? ImageFile { get; set; }


    public virtual ICollection<Aisolution> Aisolutions { get; set; } = new List<Aisolution>();

    public virtual ICollection<Problem> Problems { get; set; } = new List<Problem>();
}
