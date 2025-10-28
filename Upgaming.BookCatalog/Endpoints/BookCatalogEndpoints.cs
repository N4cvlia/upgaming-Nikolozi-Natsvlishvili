using System.Text.RegularExpressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Upgaming.BookCatalog.Data;
using Upgaming.BookCatalog.DTOs;
using Upgaming.BookCatalog.Models;
using Upgaming.BookCatalog.DTOs;
using Upgaming.BookCatalog.Validators;

namespace Upgaming.BookCatalog.Endpoints;

public static class BookCatalogEndpoints
{
    public static RouteGroupBuilder MapBookCatalogEndpoints(this RouteGroupBuilder group)
    {
        var booksGroup = group.MapGroup("/").WithTags("Books");
        
        // Get All Books
        booksGroup.MapGet("/", async (AppDbContext db) =>
        {
            var books = await db.Books
                .Include(b => b.Author)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    AuthorName = b.Author.Name,
                    PublicationYear = b.PublicationYear,
                })
                .ToListAsync();
            return Results.Ok(books);
        });
        
        // Add a Book
        
        booksGroup.MapPost("/", async (AppDbContext db, CreateBookRequest request, IServiceProvider services) =>
        {
            var validator = services.GetRequiredService<IValidator<CreateBookRequest>>();
            
            var validationResult = await validator.ValidateAsync(request);
            if(!validationResult.IsValid)
                return Results.BadRequest(validationResult.Errors);
            
            var authorExists = await db.Authors.FindAsync(request.AuthorId);
            if (authorExists == null)
                return Results.BadRequest("Author not found.");

            var book = new Book()
            {
                Title = request.Title,
                AuthorId = request.AuthorId,
                PublicationYear = request.PublicationYear,

            };
            db.Books.Add(book);
            await db.SaveChangesAsync();

            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                AuthorName = authorExists.Name,
                PublicationYear = book.PublicationYear,
            };
    
            return Results.Created($"/api/books/{book.Id}", bookDto);
        });

        // Edit a Book with Id
        booksGroup.MapPut("/{id}", async (int id, AppDbContext db, UpdateBookRequest updated) =>
        {
            var book = await db.Books.FindAsync(id);
            if (book == null) return Results.NotFound();

            book.Title = updated.Title;
            book.PublicationYear = updated.PublicationYear;
            book.AuthorId = updated.AuthorId;
    
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        // Delete a book with Id
        booksGroup.MapDelete("/{id}", async (int id, AppDbContext db) =>
        {
            var book = await db.Books.FindAsync(id);
            if (book == null) return Results.NotFound();
            db.Books.Remove(book);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
        return group;
    }
}