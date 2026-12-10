using Microsoft.EntityFrameworkCore;
using WhatsApp.Application.Services;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Enums;
using WhatsApp.Infrastructure.Data;
using WhatsApp.Infrastructure.Repositories;
using Xunit;

namespace WhatsApp.Tests.Unit;

public class MessageStatusTests : IDisposable
{
    private readonly WhatsAppDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly MessageService _messageService;

    public MessageStatusTests()
    {
        var options = new DbContextOptionsBuilder<WhatsAppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new WhatsAppDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
        _messageService = new MessageService(_unitOfWork);
    }

    [Fact]
    public async Task Message_CanUpdateStatus_ToDelivered()
    {
        var user = User.Create("agent@test.com", "hash", "موظف", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(user.Id);
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var message = Message.CreateOutgoing(conversation.Id, "مرحبا", user.Id);
        await _unitOfWork.Messages.AddAsync(message);
        await _unitOfWork.SaveChangesAsync();

        var result = await _messageService.UpdateMessageStatusAsync(message.Id, "Delivered");

        Assert.True(result);
        var updatedMessage = await _unitOfWork.Messages.GetByIdAsync(message.Id);
        Assert.Equal(MessageStatus.Delivered, updatedMessage!.Status);
    }

    [Fact]
    public async Task Message_CanUpdateStatus_ToRead()
    {
        var user = User.Create("agent@test.com", "hash", "موظف", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(user.Id);
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var message = Message.CreateOutgoing(conversation.Id, "مرحبا", user.Id);
        message.MarkAsDelivered();
        await _unitOfWork.Messages.AddAsync(message);
        await _unitOfWork.SaveChangesAsync();

        var result = await _messageService.UpdateMessageStatusAsync(message.Id, "Read");

        Assert.True(result);
        var updatedMessage = await _unitOfWork.Messages.GetByIdAsync(message.Id);
        Assert.Equal(MessageStatus.Read, updatedMessage!.Status);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
