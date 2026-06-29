using Microsoft.EntityFrameworkCore;
using GSULibrary.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure the SQLite Database Context connection gateway
builder.Services.AddDbContext<GSUBookContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=GSUBooks.sqlite"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Sets default web route to open your book index catalog view instantly on startup
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Book}/{action=Index}/{id?}");

// Automatically seed mock books into your database if it is empty at startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<GSUBookContext>();
    
    // Generates the SQLite database file schema seamlessly
    context.Database.EnsureCreated();

    // Look for any existing books. If none are found, insert these records.
    if (!context.Books.Any())
    {
        context.Books.AddRange(
            new GSUBook
            {
                Name = "Introduction to Health Informatics",
                Author = "Zoha Shaik",
                ISBN = "978-1234567890",
                Price = 79.99m,
                NumberOfCopy = 5
            },
            new GSUBook
            {
                Name = "Data Modernization in Public Health",
                Author = "Jane Doe",
                ISBN = "978-9876543210",
                Price = 54.50m,
                NumberOfCopy = 3
            }
        );
        context.SaveChanges();
    }
}

app.Run();