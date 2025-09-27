

using PomodoroRpg.Domain.Enums;

namespace PomodoroRpg.Domain.Models
{
    public class Quest
    {
        public int Id { get; set; }
        public int TargetMinutes { get; set; }
        public int XpReward { get; set; }
        public PeriodicityTypes Periodicity { get; set; }
    }
}
