using PomodoroRpg.Domain.Enums;

namespace PomodoroRpg.Domain.Models
{
    public class Goal
    {
        public int Id { get;private set; }
        public string Title { get;private set; } = string.Empty;
        public string Description { get;private set; } = string.Empty ;
        public TimeSpan TargetDuration { get;private set; }
        public DifficultiesTypes Difficulty { get;private set; }

        public Goal(string title, string? description, TimeSpan targetDuration, DifficultiesTypes difficulty) {
            Title = title;
            Description = description ?? string.Empty;
            TargetDuration = targetDuration;
            Difficulty = difficulty;
        }
        public ICollection<Session> Sessions { get; } = new List<Session>();

    }
}
