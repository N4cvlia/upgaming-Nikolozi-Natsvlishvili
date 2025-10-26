using Microsoft.EntityFrameworkCore;
using Uppgaming.BookCatalog.Models;

namespace Upgaming.BookCatalog.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Author>()
            .HasMany(a => a.Books)
            .WithOne(b => b.Author)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Robert C. Martin" },
            new Author { Id = 2, Name = "Jeffrey Richter" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Clean Code", AuthorId = 1, PublicationYear = 2008 },
            new Book { Id = 2, Title = "CLR via C#", AuthorId = 2, PublicationYear = 2012 },
            new Book { Id = 3, Title = "The Clean Coder", AuthorId = 1, PublicationYear = 2011 }
        );
    }
}