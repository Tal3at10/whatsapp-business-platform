using Microsoft.EntityFrameworkCore;
using WhatsApp.Application.Services;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Enums;
using WhatsApp.Infrastructure.Data;
using WhatsApp.Infrastructure.Repositories;
using Xunit;

namespace WhatsApp.Tests.Unit;

public class ConversationAccessTests : IDisposable
{
    private readonly WhatsAppDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly ConversationService _conversationService;

    public ConversationAccessTests()
    {
        var options = new DbContextOptionsBuilder<WhatsAppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new WhatsAppDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
        _conversationService = new ConversationService(_unitOfWork);
    }

    [Fact]
    public async Task Agent_CannotAccess_OtherAgentsConversation()
    {
        var ahmad = User.Create("ahmad@test.com", "hash", "أحمد", UserRole.Agent);
        var khaled = User.Create("khaled@test.com", "hash", "خالد", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(ahmad);
        await _unitOfWork.Users.AddAsync(khaled);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(khaled.Id);
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var result = await _conversationService.GetConversationByIdAsync(conversation.Id, ahmad.Id, false);

        Assert.Null(result);
    }

    [Fact]
    public async Task Agent_CanAccess_AssignedConversation()
    {
        var ahmad = User.Create("ahmad@test.com", "hash", "أحمد", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(ahmad);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(ahmad.Id);
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var result = await _conversationService.GetConversationByIdAsync(conversation.Id, ahmad.Id, false);

        Assert.NotNull(result);
        Assert.Equal(conversation.Id, result.Id);
    }

    [Fact]
    public async Task Admin_CanAccess_AllConversations()
    {
        var admin = User.Create("admin@test.com", "hash", "المدير", UserRole.Admin);
        var agent = User.Create("agent@test.com", "hash", "موظف", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(admin);
        await _unitOfWork.Users.AddAsync(agent);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(agent.Id);
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var result = await _conversationService.GetConversationByIdAsync(conversation.Id, admin.Id, true);

        Assert.NotNull(result);
    }

    [Fact]
    public async Task Message_Within24Hours_CanBeSent()
    {
        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.UpdateLastMessageTime(DateTime.UtcNow.AddHours(-20));
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var canSend = conversation.IsWithin24Hours();

        Assert.True(canSend);
    }

    [Fact]
    public async Task Message_After24Hours_CannotBeSent()
    {
        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.UpdateLastMessageTime(DateTime.UtcNow.AddHours(-25));
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var canSend = conversation.IsWithin24Hours();

        Assert.False(canSend);
    }

    [Fact]
    public async Task ConversationStatus_UpdatesCorrectly_OnAssignment()
    {
        var agent = User.Create("agent@test.com", "hash", "موظف", UserRole.Agent);
        await _unitOfWork.Users.AddAsync(agent);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        Assert.Equal(ConversationStatus.Open, conversation.Status);

        conversation.AssignTo(agent.Id);
        await _unitOfWork.SaveChangesAsync();

        Assert.Equal(ConversationStatus.InProgress, conversation.Status);
        Assert.Equal(agent.Id, conversation.AssignedAgentId);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
