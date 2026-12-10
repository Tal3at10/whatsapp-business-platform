using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WhatsApp.Application.DTOs;
using WhatsApp.Application.Services;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Enums;
using WhatsApp.Infrastructure.Data;
using WhatsApp.Infrastructure.Repositories;
using Xunit;

namespace WhatsApp.Tests.Unit;

public class TwentyFourHourWindowTests : IDisposable
{
    private readonly WhatsAppDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly MessageService _messageService;

    public TwentyFourHourWindowTests()
    {
        var options = new DbContextOptionsBuilder<WhatsAppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new WhatsAppDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
        _messageService = new MessageService(_unitOfWork);
    }

    [Fact]
    public async Task SendMessage_Outside24HourWindow_WithoutTemplate_ThrowsException()
    {
        var user = User.Create("agent@test.com", "hash", "موظف", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(user.Id);
        conversation.UpdateLastMessageTime(DateTime.UtcNow.AddHours(-25));
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var sendDto = new SendMessageDto
        {
            Content = "رسالة بعد 24 ساعة",
            TemplateId = null
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _messageService.SendMessageAsync(conversation.Id, sendDto, user.Id, false)
        );
    }

    [Fact]
    public async Task SendMessage_Outside24HourWindow_WithTemplate_Succeeds()
    {
        var user = User.Create("agent@test.com", "hash", "موظف", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(user.Id);
        conversation.UpdateLastMessageTime(DateTime.UtcNow.AddHours(-25));
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var template = MessageTemplate.Create("test_template", "رسالة من القالب", "ar");
        template.Approve();
        await _unitOfWork.MessageTemplates.AddAsync(template);
        await _unitOfWork.SaveChangesAsync();

        var sendDto = new SendMessageDto
        {
            Content = "سيتم تجاهل هذا",
            TemplateId = template.Id
        };

        var result = await _messageService.SendMessageAsync(conversation.Id, sendDto, user.Id, false);

        Assert.NotNull(result);
        Assert.Equal("رسالة من القالب", result.Content);
    }

    [Fact]
    public async Task SendMessage_Within24HourWindow_WithoutTemplate_Succeeds()
    {
        var user = User.Create("agent@test.com", "hash", "موظف", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(user.Id);
        conversation.UpdateLastMessageTime(DateTime.UtcNow.AddHours(-2));
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var sendDto = new SendMessageDto
        {
            Content = "رسالة داخل نافذة 24 ساعة",
            TemplateId = null
        };

        var result = await _messageService.SendMessageAsync(conversation.Id, sendDto, user.Id, false);

        Assert.NotNull(result);
        Assert.Equal("رسالة داخل نافذة 24 ساعة", result.Content);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
