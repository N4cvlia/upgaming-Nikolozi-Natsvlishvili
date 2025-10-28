using FluentValidation;
using Upgaming.BookCatalog.DTOs;

namespace Upgaming.BookCatalog.Validators;

public class CreateBookRequestValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");
        
        RuleFor(b => b.AuthorId)
            .GreaterThan(0).WithMessage("AuthorId must be greater than zero");
        
        RuleFor(b => b.PublicationYear)
            .InclusiveBetween(1900, DateTime.Now.Year)
            .WithMessage("PublicationYear must be valid");
    }
}