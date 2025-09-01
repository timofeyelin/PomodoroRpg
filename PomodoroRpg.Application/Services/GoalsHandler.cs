using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Domain.Enums;
using PomodoroRpg.Domain.Models;

namespace PomodoroRpg.Application.Services
{
    public class GoalsHandler : IGoalsHandler
    {
        private readonly IAppDbContext _context;
        public GoalsHandler(IAppDbContext context)
        {
            _context=context;
        }


        public async Task<int> CreateGoal(string title, string? desc, TimeSpan targetDuration, DifficultiesTypes difficulty, CancellationToken ct)
        {
            var goal = new Goal(title, desc, targetDuration, difficulty);
            await _context.Goals.AddAsync(goal,ct);
            await _context.SaveChangesAsync(ct);
            return goal.Id;
        }
        public async Task<Goal?> GetGoalById(CancellationToken ct, int id)
        {
            return await _context.Goals.FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
