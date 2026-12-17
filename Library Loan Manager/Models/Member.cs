using System.ComponentModel.DataAnnotations; 
namespace Library_Loan_Manager.Models
{
    public class Member
    {
        public int ID { get; set; }
        [Required] public string Name { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        public List<Loan> Loans { get; set; } = new();
    }
}
