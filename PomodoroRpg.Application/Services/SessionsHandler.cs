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
        private readonly IAppDbContext _context;
        public SessionsHandler(IAppDbContext context)
        {
            _context = context;
        }   
        public async Task<int> CreateSession(CancellationToken ct, TimeSpan durationMinutes,int goalId)
        {
            var session = new Session(DateTime.UtcNow, durationMinutes,goalId);
             _context.Sessions.Add(session);
            await _context.SaveChangesAsync(ct);
            return session.Id;

        }
        public async Task<Session?>  GetSessionById(CancellationToken ct,int id)
        {
            return await _context.Sessions.FirstOrDefaultAsync(r => r.Id == id,ct);
        }
        public async Task<int> CompleteSession(CancellationToken ct,int id)
        {
            var session = await _context.Sessions.FirstOrDefaultAsync(r => r.Id == id,ct);
            if (session == null)
            {
                throw new KeyNotFoundException($"Session {id} not found");
            }
            session.Complete(DateTime.UtcNow);
            await _context.SaveChangesAsync(ct);
            return session.Id;
        }
    }
}
