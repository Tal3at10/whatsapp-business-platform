using WhatsApp.Application.DTOs;
using WhatsApp.Application.Interfaces;
using WhatsApp.Domain.Enums;
using WhatsApp.Domain.Interfaces;

namespace WhatsApp.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardDto> GetDashboardStatisticsAsync()
    {
        var conversations = await _unitOfWork.Conversations.GetAllWithDetailsAsync();
        var messages = await _unitOfWork.Messages.GetAllAsync();
        var users = await _unitOfWork.Users.GetAllAsync();

        var totalConversations = conversations.Count();
        var openConversations = conversations
            .Count(c => c.Status == ConversationStatus.Open || c.Status == ConversationStatus.InProgress);
        var closedConversations = conversations
            .Count(c => c.Status == ConversationStatus.Closed || c.Status == ConversationStatus.Resolved);

        var totalIncomingMessages = messages.Count(m => m.Direction == MessageDirection.Incoming);
        var totalOutgoingMessages = messages.Count(m => m.Direction == MessageDirection.Outgoing);

        var agents = users.Where(u => u.Role == UserRole.Agent);
        var agentStats = agents.Select(agent =>
        {
            var agentConversations = conversations.Where(c => c.AssignedAgentId == agent.Id).ToList();
            var avgResponseTime = CalculateAverageResponseTime(agentConversations);

            return new AgentStatDto
            {
                AgentId = agent.Id,
                AgentName = agent.Name,
                ConversationCount = agentConversations.Count,
                AverageFirstResponseTime = avgResponseTime
            };
        }).ToList();

        return new DashboardDto
        {
            TotalConversations = totalConversations,
            OpenConversations = openConversations,
            ClosedConversations = closedConversations,
            TotalIncomingMessages = totalIncomingMessages,
            TotalOutgoingMessages = totalOutgoingMessages,
            AgentStats = agentStats
        };
    }

    private double CalculateAverageResponseTime(IEnumerable<Domain.Entities.Conversation> conversations)
    {
        var responseTimes = new List<double>();

        foreach (var conv in conversations)
        {
            if (conv.Messages == null || !conv.Messages.Any())
                continue;

            var firstIncoming = conv.Messages
                .Where(m => m.Direction == MessageDirection.Incoming)
                .OrderBy(m => m.Timestamp)
                .FirstOrDefault();

            var firstOutgoing = conv.Messages
                .Where(m => m.Direction == MessageDirection.Outgoing)
                .OrderBy(m => m.Timestamp)
                .FirstOrDefault();

            if (firstIncoming != null && firstOutgoing != null && firstOutgoing.Timestamp > firstIncoming.Timestamp)
            {
                responseTimes.Add((firstOutgoing.Timestamp - firstIncoming.Timestamp).TotalMinutes);
            }
        }

        return responseTimes.Any() ? responseTimes.Average() : 0;
    }

    public async Task<List<UserDto>> GetAgentsAsync()
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        var agents = users.Where(u => u.Role == UserRole.Agent);

        return agents.Select(agent => new UserDto
        {
            Id = agent.Id,
            Email = agent.Email,
            Name = agent.Name,
            Role = agent.Role
        }).ToList();
    }
}
