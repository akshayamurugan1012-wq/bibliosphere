using BiblioHub.Data;
using BiblioHub.Models;
using BiblioHub.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioHub.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 9;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Books
        public async Task<IActionResult> Index(string? search, string? genre, string? availability, int page = 1)
        {
            var query = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(b =>
                    b.Title.ToLower().Contains(term) ||
                    b.Author.ToLower().Contains(term) ||
                    b.ISBN.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                query = query.Where(b => b.Genre == genre);
            }

            if (availability == "available")
            {
                query = query.Where(b => b.AvailableCopies > 0);
            }
            else if (availability == "unavailable")
            {
                query = query.Where(b => b.AvailableCopies == 0);
            }

            var totalCount = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            var books = await query
                .OrderBy(b => b.Title)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var genres = await _context.Books
                .Select(b => b.Genre)
                .Where(g => g != null && g != "")
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            var vm = new BookListViewModel
            {
                Books = books,
                Genres = genres,
                SearchTerm = search,
                GenreFilter = genre,
                AvailabilityFilter = availability,
                PageIndex = page,
                TotalPages = totalPages
            };

            return View(vm);
        }

        // GET: /Books/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        // GET: /Books/Create
        [Authorize(Roles = "Admin,Librarian")]
        public IActionResult Create()
        {
            return View(new Book { TotalCopies = 1, AvailableCopies = 1 });
        }

        // POST: /Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Create(Book book)
        {
            if (book.AvailableCopies > book.TotalCopies)
            {
                ModelState.AddModelError(nameof(book.AvailableCopies), "Available copies cannot exceed total copies.");
            }

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            book.DateAdded = DateTime.UtcNow;
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"'{book.Title}' was added to the catalog.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Edit/5
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: /Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();

            if (book.AvailableCopies > book.TotalCopies)
            {
                ModelState.AddModelError(nameof(book.AvailableCopies), "Available copies cannot exceed total copies.");
            }

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            try
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Books.AnyAsync(b => b.Id == id)) return NotFound();
                throw;
            }

            TempData["Success"] = $"'{book.Title}' was updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Books/Delete/5
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: /Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"'{book.Title}' was removed from the catalog.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
