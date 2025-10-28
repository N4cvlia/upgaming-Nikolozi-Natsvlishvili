using FluentValidation;
using Upgaming.BookCatalog.DTOs;

namespace Upgaming.BookCatalog.Validators;

public class CreateAuthorRequestValidator : AbstractValidator<CreateAuthorRequest>
{
    public CreateAuthorRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Author name is required.")
            .MaximumLength(50).WithMessage("Author name must not exceed 50 characters.");

        RuleForEach(x => x.Books).ChildRules(book =>
        {
            book.RuleFor(b => b.Title)
                .NotEmpty().WithMessage("Book title is required.")
                .MaximumLength(200).WithMessage("Book title must not exceed 200 characters.");

            book.RuleFor(b => b.PublicationYear)
                .InclusiveBetween(1900, DateTime.UtcNow.Year).WithMessage("Publication year must be valid");
        });
    }
}