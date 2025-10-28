using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Holoul.ViewModel
{
    public class CategoryEditViewModel
    {
        public int CategoryId { get; set; }

        [Required]
        public string CategoryName { get; set; }

        public string Description { get; set; }

        public string ExistingImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
