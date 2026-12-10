using WhatsApp.Application.DTOs;
using WhatsApp.Domain.Enums;

namespace WhatsApp.Application.Interfaces;

public interface IConversationService
{
    Task<IEnumerable<ConversationDto>> GetConversationsForUserAsync(int userId, bool isAdmin);
    Task<ConversationDto?> GetConversationByIdAsync(int conversationId, int userId, bool isAdmin);
    Task<bool> AssignConversationAsync(int conversationId, int agentId, int adminId);
    Task<bool> UpdateConversationStatusAsync(int conversationId, ConversationStatus status, int userId, bool isAdmin);
}
