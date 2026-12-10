using Microsoft.EntityFrameworkCore;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Interfaces;
using WhatsApp.Infrastructure.Data;

namespace WhatsApp.Infrastructure.Repositories;

public class ConversationRepository : Repository<Conversation>, IConversationRepository
{
    public ConversationRepository(WhatsAppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Conversation>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(c => c.Customer)
            .Include(c => c.AssignedAgent)
            .Include(c => c.Messages)
                .ThenInclude(m => m.Sender)
            .ToListAsync();
    }

    public async Task<Conversation?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Customer)
            .Include(c => c.AssignedAgent)
            .Include(c => c.Messages)
                .ThenInclude(m => m.Sender)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
