using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Enums;

namespace WhatsApp.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(WhatsAppDbContext context)
    {
        if (context.Users.Any())
            return;

        var users = new[]
        {
            User.Create("admin@syralamal.com", BCrypt.Net.BCrypt.HashPassword("admin123"), "المدير", UserRole.Admin),
            User.Create("ahmad@syralamal.com", BCrypt.Net.BCrypt.HashPassword("ahmad123"), "أحمد", UserRole.Agent),
            User.Create("khaled@syralamal.com", BCrypt.Net.BCrypt.HashPassword("khaled123"), "خالد", UserRole.Agent),
            User.Create("shahd@syralamal.com", BCrypt.Net.BCrypt.HashPassword("shahd123"), "شهد", UserRole.Agent)
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        var customer1 = Customer.Create("966500000001", "فيصل العتيبي");
        var customer2 = Customer.Create("966500000002", "نورة المطيري");
        var customer3 = Customer.Create("966500000003", "سعود الشمري");

        await context.Customers.AddRangeAsync(customer1, customer2, customer3);
        await context.SaveChangesAsync();

        var conversation1 = Conversation.Create(customer1.Id);
        conversation1.AssignTo(users[1].Id);
        
        var conversation2 = Conversation.Create(customer2.Id);
        conversation2.AssignTo(users[2].Id);
        
        var conversation3 = Conversation.Create(customer3.Id);
        conversation3.AssignTo(users[3].Id);

        await context.Conversations.AddRangeAsync(conversation1, conversation2, conversation3);
        await context.SaveChangesAsync();

        var message1 = Message.CreateIncoming(
            conversation1.Id,
            "wamid.TEST001",
            "السلام عليكم، كم مدة استقدام عاملة من الفلبين؟",
            DateTime.UtcNow.AddHours(-2)
        );
        conversation1.UpdateLastMessageTime(message1.Timestamp);

        var message2 = Message.CreateIncoming(
            conversation2.Id,
            "wamid.TEST002",
            "أبي أعرف وين وصل طلب السائق حقي",
            DateTime.UtcNow.AddHours(-1)
        );
        conversation2.UpdateLastMessageTime(message2.Timestamp);

        var message3 = Message.CreateIncoming(
            conversation3.Id,
            "wamid.TEST003",
            "تواصلت معكم أكثر من مرة وما أحد رد علي",
            DateTime.UtcNow.AddMinutes(-30)
        );
        conversation3.UpdateLastMessageTime(message3.Timestamp);

        await context.Messages.AddRangeAsync(message1, message2, message3);

        var template = MessageTemplate.Create(
            "greeting_template",
            "شكراً لتواصلك معنا، سيتم الرد عليك في أقرب وقت",
            "ar"
        );
        template.Approve();

        await context.MessageTemplates.AddAsync(template);
        await context.SaveChangesAsync();
    }
}
