using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Borrow
    {
        public int Id { get; set; }

        [Required]
        public string BorrowerName { get; set; } = string.Empty;

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReturnDate { get; set; }
    }
}
