using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Domain.Models;


namespace PomodoroRpg.Application.Interfaces
{
    public interface ISessionsHandler
    {
        public Task<int> CreateSessionAsync(CancellationToken ct, int durationMinutes, int goalId);
        public Task<Session?> GetSessionByIdAsync(CancellationToken ct, int id);
        public Task<int> CompleteSessionAsync(CancellationToken ct,int id);
        public Task<int> AbortSessionAsync(CancellationToken ct, int id);

    }
}
