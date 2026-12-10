using System.ComponentModel.DataAnnotations;

namespace WhatsApp.Application.DTOs;

public class IncomingMessageDto
{
    [Required(ErrorMessage = "معرف الرسالة مطلوب")]
    public string MessageId { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "رقم المرسل مطلوب")]
    public string From { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "الوقت مطلوب")]
    public DateTime Timestamp { get; set; }
    
    [Required(ErrorMessage = "نوع الرسالة مطلوب")]
    public string Type { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "محتوى الرسالة مطلوب")]
    public string Message { get; set; } = string.Empty;
}
