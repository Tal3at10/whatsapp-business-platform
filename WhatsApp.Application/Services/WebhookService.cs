using WhatsApp.Application.DTOs;
using WhatsApp.Application.Interfaces;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Interfaces;

namespace WhatsApp.Application.Services;

public class WebhookService : IWebhookService
{
    private readonly IUnitOfWork _unitOfWork;

    public WebhookService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ProcessIncomingMessageAsync(IncomingMessageDto messageDto)
    {
        try
        {
            var isDuplicate = await _unitOfWork.Messages.ExistsAsync(m => m.MessageId == messageDto.MessageId);
            if (isDuplicate)
                return false;

            var customer = await _unitOfWork.Customers.FindSingleAsync(c => c.PhoneNumber == messageDto.From);

            if (customer == null)
            {
                customer = Customer.Create(messageDto.From, $"عميل {messageDto.From}");
                await _unitOfWork.Customers.AddAsync(customer);
                await _unitOfWork.SaveChangesAsync();
            }

            var conversation = await _unitOfWork.Conversations.FindSingleAsync(c => 
                c.CustomerId == customer.Id && 
                c.Status != Domain.Enums.ConversationStatus.Closed);

            if (conversation == null)
            {
                conversation = Conversation.Create(customer.Id);
                await _unitOfWork.Conversations.AddAsync(conversation);
                await _unitOfWork.SaveChangesAsync();
            }

            var message = Message.CreateIncoming(
                conversation.Id,
                messageDto.MessageId,
                messageDto.Message,
                messageDto.Timestamp
            );

            await _unitOfWork.Messages.AddAsync(message);
            conversation.UpdateLastMessageTime(messageDto.Timestamp);
            _unitOfWork.Conversations.Update(conversation);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        catch
        {
            return false;
        }
    }
}
