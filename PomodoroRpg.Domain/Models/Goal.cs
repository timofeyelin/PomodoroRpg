using PomodoroRpg.Domain.Enums;

namespace PomodoroRpg.Domain.Models
{
    public class Goal
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty ;
        public TimeSpan TargetDuration { get; set; }
        public DifficultiesTypes Difficulty { get; set; }
        public Goal(string title, string? description, TimeSpan targetDuration, DifficultiesTypes difficulty) {
            Title = title;
            Description = description ?? string.Empty;
            TargetDuration = targetDuration;
            Difficulty = difficulty;
        }
        public ICollection<Session> Sessions { get; } = new List<Session>();

    }
}
