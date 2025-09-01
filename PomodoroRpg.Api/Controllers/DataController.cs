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
        public DataController(ISessionsHandler sessionsHandler,IGoalsHandler goalsHandler)
        {
            _sessionsHandler = sessionsHandler;
            _goalsHandler = goalsHandler;
        }
        [HttpPost("sessions/create")]
        public async Task<IActionResult> CreateSession(CancellationToken ct, TimeSpan durationMinutes, int goalId)
        {
            await _sessionsHandler.CreateSession(ct,durationMinutes,goalId);
            return Ok();
        }
        [HttpGet("session/{id:int}/get")]
        public async Task<Session?> GetSessionById(CancellationToken ct,int id)
        {
            return await _sessionsHandler.GetSessionById(ct, id);
            
        }
        [HttpPost("goals/create")]
        public async Task<ActionResult<object>> CreateGoal([FromBody] CreateGoalRequest req,CancellationToken ct)
        {
            var id = await _goalsHandler.CreateGoal(req.Title, req.Description, req.TargetDuration, req.Difficulty, ct);
            return CreatedAtAction(nameof(GetGoalById), new { id }, new { id });
        }
        [HttpGet("goals/{id:int}/get")]
        public async Task<Goal?> GetGoalById(CancellationToken ct, int id)
        {
            return await _goalsHandler.GetGoalById(ct, id);

        }
        [HttpPost("sessions/{id:int}/complete")]
        public async Task<ActionResult> CompleteSession(CancellationToken ct, int id)
        {
            await _sessionsHandler.CompleteSession(ct, id);
            return NoContent();
        }

    }
}
