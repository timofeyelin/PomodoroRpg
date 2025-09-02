using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Domain.Enums;
using PomodoroRpg.Domain.Models;

namespace PomodoroRpg.Application.Services
{
    public class GoalsHandler : IGoalsHandler
    {
        private readonly IAppDbContext _db;
        public GoalsHandler(IAppDbContext db)
        {
            _db=db;
        }


        public async Task<int> CreateGoalAsync(string title, string? desc, TimeSpan targetDuration, DifficultiesTypes difficulty, CancellationToken ct)
        {
            var goal = new Goal(title, desc, targetDuration, difficulty);
            await _db.Goals.AddAsync(goal,ct);
            await _db.SaveChangesAsync(ct);
            return goal.Id;
        }
        public async Task<Goal?> GetGoalByIdAsync(CancellationToken ct, int id)
        {
            return await _db.Goals.FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
