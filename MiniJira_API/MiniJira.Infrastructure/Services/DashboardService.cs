using Microsoft.EntityFrameworkCore;
using MiniJira.Core.DTOs;
using MiniJira.Core.Interfaces;
using MiniJira.Data.ApplicationDbContext;

namespace MiniJira.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsDto> GetStatsAsync()
    {
        var stats = new DashboardStatsDto();

        // Task Count By Status
        stats.TaskCountByStatus = await _context.Tasks
            .GroupBy(t => t.Status)
            .Select(g => new StatusCountDto
            {
                Status = g.Key,
                Count = g.Count()
            }).ToListAsync();

        // Task Count By User (Include Unassigned)
        stats.TaskCountByUser = await _context.Tasks
            .GroupBy(t => t.AssigneeId)
            .Select(g => new UserCountDto
            {
                User = g.Key == null ? "Unassigned" : _context.Users.Where(u => u.Id == g.Key).Select(u => u.FullName).FirstOrDefault() ?? "Unknown",
                Count = g.Count()
            }).ToListAsync();

        // Completed vs Pending
        var totalTasks = await _context.Tasks.CountAsync();
        var completedTasks = await _context.Tasks.CountAsync(t => t.Status == "Done");

        stats.CompletedVsPending = new CompletionStatsDto
        {
            Completed = completedTasks,
            Pending = totalTasks - completedTasks
        };

        return stats;
    }
}
