# WhatsApp.Domain

This layer contains the core business entities and rules. It has no dependencies on other layers.

## Structure

- **Entities/** - Domain entities with business logic
- **Enums/** - Enumeration types
- **Interfaces/** - Repository and service contracts
- **ValueObjects/** - Immutable value objects
- **Events/** - Domain events for event-driven architecture

## Principles

- No dependencies on external frameworks
- Pure business logic only
- Entities are rich domain models
- Value objects are immutable
- Domain events for cross-aggregate communication
