using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Upgaming.BookCatalog.Data;
using Upgaming.BookCatalog.Models;
using Upgaming.BookCatalog.DTOs;
using Upgaming.BookCatalog.Validators;

namespace Upgaming.BookCatalog.Endpoints;

public static class AuthorEndpoints
{
    public static RouteGroupBuilder MapAuthorEndpoints(this RouteGroupBuilder group)
    {
        var authorsGroup = group.MapGroup("/authors").WithTags("Authors");
        // Get all authors
        authorsGroup.MapGet("/", async (AppDbContext db) =>
        {
            var authors = await db.Authors
                .Include(a => a.Books)
                .Select(a => new
                {
                    a.Id,
                    a.Name,
                    Books = a.Books.Select(b => new BookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        AuthorName = b.Author.Name,
                        PublicationYear = b.PublicationYear,
                    })
                })
                .ToListAsync();
            
            return Results.Ok(authors);
        });
        
        // Add an author
        authorsGroup.MapPost("/", async (AppDbContext db, CreateAuthorRequest request, IServiceProvider services) =>
        {
            var validator = services.GetRequiredService<IValidator<CreateAuthorRequest>>();
            var validationResult = await validator.ValidateAsync(request);
            if(!validationResult.IsValid)
                return Results.BadRequest(validationResult.Errors);

            var author = new Author
            {
                Name = request.Name,
                Books = request.Books.Select(b => new Book
                {
                    Title = b.Title,
                    PublicationYear = b.PublicationYear
                }).ToList()
            };
            db.Authors.Add(author);
            await db.SaveChangesAsync();

            var response = new
            {
                author.Id,
                author.Name,
                Books = author.Books.Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.PublicationYear
                })
            };
            
            return Results.Created($"/{author.Id}", response);
        });
        // Update Author With Id
        authorsGroup.MapPut("/{id}", async (int id, AppDbContext db, Author updated) =>
        {
            var author = await db.Authors.FindAsync(id);
            if (author == null) return Results.NotFound("Author not found");
            
            author.Name = updated.Name;
            await db.SaveChangesAsync();

            return Results.NoContent();
        });
        // Delete Author With Id
        authorsGroup.MapDelete("/{id}", async (int id, AppDbContext db) =>
        {
            var author = await db.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
            if (author == null) return Results.NotFound("Author not found");

            if (author.Books.Any())
                return Results.BadRequest("Cannot delete author with existing books.");
            
            db.Authors.Remove(author);
            await db.SaveChangesAsync();
            
            return Results.NoContent();
        });
        // Get Author books with Id
        authorsGroup.MapGet("/{id}/books", async (int id, AppDbContext db) =>
        {
            var author = await db.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
            if (author == null) return Results.NotFound("Author not found");

            var books = author.Books.Select(b => new BookDto
            {
               Id = b.Id,
               Title = b.Title,
               AuthorName = author.Name,
               PublicationYear = b.PublicationYear,
            }).ToList();
            return Results.Ok(new
            {
                Author = author.Name,
                Books = books
            });
        });
        return group;
    }
}