namespace Upgaming.BookCatalog.DTOs;

public class CreateAuthorRequest
{
    public string Name { get; set; }
    public List<CreateBookForAuthorRequest> Books { get; set; } = new();
}