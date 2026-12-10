using WhatsApp.Domain.Enums;

namespace WhatsApp.Application.DTOs;

public class MessageDto
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public string MessageId { get; set; } = string.Empty;
    public MessageDirection Direction { get; set; }
    public string Content { get; set; } = string.Empty;
    public MessageStatus Status { get; set; }
    public DateTime Timestamp { get; set; }
    public int? SenderId { get; set; }
    public string? SenderName { get; set; }
}
