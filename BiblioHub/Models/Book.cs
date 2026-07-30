using System.ComponentModel.DataAnnotations;

namespace BiblioHub.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [StringLength(80)]
        public string Genre { get; set; } = string.Empty;

        [StringLength(120)]
        public string Publisher { get; set; } = string.Empty;

        [Display(Name = "Published Year")]
        [Range(1000, 9999)]
        public int PublishedYear { get; set; }

        [Range(0, 1000)]
        [Display(Name = "Total Copies")]
        public int TotalCopies { get; set; } = 1;

        [Range(0, 1000)]
        [Display(Name = "Available Copies")]
        public int AvailableCopies { get; set; } = 1;

        [StringLength(500)]
        [Display(Name = "Cover Image URL")]
        public string? CoverImageUrl { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.UtcNow;

        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();

        public bool IsAvailable => AvailableCopies > 0;
    }
}
