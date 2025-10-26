using Microsoft.EntityFrameworkCore;
using Upgaming.BookCatalog.Data;
using Uppgaming.BookCatalog.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/books", async (AppDbContext db) =>
{
    var books = await db.Books
        .Include(b => b.Author)
        .Select(b => new
            {
                b.Id,
                b.Title,
                Author = b.Author!.Name,
                b.PublicationYear
            })
            .ToListAsync();
        return Results.Ok(books);
});

app.MapGet("/api/authors/{id}/books", async (int id, AppDbContext db) =>
{
    var author = await db.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
    if (author == null) return Results.NotFound("Author not found");
    return Results.Ok(author.Books);
});

app.MapPost("/api/books", async (AppDbContext db, Book book) =>
{
    if (string.IsNullOrWhiteSpace(book.Title))
        return Results.BadRequest("Title cannot be empty,");

    if (book.PublicationYear > DateTime.UtcNow.Year)
        return Results.BadRequest("Publication year cannot be in the future.");

    var authorExists = await db.Authors.AnyAsync(a => a.Id == book.AuthorId);
    if (!authorExists)
        return Results.BadRequest("Author not found.");

    db.Books.Add(book);
    await db.SaveChangesAsync();
    
    return Results.Created($"/api/books/{book.Id}", book);
});

app.MapPut("/api/books/{id}", async (int id, AppDbContext db, Book updated) =>
{
    var book = await db.Books.FindAsync(id);
    if (book == null) return Results.NotFound();

    book.Title = updated.Title;
    book.PublicationYear = updated.PublicationYear;
    book.AuthorId = updated.AuthorId;
    
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/books/{id}", async (int id, AppDbContext db) =>
{
    var book = await db.Books.FindAsync(id);
    if (book == null) return Results.NotFound();
    db.Books.Remove(book);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();