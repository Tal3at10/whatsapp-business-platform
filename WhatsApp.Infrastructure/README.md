# WhatsApp.Infrastructure

This layer handles data access and external service integration.

## Structure

- **Data/** - DbContext and database configuration
- **Repositories/** - Repository implementations
- **Migrations/** - Entity Framework migrations
- **Configurations/** - Entity configurations (Fluent API)

## Dependencies

- WhatsApp.Domain
- WhatsApp.Application
- Entity Framework Core
- Database Provider (SQL Server)

## Principles

- Implements repository interfaces from Domain
- Database configuration using Fluent API
- No business logic
- Handles persistence concerns
