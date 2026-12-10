using WhatsApp.Domain.Enums;

namespace WhatsApp.Domain.Entities;

public class Message
{
    public int Id { get; private set; }
    public int ConversationId { get; private set; }
    public string MessageId { get; private set; }
    public MessageDirection Direction { get; private set; }
    public string Content { get; private set; }
    public MessageStatus Status { get; private set; }
    public DateTime Timestamp { get; private set; }
    public int? SenderId { get; private set; }
    
    public virtual Conversation Conversation { get; private set; }
    public virtual User? Sender { get; private set; }

    private Message() { }

    public static Message CreateIncoming(int conversationId, string messageId, string content, DateTime timestamp)
    {
        if (conversationId <= 0)
            throw new ArgumentException("معرف المحادثة غير صالح", nameof(conversationId));

        if (string.IsNullOrWhiteSpace(messageId))
            throw new ArgumentException("معرف الرسالة مطلوب", nameof(messageId));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("محتوى الرسالة مطلوب", nameof(content));

        return new Message
        {
            ConversationId = conversationId,
            MessageId = messageId,
            Direction = MessageDirection.Incoming,
            Content = content,
            Status = MessageStatus.Delivered,
            Timestamp = timestamp
        };
    }

    public static Message CreateOutgoing(int conversationId, string content, int senderId)
    {
        if (conversationId <= 0)
            throw new ArgumentException("معرف المحادثة غير صالح", nameof(conversationId));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("محتوى الرسالة مطلوب", nameof(content));

        if (senderId <= 0)
            throw new ArgumentException("معرف المرسل غير صالح", nameof(senderId));

        return new Message
        {
            ConversationId = conversationId,
            MessageId = Guid.NewGuid().ToString(),
            Direction = MessageDirection.Outgoing,
            Content = content,
            Status = MessageStatus.Pending,
            Timestamp = DateTime.UtcNow,
            SenderId = senderId
        };
    }

    public void UpdateStatus(MessageStatus status)
    {
        if (Direction == MessageDirection.Incoming)
            throw new InvalidOperationException("لا يمكن تحديث حالة الرسائل الواردة");

        Status = status;
    }

    public void MarkAsSent()
    {
        UpdateStatus(MessageStatus.Sent);
    }

    public void MarkAsDelivered()
    {
        UpdateStatus(MessageStatus.Delivered);
    }

    public void MarkAsRead()
    {
        UpdateStatus(MessageStatus.Read);
    }

    public void MarkAsFailed()
    {
        UpdateStatus(MessageStatus.Failed);
    }
}
