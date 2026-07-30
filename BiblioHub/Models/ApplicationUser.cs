using Microsoft.AspNetCore.Identity;

namespace BiblioHub.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public DateTime MembershipDate { get; set; } = DateTime.UtcNow;

        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
