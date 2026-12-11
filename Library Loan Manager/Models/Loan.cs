using System.ComponentModel.DataAnnotations;
namespace Library_Loan_Manager.Models
{
    public class Loan
    {
        public int Id { get; set; }
        [Required] 
        public string BookID { get; set; }
        public Book Book { get; set; }

        [Required] 
        public int MemberID {  get; set; }
        public Member Member { get; set; }

        public DateTime LoanDate { get; set; } = DateTime.Today;
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(14);
        public DateTime ReturnedDate { get; set; } // null = still out
    }
}
