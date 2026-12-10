namespace WhatsApp.Domain.Entities;

public class MessageTemplate
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Content { get; private set; }
    public string Language { get; private set; }
    public bool IsApproved { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private MessageTemplate() { }

    public static MessageTemplate Create(string name, string content, string language)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("اسم القالب مطلوب", nameof(name));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("محتوى القالب مطلوب", nameof(content));

        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("لغة القالب مطلوبة", nameof(language));

        return new MessageTemplate
        {
            Name = name,
            Content = content,
            Language = language,
            IsApproved = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Approve()
    {
        IsApproved = true;
    }

    public void Reject()
    {
        IsApproved = false;
    }
}
