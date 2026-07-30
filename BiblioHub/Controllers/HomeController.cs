using System.Diagnostics;
using BiblioHub.Data;
using BiblioHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioHub.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalCopies = await _context.Books.SumAsync(b => b.TotalCopies);
            ViewBag.AvailableCopies = await _context.Books.SumAsync(b => b.AvailableCopies);

            var recentBooks = await _context.Books
                .OrderByDescending(b => b.DateAdded)
                .Take(6)
                .ToListAsync();

            return View(recentBooks);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(Activity.Current?.Id ?? HttpContext.TraceIdentifier);
        }
    }
}
