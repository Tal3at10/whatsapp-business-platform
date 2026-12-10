namespace WhatsApp.Application.DTOs;

public class DashboardDto
{
    public int TotalConversations { get; set; }
    public int OpenConversations { get; set; }
    public int ClosedConversations { get; set; }
    public int TotalIncomingMessages { get; set; }
    public int TotalOutgoingMessages { get; set; }
    public List<AgentStatDto> AgentStats { get; set; } = new();
}

public class AgentStatDto
{
    public int AgentId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public int ConversationCount { get; set; }
    public double AverageFirstResponseTime { get; set; }
}
