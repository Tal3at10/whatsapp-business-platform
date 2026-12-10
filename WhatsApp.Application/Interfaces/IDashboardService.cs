using WhatsApp.Application.DTOs;

namespace WhatsApp.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardStatisticsAsync();
    Task<List<UserDto>> GetAgentsAsync();
}
