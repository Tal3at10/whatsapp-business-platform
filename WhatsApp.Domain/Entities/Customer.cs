namespace WhatsApp.Domain.Entities;

public class Customer
{
    public int Id { get; private set; }
    public string PhoneNumber { get; private set; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public virtual ICollection<Conversation> Conversations { get; private set; }

    private Customer() 
    {
        Conversations = new List<Conversation>();
    }

    public static Customer Create(string phoneNumber, string name)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("رقم الهاتف مطلوب", nameof(phoneNumber));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("الاسم مطلوب", nameof(name));

        return new Customer
        {
            PhoneNumber = phoneNumber,
            Name = name,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("الاسم مطلوب", nameof(name));

        Name = name;
    }
}
