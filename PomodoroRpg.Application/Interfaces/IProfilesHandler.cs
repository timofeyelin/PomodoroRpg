
using PomodoroRpg.Domain.Models;

namespace PomodoroRpg.Application.Interfaces
{
    public interface IProfilesHandler
    {
        public Task<Profile?> GetProfileAsync(CancellationToken ct);
    }
}
