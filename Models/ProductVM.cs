using Microsoft.AspNetCore.Mvc.Rendering;
using My_Store.Entities;
using System.ComponentModel.DataAnnotations;

namespace My_Store.Models
{
    public class ProductVM
    {
        [Required]
        public int ProductId { get; set; }

        public CategoryVM Category { get; set; }

        public List<SelectListItem> Categories { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }
        
        [Required]
        public int Stock { get; set; }

        public string? ImageName { get; set; } = null;

        public IFormFile? ImageFile { get; set; }
    }
}
