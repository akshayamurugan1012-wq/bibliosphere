namespace BiblioHub.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int TotalMembers { get; set; }
        public int CurrentlyBorrowed { get; set; }
        public int OverdueCount { get; set; }
        public decimal TotalFinesOutstanding { get; set; }
        public decimal TotalFinesCollected { get; set; }
        public List<BorrowRecord> RecentBorrows { get; set; } = new();
        public List<BorrowRecord> OverdueRecords { get; set; } = new();
        public List<KeyValuePair<string, int>> TopGenres { get; set; } = new();
    }
}
