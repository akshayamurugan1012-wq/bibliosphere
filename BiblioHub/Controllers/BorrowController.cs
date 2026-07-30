using BiblioHub.Data;
using BiblioHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioHub.Controllers
{
    [Authorize]
    public class BorrowController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public BorrowController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
        }

        private int BorrowPeriodDays => _configuration.GetValue<int>("LibrarySettings:BorrowPeriodDays", 14);
        private decimal FinePerDay => _configuration.GetValue<decimal>("LibrarySettings:FinePerDayOverdue", 5.00m);
        private int MaxBooksPerMember => _configuration.GetValue<int>("LibrarySettings:MaxBooksPerMember", 5);

        // GET: /Borrow  -> "My Books" for the signed-in user
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var records = await _context.BorrowRecords
                .Include(r => r.Book)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.BorrowDate)
                .ToListAsync();

            await UpdateOverdueStatusesAsync(records);
            return View(records);
        }

        // POST: /Borrow/BorrowBook/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrowBook(int bookId)
        {
            var userId = _userManager.GetUserId(User)!;
            var book = await _context.Books.FindAsync(bookId);

            if (book == null || book.AvailableCopies <= 0)
            {
                TempData["Error"] = "This book is not currently available.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var activeCount = await _context.BorrowRecords
                .CountAsync(r => r.UserId == userId && r.Status != BorrowStatus.Returned);

            if (activeCount >= MaxBooksPerMember)
            {
                TempData["Error"] = $"You have reached the maximum of {MaxBooksPerMember} borrowed books.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var alreadyBorrowed = await _context.BorrowRecords
                .AnyAsync(r => r.UserId == userId && r.BookId == bookId && r.Status != BorrowStatus.Returned);
            if (alreadyBorrowed)
            {
                TempData["Error"] = "You already have an active loan for this book.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var record = new BorrowRecord
            {
                BookId = book.Id,
                UserId = userId,
                BorrowDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(BorrowPeriodDays),
                Status = BorrowStatus.Borrowed
            };

            book.AvailableCopies -= 1;

            _context.BorrowRecords.Add(record);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"You borrowed '{book.Title}'. Due back on {record.DueDate:MMM dd, yyyy}.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Borrow/ReturnBook/5  (BorrowRecord id)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var record = await _context.BorrowRecords.Include(r => r.Book).FirstOrDefaultAsync(r => r.Id == id);
            if (record == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var isStaff = User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Librarian);
            if (record.UserId != userId && !isStaff)
            {
                return Forbid();
            }

            if (record.Status == BorrowStatus.Returned)
            {
                TempData["Error"] = "This book has already been returned.";
                return RedirectToAction(nameof(Index));
            }

            record.ReturnDate = DateTime.UtcNow;
            if (record.ReturnDate.Value.Date > record.DueDate.Date)
            {
                var daysLate = (record.ReturnDate.Value.Date - record.DueDate.Date).Days;
                record.FineAmount = daysLate * FinePerDay;
            }
            record.Status = BorrowStatus.Returned;

            if (record.Book != null)
            {
                record.Book.AvailableCopies = Math.Min(record.Book.TotalCopies, record.Book.AvailableCopies + 1);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = record.FineAmount > 0
                ? $"Book returned. A fine of {record.FineAmount:C} was applied for {(record.ReturnDate!.Value.Date - record.DueDate.Date).Days} day(s) overdue."
                : "Book returned. Thank you!";

            return RedirectToAction(nameof(Index));
        }

        // POST: /Borrow/PayFine/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> PayFine(int id)
        {
            var record = await _context.BorrowRecords.FindAsync(id);
            if (record == null) return NotFound();

            record.IsFinePaid = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Fine marked as paid.";
            return RedirectToAction(nameof(History));
        }

        // GET: /Borrow/History  -> full loan history (staff only)
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> History(string? status)
        {
            var query = _context.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.User)
                .AsQueryable();

            var records = await query.OrderByDescending(r => r.BorrowDate).ToListAsync();
            await UpdateOverdueStatusesAsync(records);

            if (status == "overdue")
            {
                records = records.Where(r => r.IsOverdue).ToList();
            }
            else if (status == "borrowed")
            {
                records = records.Where(r => r.Status == BorrowStatus.Borrowed).ToList();
            }
            else if (status == "returned")
            {
                records = records.Where(r => r.Status == BorrowStatus.Returned).ToList();
            }

            ViewBag.StatusFilter = status;
            return View(records);
        }

        private async Task UpdateOverdueStatusesAsync(List<BorrowRecord> records)
        {
            var changed = false;
            foreach (var r in records)
            {
                if (r.Status == BorrowStatus.Borrowed && DateTime.UtcNow.Date > r.DueDate.Date)
                {
                    r.Status = BorrowStatus.Overdue;
                    changed = true;
                }
            }
            if (changed)
            {
                await _context.SaveChangesAsync();
            }
        }
    }
}
