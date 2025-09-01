
using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Domain.Models;

namespace PomodoroRpg.Application.Interfaces
{
    public interface IAppDbContext
    {
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Goal> Goals { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
