using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;

        public string? ISBN { get; set; }

        [Display(Name = "Year")]
        public int Year { get; set; }
        
        [Display(Name = "Catégorie")]
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
