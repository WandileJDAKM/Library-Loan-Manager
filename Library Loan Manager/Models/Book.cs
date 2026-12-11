using System.ComponentModel.DataAnnotations;// this allows for a datadase annotation to be put into the code
namespace Library_Loan_Manager.Models
{
    public class Book
    {
        public int ID { get; set; }

        [Required, StringLength(150)] //Square brackets mean its a database rule for whatever input is there
        public string Title { get; set; } = "";

        [Required, StringLength(100)]
        public string Author { get; set; } = "";

        [Required]
        public string Isbn { get; set; }

        [Range(0.01, 1000)]
        public decimal dailyfee { get; set; }

        public bool IsAvailable { get; set; } = true;

        public List<Loan> Loans { get; set; } = new();
    }
}
