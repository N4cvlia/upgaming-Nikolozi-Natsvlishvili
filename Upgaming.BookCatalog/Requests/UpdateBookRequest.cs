namespace Upgaming.BookCatalog.DTOs;

public class UpdateBookRequest
{
    public string Title { get; set; }
    public int AuthorId { get; set; }
    public int PublicationYear { get; set; }
}