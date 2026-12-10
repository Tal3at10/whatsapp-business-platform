namespace WhatsApp.Application.DTOs;

public class SendMessageDto
{
    public string Content { get; set; } = string.Empty;
    public int? TemplateId { get; set; }
}
