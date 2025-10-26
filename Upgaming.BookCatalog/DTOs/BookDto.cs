namespace Uppgaming.BookCatalog.DTOs;

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string AuthorName { get; set; }
    public int PublicationYear { get; set; }
}