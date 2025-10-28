namespace Upgaming.BookCatalog.DTOs;

public class CreateBookDto
{
    public string Title { get; set; } = null!;
    public int AuthorId { get; set; }
    public int PublicationYear { get; set; }
}