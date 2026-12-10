using WhatsApp.Application.DTOs;

namespace WhatsApp.Application.Interfaces;

public interface IMessageService
{
    Task<MessageDto?> SendMessageAsync(int conversationId, SendMessageDto sendMessageDto, int senderId, bool isAdmin);
    Task<bool> UpdateMessageStatusAsync(int messageId, string status);
}
