using WhatsApp.Application.DTOs;

namespace WhatsApp.Application.Interfaces;

public interface IWebhookService
{
    Task<bool> ProcessIncomingMessageAsync(IncomingMessageDto messageDto);
}
