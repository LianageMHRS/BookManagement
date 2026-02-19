using System.ComponentModel.DataAnnotations;

namespace BookManagement.API.DTOs
{
    public class BookDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN must be 13 digits.")]
        public string Isbn { get; set; } = string.Empty;

        [Required]
        public DateTime PublicationDate { get; set; }
    }
}
