using WhatsApp.Domain.Enums;

namespace WhatsApp.Domain.Entities;

public class Conversation
{
    public int Id { get; private set; }
    public int CustomerId { get; private set; }
    public int? AssignedAgentId { get; private set; }
    public ConversationStatus Status { get; private set; }
    public DateTime? LastMessageAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public virtual Customer Customer { get; private set; }
    public virtual User? AssignedAgent { get; private set; }
    public virtual ICollection<Message> Messages { get; private set; }

    private Conversation() 
    {
        Messages = new List<Message>();
    }

    public static Conversation Create(int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentException("معرف العميل غير صالح", nameof(customerId));

        return new Conversation
        {
            CustomerId = customerId,
            Status = ConversationStatus.Open,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AssignTo(int agentId)
    {
        if (agentId <= 0)
            throw new ArgumentException("معرف الموظف غير صالح", nameof(agentId));

        AssignedAgentId = agentId;
        
        if (Status == ConversationStatus.Open)
            Status = ConversationStatus.InProgress;
    }

    public void Unassign()
    {
        AssignedAgentId = null;
        Status = ConversationStatus.Open;
    }

    public void UpdateStatus(ConversationStatus status)
    {
        Status = status;
    }

    public void UpdateLastMessageTime(DateTime timestamp)
    {
        LastMessageAt = timestamp;
    }

    public bool CanAgentAccess(int userId, bool isAdmin)
    {
        if (isAdmin)
            return true;

        return AssignedAgentId.HasValue && AssignedAgentId.Value == userId;
    }

    public bool IsWithin24Hours()
    {
        if (!LastMessageAt.HasValue)
            return false;

        var hoursSinceLastMessage = (DateTime.UtcNow - LastMessageAt.Value).TotalHours;
        return hoursSinceLastMessage <= 24;
    }

    public void AddMessage(Message message)
    {
        Messages.Add(message);
        UpdateLastMessageTime(message.Timestamp);
    }
}
