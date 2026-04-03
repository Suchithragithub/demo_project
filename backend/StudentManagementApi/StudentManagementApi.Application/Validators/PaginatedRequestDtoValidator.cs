using FluentValidation;
using StudentManagementApi.Application.DTOs.Common;

namespace StudentManagementApi.Application.Validators;

/// <summary>
/// Validator for PaginatedRequestDto to ensure valid pagination parameters.
/// Enforces positive page numbers, reasonable page sizes, and optional search term constraints.
/// </summary>
public class PaginatedRequestDtoValidator : AbstractValidator<PaginatedRequestDto>
{
    public PaginatedRequestDtoValidator()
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
            .MaximumLength(50)
            .WithMessage("Sort field name cannot exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy));

        RuleFor(x => x.SortDirection)
            .Must(direction => string.IsNullOrWhiteSpace(direction) || 
                              direction.Equals("asc", StringComparison.OrdinalIgnoreCase) || 
                              direction.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be either 'asc' or 'desc'.")
            .When(x => !string.IsNullOrWhiteSpace(x.SortDirection));
    }
}
