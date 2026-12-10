using Microsoft.EntityFrameworkCore;
using WhatsApp.Application.DTOs;
using WhatsApp.Application.Services;
using WhatsApp.Domain.Entities;
using WhatsApp.Infrastructure.Data;
using WhatsApp.Infrastructure.Repositories;
using Xunit;

namespace WhatsApp.Tests.Unit;

public class WebhookServiceTests : IDisposable
{
    private readonly WhatsAppDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly WebhookService _webhookService;

    public WebhookServiceTests()
    {
        var options = new DbContextOptionsBuilder<WhatsAppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new WhatsAppDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
        _webhookService = new WebhookService(_unitOfWork);
    }

    [Fact]
    public async Task ProcessIncomingMessage_NewMessage_SavesSuccessfully()
    {
        var messageDto = new IncomingMessageDto
        {
            MessageId = "wamid.NEW001",
            From = "966500000001",
            Timestamp = DateTime.UtcNow,
            Type = "text",
            Message = "السلام عليكم"
        };

        var result = await _webhookService.ProcessIncomingMessageAsync(messageDto);

        Assert.True(result);
        var savedMessage = await _unitOfWork.Messages.FindSingleAsync(m => m.MessageId == messageDto.MessageId);
        Assert.NotNull(savedMessage);
        Assert.Equal(messageDto.Message, savedMessage.Content);
    }

    [Fact]
    public async Task ProcessIncomingMessage_DuplicateMessageId_ReturnsFalse()
    {
        var customer = Customer.Create("966500000001", "عميل اختبار");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var existingMessage = Message.CreateIncoming(
            conversation.Id,
            "wamid.DUPLICATE001",
            "رسالة موجودة",
            DateTime.UtcNow
        );
        await _unitOfWork.Messages.AddAsync(existingMessage);
        await _unitOfWork.SaveChangesAsync();

        var duplicateDto = new IncomingMessageDto
        {
            MessageId = "wamid.DUPLICATE001",
            From = "966500000001",
            Timestamp = DateTime.UtcNow,
            Type = "text",
            Message = "رسالة مكررة"
        };

        var result = await _webhookService.ProcessIncomingMessageAsync(duplicateDto);

        Assert.False(result);
        var messageCount = (await _unitOfWork.Messages.FindAsync(m => m.MessageId == "wamid.DUPLICATE001")).Count();
        Assert.Equal(1, messageCount);
    }

    [Fact]
    public async Task ProcessIncomingMessage_NewCustomer_CreatesCustomer()
    {
        var messageDto = new IncomingMessageDto
        {
            MessageId = "wamid.NEWCUSTOMER001",
            From = "966500000999",
            Timestamp = DateTime.UtcNow,
            Type = "text",
            Message = "مرحبا"
        };

        await _webhookService.ProcessIncomingMessageAsync(messageDto);

        var customer = await _unitOfWork.Customers.FindSingleAsync(c => c.PhoneNumber == "966500000999");
        Assert.NotNull(customer);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
