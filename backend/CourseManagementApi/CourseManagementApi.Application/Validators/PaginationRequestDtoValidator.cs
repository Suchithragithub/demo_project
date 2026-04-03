using FluentValidation;
using CourseManagementApi.Application.DTOs.Common;

namespace CourseManagementApi.Application.Validators;

/// <summary>
/// Validator for PaginationRequestDto to ensure valid pagination parameters.
/// Enforces positive page numbers, reasonable page sizes, and optional search term constraints.
/// </summary>
public class PaginationRequestDtoValidator : AbstractValidator<PaginationRequestDto>
{
    private const int MinPageNumber = 1;
    private const int MinPageSize = 1;
    private const int MaxPageSize = 100;
    private const int MaxSearchTermLength = 200;

    public PaginationRequestDtoValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(MinPageNumber)
            .WithMessage($"Page number must be at least {MinPageNumber}.");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(MinPageSize)
            .WithMessage($"Page size must be at least {MinPageSize}.")
            .LessThanOrEqualTo(MaxPageSize)
            .WithMessage($"Page size cannot exceed {MaxPageSize} to prevent performance issues.");

        When(x => !string.IsNullOrWhiteSpace(x.SearchTerm), () =>
        {
            RuleFor(x => x.SearchTerm)
                .MaximumLength(MaxSearchTermLength)
                .WithMessage($"Search term cannot exceed {MaxSearchTermLength} characters.");
        });

        When(x => !string.IsNullOrWhiteSpace(x.SortBy), () =>
        {
            RuleFor(x => x.SortBy)
                .MaximumLength(50)
                .WithMessage("Sort field name cannot exceed 50 characters.")
                .Matches("^[a-zA-Z0-9_]+$")
                .WithMessage("Sort field name can only contain alphanumeric characters and underscores.");
        });

        When(x => !string.IsNullOrWhiteSpace(x.SortOrder), () =>
        {
            RuleFor(x => x.SortOrder)
                .Must(order => order.Equals("asc", StringComparison.OrdinalIgnoreCase) || 
                              order.Equals("desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Sort order must be either 'asc' or 'desc'.");
        });
    }
}
