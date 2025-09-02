using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PomodoroRpg.Application.Services
{
    public class SessionsHandler:ISessionsHandler
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentProfile _currentProfile;
        public SessionsHandler(IAppDbContext db,ICurrentProfile currentProfile)
        {
            _db = db;
            _currentProfile = currentProfile;
        }   
        public async Task<int> CreateSessionAsync(CancellationToken ct, int durationMinutes,int goalId)
        {
            var session = new Session(DateTime.UtcNow,TimeSpan.FromMinutes(durationMinutes) ,goalId);
             _db.Sessions.Add(session);
            await _db.SaveChangesAsync(ct);
            return session.Id;

        }

        public async Task<Session?>  GetSessionByIdAsync(CancellationToken ct,int id)
        {
            return await _db.Sessions.FirstOrDefaultAsync(r => r.Id == id,ct);
        }
        public async Task<int> CompleteSessionAsync(CancellationToken ct,int id)
        {
            var session = await _db.Sessions.FirstOrDefaultAsync(r => r.Id == id,ct);
            if (session == null)
            {
                throw new KeyNotFoundException($"Session {id} not found");
            }
            session.Complete(DateTime.UtcNow);
            var profileId = _currentProfile.Id;
            var profile = await _db.Profiles.FirstOrDefaultAsync(p => p.Id == profileId, ct);
            if (profile == null)
                throw new InvalidOperationException("Profile is not initialized");
            var gainedXp = CalculateXp(session);
            profile.AddXp(gainedXp);
            await _db.SaveChangesAsync(ct);
            return session.Id;
        }
        public async Task<int> AbortSessionAsync(CancellationToken ct,int id)
        {
            var session = await _db.Sessions.FirstOrDefaultAsync(r => r.Id == id, ct);
            if (session == null)
            {
                throw new KeyNotFoundException($"Session {id} not found");
            }
            session.Abort(DateTime.UtcNow);
            await _db.SaveChangesAsync(ct);
            return session.Id;
        }
        private static int CalculateXp(Session s) => 10;
    }
}
