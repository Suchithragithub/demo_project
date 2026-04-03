# FluentValidation Validators

This directory contains FluentValidation validator classes for the AcademicReferenceApi microservice.

## Overview

The AcademicReferenceApi microservice manages academic metadata including:
- Sessions (academic years)
- Departments (academic divisions)
- Levels (year/grade classifications)
- Semesters (term periods)

## Current Status

No RequestDTO validators are currently defined for this microservice. This is because:

1. **Read-Only Operations**: The business rules indicate this microservice primarily exposes list/read API behavior that returns DTO/entity JSON collections.

2. **Simple Reference Data**: The tables (session, department, level, semester) contain simple reference data that may not require complex validation beyond basic database constraints.

3. **Deletion Rules**: The main business logic involves checking for dependent records before deletion, which is handled at the service/repository layer rather than through DTO validation.

## Future Considerations

When RequestDTOs are defined for this microservice (e.g., CreateSessionRequest, UpdateDepartmentRequest), validators should be added following these patterns:

### Example Session Validator
```csharp
using FluentValidation;
using AcademicReferenceApi.Application.DTOs.Requests;

namespace AcademicReferenceApi.Application.Validators;

/// <summary>
/// Validator for CreateSessionRequest DTO
/// Ensures session data meets business requirements
/// </summary>
public class CreateSessionRequestValidator : AbstractValidator<CreateSessionRequest>
{
    public CreateSessionRequestValidator()
    {
        RuleFor(x => x.SessionName)
            .NotEmpty()
            .WithMessage("Session name is required.")
            .MaximumLength(100)
            .WithMessage("Session name cannot exceed 100 characters.")
            .Matches(@"^\d{4}/\d{4}$")
            .WithMessage("Session name must be in format YYYY/YYYY (e.g., 2023/2024).");

        RuleFor(x => x.StartYear)
            .GreaterThan(2000)
            .WithMessage("Start year must be greater than 2000.")
            .LessThanOrEqualTo(x => x.EndYear)
            .WithMessage("Start year must be less than or equal to end year.");

        RuleFor(x => x.EndYear)
            .GreaterThan(2000)
            .WithMessage("End year must be greater than 2000.")
            .Must((dto, endYear) => endYear == dto.StartYear + 1)
            .WithMessage("End year must be exactly one year after start year.");
    }
}
```

### Example Department Validator
```csharp
using FluentValidation;
using AcademicReferenceApi.Application.DTOs.Requests;

namespace AcademicReferenceApi.Application.Validators;

/// <summary>
/// Validator for CreateDepartmentRequest DTO
/// Ensures department data meets business requirements
/// </summary>
public class CreateDepartmentRequestValidator : AbstractValidator<CreateDepartmentRequest>
{
    public CreateDepartmentRequestValidator()
    {
        RuleFor(x => x.DepartmentName)
            .NotEmpty()
            .WithMessage("Department name is required.")
            .MaximumLength(200)
            .WithMessage("Department name cannot exceed 200 characters.");

        RuleFor(x => x.DepartmentCode)
            .NotEmpty()
            .WithMessage("Department code is required.")
            .MaximumLength(10)
            .WithMessage("Department code cannot exceed 10 characters.")
            .Matches(@"^[A-Z]{2,10}$")
            .WithMessage("Department code must contain only uppercase letters (2-10 characters).");
    }
}
```

### Example Level Validator
```csharp
using FluentValidation;
using AcademicReferenceApi.Application.DTOs.Requests;

namespace AcademicReferenceApi.Application.Validators;

/// <summary>
/// Validator for CreateLevelRequest DTO
/// Ensures level data meets business requirements
/// </summary>
public class CreateLevelRequestValidator : AbstractValidator<CreateLevelRequest>
{
    public CreateLevelRequestValidator()
    {
        RuleFor(x => x.LevelName)
            .NotEmpty()
            .WithMessage("Level name is required.")
            .MaximumLength(50)
            .WithMessage("Level name cannot exceed 50 characters.");

        RuleFor(x => x.LevelNumber)
            .GreaterThan(0)
            .WithMessage("Level number must be greater than 0.")
            .LessThanOrEqualTo(10)
            .WithMessage("Level number cannot exceed 10.");
    }
}
```

### Example Semester Validator
```csharp
using FluentValidation;
using AcademicReferenceApi.Application.DTOs.Requests;

namespace AcademicReferenceApi.Application.Validators;

/// <summary>
/// Validator for CreateSemesterRequest DTO
/// Ensures semester data meets business requirements
/// </summary>
public class CreateSemesterRequestValidator : AbstractValidator<CreateSemesterRequest>
{
    public CreateSemesterRequestValidator()
    {
        RuleFor(x => x.SemesterName)
            .NotEmpty()
            .WithMessage("Semester name is required.")
            .MaximumLength(50)
            .WithMessage("Semester name cannot exceed 50 characters.")
            .Must(name => new[] { "First", "Second", "Summer" }.Contains(name))
            .WithMessage("Semester name must be 'First', 'Second', or 'Summer'.");

        RuleFor(x => x.SemesterNumber)
            .GreaterThan(0)
            .WithMessage("Semester number must be greater than 0.")
            .LessThanOrEqualTo(3)
            .WithMessage("Semester number cannot exceed 3.");
    }
}
```

## Validation Patterns

When implementing validators for this microservice, follow these patterns:

1. **Reference Data Uniqueness**: Validate that codes/names are unique (may require async validation with repository)
2. **Format Validation**: Use regex patterns for structured data (e.g., session years, department codes)
3. **Range Validation**: Ensure numeric values fall within acceptable ranges
4. **Required Fields**: All reference data should have required names/identifiers
5. **Length Constraints**: Enforce maximum lengths based on database schema
6. **Business Logic**: Validate relationships (e.g., session year continuity)

## Integration

Validators should be registered in the DI container:

```csharp
services.AddValidatorsFromAssemblyContaining<CreateSessionRequestValidator>();
```

And used in controllers/endpoints:

```csharp
public class SessionController : ControllerBase
{
    private readonly IValidator<CreateSessionRequest> _validator;

    public SessionController(IValidator<CreateSessionRequest> validator)
    {
        _validator = validator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSession([FromBody] CreateSessionRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        // Process request...
    }
}
```
