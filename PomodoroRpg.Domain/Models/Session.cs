
using PomodoroRpg.Domain.Enums;

namespace PomodoroRpg.Domain.Models
{
    public class Session
    {
        public int Id { get;private set; }
        public DateTime StartTime { get;private set; }
        public DateTime PlannedEndTime { get;private set; }
        public DateTime? CompletedAt { get; private set; }
        public DateTime? AbortedAt { get; private set; }
        public TimeSpan Duration { get; private set; }
        public SessionStatus Status { get; private set; } = SessionStatus.Planned;
        protected Session() { }
        public int GoalId { get;private set; }
        public Goal Goal { get; private set; } = null!;
        public Session(DateTime startTime, TimeSpan duration, int goalId)
        {
            if (duration <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(duration));
            StartTime = startTime;
            PlannedEndTime = startTime + duration;
            GoalId = goalId;
            Status = SessionStatus.Running;
        }


        public void Complete(DateTime nowUtc)
        {
            if (Status != SessionStatus.Running)
                throw new InvalidOperationException("Can complete only from Running");
            TimeSpan CompletionGrace = TimeSpan.FromSeconds(1);
            if (nowUtc + CompletionGrace < PlannedEndTime) throw new InvalidOperationException("Too early");
            CompletedAt = nowUtc;
            Status = SessionStatus.Completed;
        }
        public void Abort(DateTime utcNow)
        {
            if (Status is SessionStatus.Completed or SessionStatus.Aborted) 
                throw new InvalidOperationException("Already finished");
            AbortedAt = utcNow;
            Status = SessionStatus.Aborted;
            
        }
    }
}
