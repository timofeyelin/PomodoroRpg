using Microsoft.AspNetCore.Mvc;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Application.Services;
using PomodoroRpg.Domain.Enums;
using PomodoroRpg.Domain.Models;

namespace PomodoroRpg.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private readonly ISessionsHandler _sessionsHandler;
        private readonly IGoalsHandler _goalsHandler;
        private readonly IProfilesHandler _profilesHandler;
        public DataController(ISessionsHandler sessionsHandler,IGoalsHandler goalsHandler,IProfilesHandler profilesHandler)
        {
            _sessionsHandler = sessionsHandler;
            _goalsHandler = goalsHandler;
            _profilesHandler = profilesHandler;
        }
        [HttpPost("sessions/create")]
        public async Task<ActionResult<object>> CreateSession(CancellationToken ct, int durationMinutes, int goalId)
        {
            var id = await _sessionsHandler.CreateSessionAsync(ct,durationMinutes,goalId);
            return CreatedAtAction(nameof(GetGoalById), new { id }, new { id });
        }
        [HttpGet("session/{id:int}/get")]
        public async Task<Session?> GetSessionById(CancellationToken ct,int id)
        {
            return await _sessionsHandler.GetSessionByIdAsync(ct, id);
            
        }
        [HttpPost("goals/create")]
        public async Task<ActionResult<object>> CreateGoal([FromBody] CreateGoalRequest req,CancellationToken ct)
        {
            var id = await _goalsHandler.CreateGoalAsync(req.Title, req.Description, req.TargetDuration, req.Difficulty, ct);
            return CreatedAtAction(nameof(GetGoalById), new { id }, new { id });
        }
        [HttpGet("goals/{id:int}/get")]
        public async Task<Goal?> GetGoalById(CancellationToken ct, int id)
        {
            return await _goalsHandler.GetGoalByIdAsync(ct, id);

        }
        [HttpPost("sessions/{id:int}/complete")]
        public async Task<ActionResult> CompleteSession(CancellationToken ct, int id)
        {
            await _sessionsHandler.CompleteSessionAsync(ct, id);
            return NoContent();
        }
        [HttpPost("sessions/{id:int}/abort")]
        public async Task<ActionResult> AbortSession(CancellationToken ct, int id)
        {
            await _sessionsHandler.AbortSessionAsync(ct, id);
            return NoContent();
        }
        [HttpGet("profiles/current/get")]
        public async Task<Profile?> GetCurrentProfile(CancellationToken ct)
        {
            return await _profilesHandler.GetProfileAsync(ct);
        }
    }
}
