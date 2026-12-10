using WhatsApp.Application.DTOs;
using WhatsApp.Application.Interfaces;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Enums;
using WhatsApp.Domain.Interfaces;

namespace WhatsApp.Application.Services;

public class ConversationService : IConversationService
{
    private readonly IUnitOfWork _unitOfWork;

    public ConversationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ConversationDto>> GetConversationsForUserAsync(int userId, bool isAdmin)
    {
        var allConversations = await _unitOfWork.Conversations.GetAllWithDetailsAsync();
        
        var conversations = isAdmin 
            ? allConversations 
            : allConversations.Where(c => c.AssignedAgentId == userId);

        return conversations
            .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
            .Select(c => MapConversation(c))
            .ToList();
    }

    public async Task<ConversationDto?> GetConversationByIdAsync(int conversationId, int userId, bool isAdmin)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdWithDetailsAsync(conversationId);

        if (conversation == null)
            return null;

        if (!conversation.CanAgentAccess(userId, isAdmin))
            return null;

        return MapConversation(conversation);
    }

    public async Task<bool> AssignConversationAsync(int conversationId, int agentId, int adminId)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            return false;

        var agent = await _unitOfWork.Users.GetByIdAsync(agentId);
        if (agent == null || agent.Role != UserRole.Agent)
            return false;

        conversation.AssignTo(agentId);
        _unitOfWork.Conversations.Update(conversation);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateConversationStatusAsync(int conversationId, ConversationStatus status, int userId, bool isAdmin)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            return false;

        if (!conversation.CanAgentAccess(userId, isAdmin))
            return false;

        conversation.UpdateStatus(status);
        _unitOfWork.Conversations.Update(conversation);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static ConversationDto MapConversation(Conversation conversation)
    {
        return new ConversationDto
        {
            Id = conversation.Id,
            CustomerId = conversation.CustomerId,
            CustomerName = conversation.Customer?.Name ?? "Unknown",
            CustomerPhone = conversation.Customer?.PhoneNumber ?? "N/A",
            AssignedAgentId = conversation.AssignedAgentId,
            AssignedAgentName = conversation.AssignedAgent?.Name,
            Status = conversation.Status,
            LastMessageAt = conversation.LastMessageAt,
            CreatedAt = conversation.CreatedAt,
            Messages = conversation.Messages?
                .OrderBy(m => m.Timestamp)
                .Select(MapMessage)
                .ToList() ?? new List<MessageDto>()
        };
    }

    private static MessageDto MapMessage(Message message)
    {
        return new MessageDto
        {
            Id = message.Id,
            ConversationId = message.ConversationId,
            MessageId = message.MessageId,
            Direction = message.Direction,
            Content = message.Content,
            Status = message.Status,
            Timestamp = message.Timestamp,
            SenderId = message.SenderId,
            SenderName = message.Sender?.Name
        };
    }
}
