using Library_Loan_Manager.Data;
using Library_Loan_Manager.Models;
using Library_Loan_Manager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Loan_Manager.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BooksApiController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll() =>
            await _db.Books.AsNoTracking().ToListAsync();

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Book>> Get(int id)
        {
            var book = await _db.Books.FindAsync(id);
            return book is null ? NotFound() : book;
        }

        [HttpPost]
        public async Task<ActionResult<Book>> Create(Book book)
        {
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = book.ID }, book);   // 201 + Location header
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Book book)
        {
            if (id != book.ID) return BadRequest();
            if (!await _db.Books.AnyAsync(b => b.ID == id)) return NotFound();
            _db.Entry(book).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book is null) return NotFound();
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }

    [ApiController]
    [Route("api/reports")]
    public class ReportsApiController : ControllerBase
    {
        private readonly ReportService _reports;
        public ReportsApiController(ReportService reports) => _reports = reports;

        [HttpGet("overdue")]
        public async Task<IActionResult> Overdue() => Ok(await _reports.GetOverdueAsync());
    }
}

