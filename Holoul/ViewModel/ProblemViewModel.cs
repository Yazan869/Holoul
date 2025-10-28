// File: Models/ProblemViewModel.cs - CORRECTED AND MERGED

using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Holoul.ViewModel;

namespace Holoul.Models
{
    public class ProblemViewModel
    {
        [Required(ErrorMessage = "الوصف مطلوب.")]
        [Display(Name = "وصف المشكلة")]
        public string ProblemDescription { get; set; }

        [Display(Name = "صورة المشكلة")]
        public IFormFile? ProblemImage { get; set; }

        public List<ResponsePart> AiSolution { get; set; } = new List<ResponsePart>();

        public string? YouTubeLink { get; set; }

        [Display(Name = "الفئة")]
        public int? CategoryId { get; set; }

        // This is your friend's property for the rating system. The nullable type is a good change.
        public int? SolutionId { get; set; }

        // --- THIS IS THE ESSENTIAL PROPERTY THAT WAS MISSING ---
        // It is required to pass the category name from the link to the final AI prompt.
        // DO NOT REMOVE THIS.
        public string Category { get; set; }

        // This nested class seems unused if you already have a `ResponsePart` model.
        // It's safe to keep, but just be aware that the rest of the code uses `ResponsePart`.

        public List<SolutionStepViewModel> SolutionSteps { get; set; } = new();

        public class AiSolutionPart
        {
            public string Type { get; set; } // "text" or "image"
            public string Content { get; set; }
        }
    }
}