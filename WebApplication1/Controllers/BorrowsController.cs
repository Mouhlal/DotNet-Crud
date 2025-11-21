using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class BorrowsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Borrows/Create?bookId=5
        public async Task<IActionResult> Create(int? bookId)
        {
            if (bookId == null) return NotFound();
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound();
            var active = await _context.Borrows.AnyAsync(b => b.BookId == book.Id && b.ReturnDate == null);
            if (active) return BadRequest("Livre déjà emprunté");
            var model = new Borrow { BookId = book.Id };
            ViewData["BookTitle"] = book.Title;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,BorrowerName")] Borrow borrow)
        {
            if (ModelState.IsValid)
            {
                var active = await _context.Borrows.AnyAsync(b => b.BookId == borrow.BookId && b.ReturnDate == null);
                if (active) return BadRequest("Livre déjà emprunté");
                borrow.BorrowDate = DateTime.UtcNow;
                _context.Borrows.Add(borrow);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Books");
            }
            return View(borrow);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int bookId)
        {
            var borrow = await _context.Borrows.FirstOrDefaultAsync(b => b.BookId == bookId && b.ReturnDate == null);
            if (borrow == null) return NotFound();
            borrow.ReturnDate = DateTime.UtcNow;
            _context.Borrows.Update(borrow);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Books");
        }
    }
}
