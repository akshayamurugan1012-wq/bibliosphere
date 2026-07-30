using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiblioHub.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        [Required]
        public int BookId { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book? Book { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public BorrowStatus Status { get; set; } = BorrowStatus.Borrowed;

        [Column(TypeName = "decimal(10,2)")]
        public decimal FineAmount { get; set; } = 0m;

        public bool IsFinePaid { get; set; } = false;

        [NotMapped]
        public bool IsOverdue => Status == BorrowStatus.Borrowed && DateTime.UtcNow.Date > DueDate.Date;

        [NotMapped]
        public int DaysOverdue => IsOverdue ? (DateTime.UtcNow.Date - DueDate.Date).Days : 0;
    }
}
