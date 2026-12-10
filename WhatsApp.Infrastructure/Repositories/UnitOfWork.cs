using Microsoft.EntityFrameworkCore.Storage;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Interfaces;
using WhatsApp.Infrastructure.Data;

namespace WhatsApp.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly WhatsAppDbContext _context;
    private IDbContextTransaction? _transaction;

    public IRepository<User> Users { get; }
    public IRepository<Customer> Customers { get; }
    public IConversationRepository Conversations { get; }
    public IRepository<Message> Messages { get; }
    public IRepository<MessageTemplate> MessageTemplates { get; }

    public UnitOfWork(WhatsAppDbContext context)
    {
        _context = context;
        Users = new Repository<User>(context);
        Customers = new Repository<Customer>(context);
        Conversations = new ConversationRepository(context);
        Messages = new Repository<Message>(context);
        MessageTemplates = new Repository<MessageTemplate>(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
