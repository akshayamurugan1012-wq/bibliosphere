using BiblioHub.Data;
using BiblioHub.Models;
using BiblioHub.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioHub.Controllers
{
    [Authorize(Roles = "Admin,Librarian")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var allRecords = await _context.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.User)
                .ToListAsync();

            foreach (var r in allRecords)
            {
                if (r.Status == BorrowStatus.Borrowed && DateTime.UtcNow.Date > r.DueDate.Date)
                {
                    r.Status = BorrowStatus.Overdue;
                }
            }
            await _context.SaveChangesAsync();

            var topGenres = await _context.Books
                .Where(b => b.Genre != null && b.Genre != "")
                .GroupBy(b => b.Genre)
                .Select(g => new { Genre = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                TotalBooks = await _context.Books.CountAsync(),
                TotalCopies = await _context.Books.SumAsync(b => b.TotalCopies),
                AvailableCopies = await _context.Books.SumAsync(b => b.AvailableCopies),
                TotalMembers = await _context.Users.CountAsync(),
                CurrentlyBorrowed = allRecords.Count(r => r.Status is BorrowStatus.Borrowed or BorrowStatus.Overdue),
                OverdueCount = allRecords.Count(r => r.Status == BorrowStatus.Overdue),
                TotalFinesOutstanding = allRecords.Where(r => r.FineAmount > 0 && !r.IsFinePaid).Sum(r => r.FineAmount),
                TotalFinesCollected = allRecords.Where(r => r.FineAmount > 0 && r.IsFinePaid).Sum(r => r.FineAmount),
                RecentBorrows = allRecords.OrderByDescending(r => r.BorrowDate).Take(8).ToList(),
                OverdueRecords = allRecords.Where(r => r.Status == BorrowStatus.Overdue).OrderBy(r => r.DueDate).Take(8).ToList(),
                TopGenres = topGenres.Select(g => new KeyValuePair<string, int>(g.Genre, g.Count)).ToList()
            };

            return View(vm);
        }
    }
}
