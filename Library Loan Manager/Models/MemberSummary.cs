namespace Library_Loan_Manager.Models
{
    public record MemberSummary(string Member, int TotalLoans, int OverdueLoans, string TotalFines);
}
