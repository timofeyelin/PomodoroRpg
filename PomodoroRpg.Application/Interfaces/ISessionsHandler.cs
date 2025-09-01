using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Domain.Models;


namespace PomodoroRpg.Application.Interfaces
{
    public interface ISessionsHandler
    {
        public Task<int> CreateSession(CancellationToken ct, TimeSpan durationMinutes, int goalId);
        public Task<Session?> GetSessionById(CancellationToken ct, int id);
        public Task<int> CompleteSession(CancellationToken ct,int id);


    }
}
