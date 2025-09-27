using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Domain.Models;


namespace PomodoroRpg.Infrastructure.Data
{
    public class AppDbContext: DbContext,IAppDbContext
    {
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Goal> Goals {  get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Goal>(b =>
            {
                b.Property(x => x.Title).IsRequired();
                b.Property(x=>x.Description).IsRequired(false);
                b.Property(x=>x.Difficulty).IsRequired();
                b.Property(x=>x.TargetDuration).IsRequired();
                
            });
            modelBuilder.Entity<Session>(b =>
            {
                b.HasOne(s => s.Goal)
                 .WithMany(g => g.Sessions)
                 .HasForeignKey(s => s.GoalId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
           
    
        }

        
    }
}
