# WhatsApp.API

This is the presentation layer - RESTful API endpoints.

## Structure

- **Controllers/** - API controllers
- **Middleware/** - Custom middleware (logging, error handling)
- **Filters/** - Action filters and exception filters

## Dependencies

- WhatsApp.Application
- WhatsApp.Infrastructure
- Swagger/OpenAPI
- Serilog

## Principles

- Thin controllers
- Delegates to Application services
- Handles HTTP concerns only
- API versioning support
- Comprehensive error handling
