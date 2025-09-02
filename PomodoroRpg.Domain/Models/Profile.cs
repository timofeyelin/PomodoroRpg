
namespace PomodoroRpg.Domain.Models
{
    public class Profile
    {
        public Guid Id { get;private set; }
        public int XpTotal { get;private set; }
        public int Level { get;private set; }
        public DateTime CreatedAt { get;private set; }
        public DateTime UpdatedAt { get;private set; }
        public Profile(Guid id) {
            Id= id;
            Level = 1;
            CreatedAt = UpdatedAt = DateTime.UtcNow;
        }
        public void AddXp(int amount)
        {
            if (amount <= 0) return;
            XpTotal += amount*100;
            var newLevel = Math.Max(1, (XpTotal / 100) + 1);
            if (newLevel != Level) Level = newLevel;
            UpdatedAt = DateTime.UtcNow;
        }



    }
}
