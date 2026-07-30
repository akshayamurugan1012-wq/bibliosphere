namespace BiblioHub.Models
{
    public enum BorrowStatus
    {
        Borrowed,
        Returned,
        Overdue
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Librarian = "Librarian";
        public const string Member = "Member";

        public static readonly string[] All = { Admin, Librarian, Member };
    }
}
