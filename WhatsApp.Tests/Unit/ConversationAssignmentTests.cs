using Microsoft.EntityFrameworkCore;
using WhatsApp.Application.Services;
using WhatsApp.Domain.Entities;
using WhatsApp.Domain.Enums;
using WhatsApp.Infrastructure.Data;
using WhatsApp.Infrastructure.Repositories;
using Xunit;

namespace WhatsApp.Tests.Unit;

public class ConversationAssignmentTests : IDisposable
{
    private readonly WhatsAppDbContext _context;
    private readonly UnitOfWork _unitOfWork;
    private readonly ConversationService _conversationService;

    public ConversationAssignmentTests()
    {
        var options = new DbContextOptionsBuilder<WhatsAppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new WhatsAppDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
        _conversationService = new ConversationService(_unitOfWork);
    }

    [Fact]
    public async Task Admin_CanReassign_Conversation()
    {
        var admin = User.Create("admin@test.com", "hash", "المدير", UserRole.Admin);
        var agent1 = User.Create("agent1@test.com", "hash", "أحمد", UserRole.Agent);
        var agent2 = User.Create("agent2@test.com", "hash", "خالد", UserRole.Agent);
        
        await _unitOfWork.Users.AddAsync(admin);
        await _unitOfWork.Users.AddAsync(agent1);
        await _unitOfWork.Users.AddAsync(agent2);
        await _unitOfWork.SaveChangesAsync();

        var customer = Customer.Create("966500000001", "عميل");
        await _unitOfWork.Customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();

        var conversation = Conversation.Create(customer.Id);
        conversation.AssignTo(agent1.Id);
        await _unitOfWork.Conversations.AddAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        var result = await _conversationService.AssignConversationAsync(conversation.Id, agent2.Id, admin.Id);

        Assert.True(result);
        
        var updatedConversation = await _unitOfWork.Conversations.GetByIdAsync(conversation.Id);
        Assert.Equal(agent2.Id, updatedConversation!.AssignedAgentId);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
