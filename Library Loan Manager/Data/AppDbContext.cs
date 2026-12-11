using Library_Loan_Manager.Models;
using Microsoft.EntityFrameworkCore;
namespace Library_Loan_Manager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>(); // becomes the "Books" table
    }
}
