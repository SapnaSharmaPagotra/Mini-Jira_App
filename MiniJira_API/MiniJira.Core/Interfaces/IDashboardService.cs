using MiniJira.Core.DTOs;

namespace MiniJira.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync();
}
