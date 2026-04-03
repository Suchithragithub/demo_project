using FluentValidation;
using AdminApi.Application.DTOs.Common;

namespace AdminApi.Application.Validators;

/// <summary>
/// Validator for PaginationRequestDto to ensure valid pagination parameters.
/// Enforces positive page numbers, reasonable page sizes, and optional search term constraints.
/// </summary>
public class PaginationRequestDtoValidator : AbstractValidator<PaginationRequestDto>
{
    public PaginationRequestDtoValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("Page size must be greater than 0.")
            .LessThanOrEqualTo(100)
            .WithMessage("Page size cannot exceed 100 records per page.");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(200)
            .WithMessage("Search term cannot exceed 200 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.SearchTerm));

        RuleFor(x => x.SortBy)
            .MaximumLength(100)
            .WithMessage("Sort by field name cannot exceed 100 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy));

        RuleFor(x => x.SortDirection)
            .Must(direction => string.IsNullOrWhiteSpace(direction) || 
                              direction.Equals("asc", StringComparison.OrdinalIgnoreCase) || 
                              direction.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be either 'asc' or 'desc'.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortDirection));
    }
}
