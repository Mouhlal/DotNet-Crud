using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=library.db")
);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseStaticFiles();
app.UseRouting();
app.UseHttpsRedirection();

app.UseAuthorization();

// Seed some sample data: categories, books
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new WebApplication1.Models.Category { Name = "Roman" },
            new WebApplication1.Models.Category { Name = "Science" },
            new WebApplication1.Models.Category { Name = "Histoire" }
        );
        db.SaveChanges();
    }

    if (!db.Books.Any())
    {
        var romanCat = db.Categories.FirstOrDefault(c => c.Name == "Roman");
        db.Books.AddRange(
            new Book { Title = "Le Petit Prince", Author = "Antoine de Saint-Exupéry", ISBN = "978-0156012195", Year = 1943, CategoryId = romanCat?.Id },
            new Book { Title = "L'Étranger", Author = "Albert Camus", ISBN = "978-2070360024", Year = 1942, CategoryId = romanCat?.Id }
        );
        db.SaveChanges();
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.Run();
