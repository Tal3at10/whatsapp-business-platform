using System.Text.Json.Serialization;

namespace WhatsApp.Application.DTOs;

public class IncomingWebhookRequest
{
    [JsonPropertyName("message_id")]
    public string? MessageIdSnake { get; set; }

    [JsonPropertyName("messageId")]
    public string? MessageIdCamel { get; set; }

    public string? From { get; set; }

    public DateTime? Timestamp { get; set; }

    public string? Type { get; set; }

    public string? Message { get; set; }

    public IncomingMessageDto ToDto()
    {
        return new IncomingMessageDto
        {
            MessageId = MessageIdSnake ?? MessageIdCamel ?? string.Empty,
            From = From ?? string.Empty,
            Timestamp = Timestamp ?? default,
            Type = Type ?? string.Empty,
            Message = Message ?? string.Empty
        };
    }
}
