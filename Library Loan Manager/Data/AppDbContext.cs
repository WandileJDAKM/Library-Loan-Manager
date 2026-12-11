using Library_Loan_Manager.Models;
using Microsoft.EntityFrameworkCore;
namespace Library_Loan_Manager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>(); // becomes the "Books" table
        public DbSet<Member> Members => Set<Member>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Book>().Property(x => x.dailyfee).HasPrecision(10, 2);
            b.Entity<Loan>().HasOne(l => l.Book).WithMany(x => x.Loans).HasForeignKey(l => l.BookID);
            b.Entity<Loan>().HasOne(l => l.Member).WithMany(m => m.Loans).HasForeignKey(l => l.MemberID);

        }
    }
}
