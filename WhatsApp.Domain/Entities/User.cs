using WhatsApp.Domain.Enums;

namespace WhatsApp.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string Name { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public virtual ICollection<Conversation> AssignedConversations { get; private set; }

    private User() 
    {
        AssignedConversations = new List<Conversation>();
    }

    public static User Create(string email, string passwordHash, string name, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("البريد الإلكتروني مطلوب", nameof(email));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("كلمة المرور مطلوبة", nameof(passwordHash));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("الاسم مطلوب", nameof(name));

        return new User
        {
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash,
            Name = name,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool IsAdmin() => Role == UserRole.Admin;
    
    public bool IsAgent() => Role == UserRole.Agent;

    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("كلمة المرور مطلوبة", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
    }
}
