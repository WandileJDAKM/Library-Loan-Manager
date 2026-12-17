using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Library_Loan_Manager.Data;
using Library_Loan_Manager.Extensions;
using Library_Loan_Manager.Models;
using Library_Loan_Manager.Services;

namespace Library_Loan_Manager.Controllers
{
    public class LoansController : Controller
    {
        private readonly AppDbContext _db;
        private readonly AuditLogger _audit;
        private readonly ReportService _reports;

        public LoansController(AppDbContext db, AuditLogger audit, ReportService reports)
        { 
            _db = db;
            _audit = audit;
            _reports = reports; 
        }

        public async Task<IActionResult> Index()
        {
            var loans = await _db.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();

            return View(loans);     // this becomes "Model" in the view
        }
        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View(new Loan());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Loan loan)
        {
            var book = await _db.Books.FindAsync(loan.BookID);
            if (book is null || !book.IsAvailable)
                ModelState.AddModelError(nameof(Loan.BookID), "That book is not available.");
            if (loan.DueDate <= loan.LoanDate)
                ModelState.AddModelError(nameof(Loan.DueDate), "Due date must be after the loan date.");

            if (!ModelState.IsValid) { await LoadListsAsync(); return View(loan); }

            book!.IsAvailable = false;                      // business rule: book is now out
            _db.Loans.Add(loan);
            await _db.SaveChangesAsync();                   // both changes saved in one transaction
            _audit.Log($"Loan created: book {loan.BookID} -> member {loan.MemberID}");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var loan = await _db.Loans.Include(l => l.Book).FirstOrDefaultAsync(l => l.Id == id);
            if (loan is not null && loan.ReturnedDate is null)
            {
                loan.ReturnedDate = DateTime.Today;
                loan.Book!.IsAvailable = true;
                await _db.SaveChangesAsync();
                _audit.Log($"Loan {id} returned. Fine: {loan.CalculateFine()}");
                TempData["Message"] = $"Returned. Fine due: {loan.CalculateFine()}";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Report() => View(await _reports.GetMemberSummariesAsync());

        private async Task LoadListsAsync()
        {
            ViewBag.Books = new SelectList(await _db.Books.Where(b => b.IsAvailable).ToListAsync(), "Id", "Title");
            ViewBag.Members = new SelectList(await _db.Members.ToListAsync(), "Id", "FullName");
        }
    }
}