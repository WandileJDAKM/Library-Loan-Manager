using Library_Loan_Manager.Data;
using Library_Loan_Manager.Models;
using Library_Loan_Manager.Services;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=library.db"));

builder.Services.AddScoped<AuditLogger>();

builder.Services.AddScoped<ReportService>();

builder.Services.AddControllersWithViews()
    .AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}
    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Books.Any())
    {
        db.Books.AddRange(
            new Book { Title = "Pro C# 10 with .NET 6", Author = "Troelsen & Japikse", Isbn = "978-1-4842-7868-0", dailyfee = 5.50m },
            new Book { Title = "C# Player's Guide", Author = "R.B. Whitaker", Isbn = "978-0-9855801-3-6", dailyfee = 4.00m },
            new Book { Title = "Visual C# 2017", Author = "J. Farrell", Isbn = "978-1-337-10211-1", dailyfee = 3.25m });
        db.Members.AddRange(
            new Member { Name = "Thabo Mokoena", Email = "thabo@example.com" },
            new Member { Name = "Aisha Patel", Email = "aisha@example.com" });
        db.SaveChanges();

        db.Loans.Add(new Loan
        {
            BookID = 1,
            MemberID = 1,
            LoanDate = DateTime.Today.AddDays(-20),
            DueDate = DateTime.Today.AddDays(-6)
        });
        db.Books.Find(1)!.IsAvailable = false;
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
