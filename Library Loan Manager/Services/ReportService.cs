using Library_Loan_Manager.Data;
using Library_Loan_Manager.Extensions;
using Library_Loan_Manager.Models;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Library_Loan_Manager.Services
{
    public class ReportService
    {
        private readonly AppDbContext _db;
        public ReportService(AppDbContext db) => _db = db;

        // 1) Anonymous type projection: a throw-away shape for the API
        public async Task<IEnumerable<object>> GetOverdueAsync()
        {
            var loans = await _db.Loans.Include(l => l.Book).Include(l => l.Member).ToListAsync();

            return loans.Overdue()                                  // our extension method
                .Select(l => new                                    // <- anonymous type
                {
                    l.Id,
                    Book = l.Book!.Title,
                    Member = l.Member!.FullName,
                    l.DueDate,
                    DaysOverdue = l.DaysOverdue(),
                    Fine = l.CalculateFine().ToString()
                })
                .OrderByDescending(x => x.DaysOverdue)
                .ToList<object>();
        }

        // 2) GroupBy + aggregate
        public async Task<List<MemberSummary>> GetMemberSummariesAsync()
        {
            var loans = await _db.Loans.Include(l => l.Book).Include(l => l.Member).ToListAsync();

            var grouped = loans
                .GroupBy(l => l.Member!.FullName)                    // one group per member
                .Select(g => new                                     // anonymous type again
                {
                    Member = g.Key,
                    Total = g.Count(),
                    Overdue = g.Count(l => l.IsOverdue()),
                    Fines = g.Aggregate(Money.Zero, (sum, l) => sum + l.CalculateFine())   // uses Money +
                })
                .OrderByDescending(x => x.Fines.Amount);

            return grouped.Select(x => new MemberSummary(x.Member, x.Total, x.Overdue, x.Fines.ToString())).ToList();
        }
    }
}