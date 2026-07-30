namespace BiblioHub.Models.ViewModels
{
    public class BookListViewModel
    {
        public List<Book> Books { get; set; } = new();
        public List<string> Genres { get; set; } = new();

        public string? SearchTerm { get; set; }
        public string? GenreFilter { get; set; }
        public string? AvailabilityFilter { get; set; } // "available", "unavailable", or null

        public int PageIndex { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
    }
}
