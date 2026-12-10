# WhatsApp.Application

This layer contains business logic, use cases, and application services.

## Structure

- **Services/** - Application services implementing use cases
- **DTOs/** - Data Transfer Objects for API communication
- **Interfaces/** - Service contracts
- **Mappings/** - AutoMapper profiles
- **Validators/** - FluentValidation validators for DTOs

## Dependencies

- WhatsApp.Domain
- AutoMapper
- FluentValidation
- MediatR

## Principles

- Orchestrates domain logic
- No direct database access
- Uses repository interfaces from Domain
- DTOs for data transfer
- Validation at application boundary
