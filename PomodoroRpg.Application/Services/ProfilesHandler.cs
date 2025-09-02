using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Domain.Models;

namespace PomodoroRpg.Application.Services
{
    public class ProfilesHandler:IProfilesHandler
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentProfile _profileId;
        public ProfilesHandler(IAppDbContext db,ICurrentProfile profileId)
        {
            _db = db;
            _profileId = profileId;

        }
        public async Task<Profile?> GetProfileAsync(CancellationToken ct) {
            var id = _profileId.Id;
            return await _db.Profiles.FirstOrDefaultAsync(r=>r.Id==id);
            
        }
    }
}
