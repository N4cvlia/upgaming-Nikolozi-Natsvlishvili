namespace Upgaming.BookCatalog.DTOs;

public class CreateBookForAuthorRequest
{
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
}