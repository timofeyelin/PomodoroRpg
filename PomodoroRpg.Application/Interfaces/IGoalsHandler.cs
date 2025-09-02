using PomodoroRpg.Domain.Enums;
using PomodoroRpg.Domain.Models;

namespace PomodoroRpg.Application.Interfaces
{
    public interface IGoalsHandler
    {
        public Task<int> CreateGoalAsync(string title, string? desc, TimeSpan targetDuration, DifficultiesTypes difficulty,CancellationToken ct);
        public Task<Goal?> GetGoalByIdAsync(CancellationToken ct, int id);
    }
}
