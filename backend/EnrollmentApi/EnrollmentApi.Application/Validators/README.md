# FluentValidation Validators

This directory contains FluentValidation validator classes for the EnrollmentApi microservice.

## Overview

Currently, no RequestDTO classes have been defined for this microservice. Validators will be generated once DTOs are created for:

- Course enrollment operations
- Enrollment history queries
- Availability checking
- Print/report generation

## Business Rules Enforced

The following business rules should be incorporated into validators when DTOs are defined:

1. **Dependency Validation**: Before deletion operations, verify no dependent records exist
2. **API Response Format**: All list/read operations return DTO/entity JSON collections
3. **Report Generation**: Print/report logic returns structured DTO JSON
4. **Enrollment Constraints**: 
   - Prevent duplicate enrollments
   - Enforce seat capacity limits
   - Validate academic context (session, department, level, semester)

## Expected Validators

Based on the microservice scope, the following validators are anticipated:

- `EnrollCourseRequestValidator` - Validates course enrollment requests
- `EnrollmentHistoryQueryValidator` - Validates enrollment history query parameters
- `CheckAvailabilityRequestValidator` - Validates seat availability check requests
- `PrintEnrollmentRequestValidator` - Validates print/report generation requests
- `DeleteEnrollmentRequestValidator` - Validates enrollment deletion with dependency checks

## Usage

Validators will be registered in the DI container and automatically invoked by MediatR pipeline behaviors or controller action filters.

```csharp
services.AddValidatorsFromAssemblyContaining<EnrollCourseRequestValidator>();
```
