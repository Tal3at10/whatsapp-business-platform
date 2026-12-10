using WhatsApp.Domain.Entities;

namespace WhatsApp.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Customer> Customers { get; }
    IConversationRepository Conversations { get; }
    IRepository<Message> Messages { get; }
    IRepository<MessageTemplate> MessageTemplates { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
