using Library_Loan_Manager.Models;
namespace Library_Loan_Manager.Extensions
{
    public static class LoanExtensions            // must be static
    {
        // "this Loan loan" is what makes it an extension method
        public static bool IsOverdue(this Loan loan) =>
            loan.ReturnedDate is null && DateTime.Today > loan.DueDate;

        public static int DaysOverdue(this Loan loan)
        {
            var end = loan.ReturnedDate ?? DateTime.Today;           // ?? = "if null use..."
            return Math.Max(0, (end.Date - loan.DueDate.Date).Days);
        }

        public static Money CalculateFine(this Loan loan)
        {
            var fee = new Money(loan.Book?.DailyFee ?? 0);
            return fee * loan.DaysOverdue();                          // our overloaded * operator
        }

        // Extension on a collection: lets us chain it in LINQ
        public static IEnumerable<Loan> Overdue(this IEnumerable<Loan> loans) =>
            loans.Where(l => l.IsOverdue());
    }

}