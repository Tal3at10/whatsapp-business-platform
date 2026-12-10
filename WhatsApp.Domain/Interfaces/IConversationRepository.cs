using WhatsApp.Domain.Entities;

namespace WhatsApp.Domain.Interfaces;

public interface IConversationRepository : IRepository<Conversation>
{
    Task<IEnumerable<Conversation>> GetAllWithDetailsAsync();
    Task<Conversation?> GetByIdWithDetailsAsync(int id);
}
