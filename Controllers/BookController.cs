using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GSULibrary.Models;

namespace GSULibrary.Controllers
{
    public class BookController : Controller
    {
        private readonly GSUBookContext _context;

        public BookController(GSUBookContext context)
        {
            _context = context;
        }

        // 1. GET: /Book or /Book/Index
        // Displays the main table listing all books
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books.ToListAsync();
            return View(books);
        }

        // 2. GET: /Book/Create
        // Opens the empty form to add a new book
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Book/Create
        // Saves the new book to the database if validation passes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GSUBookId,Name,Author,ISBN,Price,NumberOfCopy")] GSUBook gSUBook)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gSUBook);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gSUBook);
        }

        // 3. GET: /Book/Edit/5
        // Opens the form pre-filled with an existing book's details
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gSUBook = await _context.Books.FindAsync(id);
            if (gSUBook == null)
            {
                return NotFound();
            }
            return View(gSUBook);
        }

        // POST: /Book/Edit/5
        // Saves the changes made to an existing book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("GSUBookId,Name,Author,ISBN,Price,NumberOfCopy")] GSUBook gSUBook)
        {
            if (id != gSUBook.GSUBookId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gSUBook);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GSUBookExists(gSUBook.GSUBookId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(gSUBook);
        }

        // 4. GET: /Book/Delete/5
        // Opens the intermediate confirmation page ("Are you sure you want to delete this?")
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gSUBook = await _context.Books
                .FirstOrDefaultAsync(m => m.GSUBookId == id);
            if (gSUBook == null)
            {
                return NotFound();
            }

            return View(gSUBook);
        }

        // POST: /Book/Delete/5
        // Performs the actual deletion from the database after confirmation
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gSUBook = await _context.Books.FindAsync(id);
            if (gSUBook != null)
            {
                _context.Books.Remove(gSUBook);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool GSUBookExists(int id)
        {
            return _context.Books.Any(e => e.GSUBookId == id);
        }
    }
}