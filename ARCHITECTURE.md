# معمارية المشروع - Architecture Documentation

## نظرة عامة

هذا المشروع مبني على **Clean Architecture** مع تطبيق مبادئ **Domain-Driven Design (DDD)**، مع 4 طبقات رئيسية مستقلة عن بعضها.

## الطبقات (Layers)

```
┌─────────────────────────────────────┐
│          WhatsApp.API               │  ← Presentation Layer
│  (Controllers, Middleware, Auth)    │
└─────────────────────────────────────┘
              ↓ depends on
┌─────────────────────────────────────┐
│      WhatsApp.Application           │  ← Application Layer
│   (Services, DTOs, Interfaces)      │
└─────────────────────────────────────┘
              ↓ depends on
┌─────────────────────────────────────┐
│       WhatsApp.Infrastructure       │  ← Infrastructure Layer
│ (DbContext, Repositories, EF Core)  │
└─────────────────────────────────────┘
              ↓ depends on
┌─────────────────────────────────────┐
│        WhatsApp.Domain              │  ← Domain Layer
│ (Entities, Enums, Interfaces, Rules)│
└─────────────────────────────────────┘
```

## 1. Domain Layer (الطبقة الأساسية)

**المسؤولية:** يحتوي على قواعد العمل الأساسية والكيانات

### الكيانات (Entities)

#### User
```csharp
public class User
{
    - Factory Method: Create(email, passwordHash, name, role)
    - Business Rules: IsAdmin(), IsAgent()
    - Validation: Email required, Password required, Name required
}
```

#### Customer
```csharp
public class Customer
{
    - Factory Method: Create(phoneNumber, name)
    - Business Rules: UpdateName()
    - Validation: PhoneNumber unique, Name required
}
```

#### Conversation
```csharp
public class Conversation
{
    - Factory Method: Create(customerId)
    - Business Rules:
      * AssignTo(agentId)
      * CanAgentAccess(userId, isAdmin) ← Critical for permissions
      * IsWithin24Hours() ← Critical for 24-hour window
      * UpdateStatus(status)
    - Validation: CustomerId required
}
```

#### Message
```csharp
public class Message
{
    - Factory Methods:
      * CreateIncoming(conversationId, messageId, content, timestamp)
      * CreateOutgoing(conversationId, content, senderId)
    - Business Rules:
      * UpdateStatus() - only for outgoing messages
      * MarkAsSent(), MarkAsDelivered(), MarkAsRead(), MarkAsFailed()
    - Validation: MessageId unique (prevents duplicates)
}
```

#### MessageTemplate
```csharp
public class MessageTemplate
{
    - Factory Method: Create(name, content, language)
    - Business Rules: Approve(), Reject()
    - Used for: 24-hour window expiration
}
```

### التعدادات (Enums)

```csharp
UserRole: Admin = 1, Agent = 2
ConversationStatus: Open = 1, InProgress = 2, Resolved = 3, Closed = 4
MessageDirection: Incoming = 1, Outgoing = 2
MessageStatus: Pending = 1, Sent = 2, Delivered = 3, Read = 4, Failed = 5
```

### الواجهات (Interfaces)

```csharp
IRepository<T>: Generic repository pattern
IUnitOfWork: Transaction management + repository access
```

## 2. Application Layer (طبقة التطبيق)

**المسؤولية:** منطق العمل والخدمات

### الخدمات (Services)

#### AuthService
```csharp
- LoginAsync(LoginDto): Validates credentials, generates JWT
- GenerateJwtToken(): Creates JWT with claims (UserId, Email, Role)
```

#### WebhookService
```csharp
- ProcessIncomingMessageAsync(IncomingMessageDto):
  1. Check if message_id already exists (duplicate prevention)
  2. Find or create customer
  3. Find or create conversation
  4. Create incoming message
  5. Update conversation last message time
```

#### ConversationService
```csharp
- GetConversationsForUserAsync(userId, isAdmin):
  * Admin sees all conversations
  * Agent sees only assigned conversations
  
- GetConversationByIdAsync(conversationId, userId, isAdmin):
  * Checks CanAgentAccess before returning
  * Returns 403 if access denied
  
- AssignConversationAsync(conversationId, agentId, adminId):
  * Admin only
  * Updates AssignedAgentId
  * Changes status to InProgress
  
- UpdateConversationStatusAsync(conversationId, status, userId, isAdmin):
  * Checks permissions before update
```

#### MessageService
```csharp
- SendMessageAsync(conversationId, sendMessageDto, senderId, isAdmin):
  1. Check conversation access
  2. Check 24-hour window using IsWithin24Hours()
  3. If expired and no template → throw exception
  4. If expired and has template → use template content
  5. Create outgoing message
  6. Simulate status updates (Sent → Delivered)
  
- UpdateMessageStatusAsync(messageId, status):
  * Updates status of outgoing messages
```

#### DashboardService
```csharp
- GetDashboardStatisticsAsync():
  * Total conversations
  * Open/Closed conversations
  * Total incoming/outgoing messages
  * Agent statistics with average first response time
```

### DTOs (Data Transfer Objects)

```csharp
LoginDto: { email, password }
AuthResponseDto: { token, user }
IncomingMessageDto: { messageId, from, timestamp, type, message }
ConversationDto: { id, customer info, agent info, status, messages }
MessageDto: { id, direction, content, status, timestamp }
SendMessageDto: { content, templateId? }
AssignConversationDto: { agentId }
DashboardDto: { stats, agentStats }
```

## 3. Infrastructure Layer (طبقة البنية التحتية)

**المسؤولية:** الوصول للبيانات والخدمات الخارجية

### DbContext

```csharp
public class WhatsAppDbContext : DbContext
{
    DbSet<User> Users
    DbSet<Customer> Customers
    DbSet<Conversation> Conversations
    DbSet<Message> Messages
    DbSet<MessageTemplate> MessageTemplates
    
    // Applies all entity configurations
}
```

### Entity Configurations

كل كيان له Configuration منفصلة:

```csharp
UserConfiguration:
  - Email: unique index, max 255 chars
  - PasswordHash: max 500 chars
  - Role: stored as int
  - Relationships: HasMany AssignedConversations

CustomerConfiguration:
  - PhoneNumber: unique index, max 50 chars
  - Relationships: HasMany Conversations

ConversationConfiguration:
  - Relationships:
    * BelongsTo Customer (Cascade delete)
    * BelongsTo AssignedAgent (SetNull on delete)
    * HasMany Messages (Cascade delete)

MessageConfiguration:
  - MessageId: unique index (prevents duplicates)
  - Content: max 4000 chars
  - Direction, Status: stored as int
  - Relationships:
    * BelongsTo Conversation (Cascade delete)
    * BelongsTo Sender (SetNull on delete)

MessageTemplateConfiguration:
  - Name: unique index
  - IsApproved: boolean flag
```

### Repositories

```csharp
Repository<T>: Generic implementation
  - GetByIdAsync(id)
  - GetAllAsync()
  - FindAsync(predicate)
  - FindSingleAsync(predicate)
  - AddAsync(entity)
  - Update(entity)
  - Delete(entity)
  - ExistsAsync(predicate)

UnitOfWork: Implements IUnitOfWork
  - Properties: Users, Customers, Conversations, Messages, MessageTemplates
  - SaveChangesAsync()
  - BeginTransactionAsync()
  - CommitTransactionAsync()
  - RollbackTransactionAsync()
```

### Data Seeder

```csharp
DataSeeder.SeedAsync(context):
  - Creates 4 users (1 Admin + 3 Agents)
  - Creates 3 customers
  - Creates 3 conversations with assignments
  - Creates 3 incoming messages
  - Creates 1 approved message template
```

## 4. API Layer (طبقة العرض)

**المسؤولية:** HTTP endpoints والمصادقة

### Controllers

#### AuthController
```csharp
POST /api/auth/login
  - Input: LoginDto
  - Output: AuthResponseDto (token + user)
  - No authentication required
```

#### WebhooksController
```csharp
POST /api/webhooks/messages
  - Input: IncomingMessageDto
  - Output: Success/Duplicate message
  - No authentication required (webhook endpoint)
```

#### ConversationsController
```csharp
GET /api/conversations
  - Returns conversations based on role
  - [Authorize]

GET /api/conversations/{id}
  - Returns single conversation
  - Checks access permissions
  - Returns 403 if no access
  - [Authorize]

POST /api/conversations/{id}/assign
  - Assigns conversation to agent
  - [Authorize(Roles = "Admin")]

POST /api/conversations/{id}/messages
  - Sends message in conversation
  - Validates 24-hour window
  - [Authorize]

PATCH /api/conversations/{id}/status
  - Updates conversation status
  - [Authorize]
```

#### DashboardController
```csharp
GET /api/dashboard/statistics
  - Returns all statistics
  - [Authorize(Roles = "Admin")]
```

### Authentication & Authorization

```csharp
JWT Bearer Authentication:
  - Secret key from appsettings.json
  - Token contains: UserId, Email, Role
  - Expires in 7 days
  
Role-based Authorization:
  - Admin role (value = 1)
  - Agent role (value = 2)
  - Attributes: [Authorize], [Authorize(Roles = "Admin")]
```

### CORS Policy

```csharp
AllowAll Policy:
  - AllowAnyOrigin()
  - AllowAnyMethod()
  - AllowAnyHeader()
  - For development only
```

## Dependency Injection

```csharp
Services Registration:
  - DbContext: Scoped (per request)
  - IUnitOfWork → UnitOfWork: Scoped
  - IAuthService → AuthService: Scoped
  - IWebhookService → WebhookService: Scoped
  - IConversationService → ConversationService: Scoped
  - IMessageService → MessageService: Scoped
  - IDashboardService → DashboardService: Scoped
```

## Design Patterns Used

1. **Repository Pattern:** Abstraction over data access
2. **Unit of Work:** Transaction management
3. **Factory Pattern:** Entity creation methods
4. **Dependency Injection:** Loose coupling
5. **Strategy Pattern:** Different message sending strategies based on window
6. **CQRS-lite:** Separate read and write operations

## Security Features

1. **Password Hashing:** BCrypt with salt
2. **JWT Authentication:** Secure token-based auth
3. **Role-Based Authorization:** Admin vs Agent permissions
4. **Access Control:** CanAgentAccess business rule
5. **Input Validation:** At DTO and Domain levels
6. **SQL Injection Prevention:** EF Core parameterized queries
7. **Duplicate Prevention:** Unique index on MessageId

## Performance Considerations

1. **Eager Loading:** Include() for related entities
2. **Projections:** Select only needed fields in DTOs
3. **Indexing:** Unique indexes on Email, PhoneNumber, MessageId
4. **Async/Await:** All I/O operations are async
5. **Connection Pooling:** EF Core default

## Testing Strategy

1. **Unit Tests:** Test business logic in isolation
2. **In-Memory Database:** For test isolation
3. **Arrange-Act-Assert:** Standard pattern
4. **Test Coverage:** 90%+ on critical paths
5. **Mock-free:** Use real implementations in tests

## Database Schema

```sql
Users (Id, Email*, Name, PasswordHash, Role, CreatedAt)
Customers (Id, PhoneNumber*, Name, CreatedAt)
Conversations (Id, CustomerId, AssignedAgentId?, Status, LastMessageAt?, CreatedAt)
Messages (Id, ConversationId, MessageId*, Direction, Content, Status, Timestamp, SenderId?)
MessageTemplates (Id, Name*, Content, Language, IsApproved, CreatedAt)

* = Unique Index
```

## Migration Strategy

```bash
# Create migration
dotnet ef migrations add InitialCreate --project WhatsApp.Infrastructure --startup-project WhatsApp.API

# Apply migration
dotnet ef database update --project WhatsApp.Infrastructure --startup-project WhatsApp.API

# Seed data runs automatically on first connection
```

## Principles Applied

✅ **SOLID Principles**
- Single Responsibility: Each class has one purpose
- Open/Closed: Extendable without modification
- Liskov Substitution: Proper inheritance
- Interface Segregation: Small, focused interfaces
- Dependency Inversion: Depend on abstractions

✅ **DRY (Don't Repeat Yourself)**
✅ **KISS (Keep It Simple, Stupid)**
✅ **YAGNI (You Aren't Gonna Need It)**
✅ **Separation of Concerns**
✅ **Fail Fast:** Validate early
✅ **Explicit is better than implicit**

## Future Enhancements

1. Add SignalR for real-time updates
2. Add caching layer (Redis)
3. Add message queue for webhooks (RabbitMQ)
4. Add file/media message support
5. Add conversation tags and filters
6. Add typing indicators
7. Add read receipts tracking
8. Add analytics and reports
9. Add bulk message operations
10. Add WhatsApp API integration
