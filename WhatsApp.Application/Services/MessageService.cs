using WhatsApp.Application.DTOs;
using WhatsApp.Application.Interfaces;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Enums;
using WhatsApp.Domain.Interfaces;

namespace WhatsApp.Application.Services;

public class MessageService : IMessageService
{
    private readonly IUnitOfWork _unitOfWork;

    public MessageService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MessageDto?> SendMessageAsync(int conversationId, SendMessageDto sendMessageDto, int senderId, bool isAdmin)
    {
        var conversation = await _unitOfWork.Conversations.GetByIdAsync(conversationId);
        if (conversation == null)
            return null;

        if (!conversation.CanAgentAccess(senderId, isAdmin))
            return null;

        if (!conversation.IsWithin24Hours() && sendMessageDto.TemplateId == null)
        {
            throw new InvalidOperationException("انتهت نافذة الـ24 ساعة. يجب استخدام قالب معتمد.");
        }

        string messageContent = sendMessageDto.Content;

        if (sendMessageDto.TemplateId.HasValue)
        {
            var template = await _unitOfWork.MessageTemplates.GetByIdAsync(sendMessageDto.TemplateId.Value);
            if (template == null || !template.IsApproved)
            {
                throw new InvalidOperationException("القالب غير موجود أو غير معتمد.");
            }
            messageContent = template.Content;
        }

        var message = Message.CreateOutgoing(conversationId, messageContent, senderId);
        await _unitOfWork.Messages.AddAsync(message);

        conversation.UpdateLastMessageTime(message.Timestamp);
        _unitOfWork.Conversations.Update(conversation);

        await _unitOfWork.SaveChangesAsync();

        await Task.Delay(500);
        message.MarkAsSent();
        await _unitOfWork.SaveChangesAsync();

        await Task.Delay(500);
        message.MarkAsDelivered();
        await _unitOfWork.SaveChangesAsync();

        var sender = await _unitOfWork.Users.GetByIdAsync(senderId);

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
            SenderName = sender?.Name
        };
    }

    public async Task<bool> UpdateMessageStatusAsync(int messageId, string status)
    {
        var message = await _unitOfWork.Messages.GetByIdAsync(messageId);
        if (message == null)
            return false;

        if (Enum.TryParse<MessageStatus>(status, true, out var messageStatus))
        {
            message.UpdateStatus(messageStatus);
            _unitOfWork.Messages.Update(message);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        return false;
    }
}
