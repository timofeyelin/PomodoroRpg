using PomodoroRpg.Domain.Enums;
using PomodoroRpg.Domain.Models;

namespace PomodoroRpg.Application.Interfaces
{
    public interface IGoalsHandler
    {
        public Task<int> CreateGoal(string title, string? desc, TimeSpan targetDuration, DifficultiesTypes difficulty,CancellationToken ct);
        public Task<Goal?> GetGoalById(CancellationToken ct, int id);
    }
}
