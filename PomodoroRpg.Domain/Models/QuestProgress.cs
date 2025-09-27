
using PomodoroRpg.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace PomodoroRpg.Domain.Models
{
    public class QuestProgress
    {
        public int Id { get; set; }
        public Guid ProfileId { get; set; }
        public int QuestId { get; set; }
        public int CounterMinutes { get; set; }
        public QuestStatus Status { get; set; }
        public DateTime LastResetAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
        [Timestamp]
        public uint Version { get; set; }
    }
    
}
