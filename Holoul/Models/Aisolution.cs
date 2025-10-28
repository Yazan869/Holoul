using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Holoul.Models;

public partial class Aisolution
{
    public int Id { get; set; }

    public string? Promot { get; set; }

    public string? Text { get; set; }

    public string? YouTubeVideoUrl { get; set; }

    [Display(Name = "CategoryId")]
    public int? CatigoryId { get; set; }

    public bool? IsAccept { get; set; }

    public bool? IsSolve { get; set; }

    public DateOnly? Date { get; set; }

    public virtual ICollection<AisolutionImage> AisolutionImages { get; set; } = new List<AisolutionImage>();
    [Display(Name = "Category")]
    public virtual Category? Catigory { get; set; }
}
