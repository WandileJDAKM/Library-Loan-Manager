using Library_Loan_Manager.Data;
using Library_Loan_Manager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryLoanManager.Controllers;

public class BooksController : Controller
{
    private readonly AppDbContext _db;

    // DI gives us the DbContext automatically
    public BooksController(AppDbContext db) => _db = db;

    // GET /Books?search=c#
    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Books.AsQueryable();
        if (string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search));

        ViewBag.Search = search;
        return View(await query.OrderBy(b => b.Title).ToListAsync());
    }

    // GET /Books/Create  -> show empty form
    public IActionResult Create() => View();

    // POST /Books/Create -> save the form
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid) return View(book);   // show errors again
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));       // Post-Redirect-Get pattern
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is not null && book.IsAvailable)
        {
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}