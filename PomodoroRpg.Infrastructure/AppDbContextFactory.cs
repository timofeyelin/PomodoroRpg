using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using PomodoroRpg.Infrastructure.Data;
using System.IO;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {

        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var basePath = Directory.GetCurrentDirectory();
        var apiPath = Path.Combine(basePath, "..", "PomodoroRpg.Api");

        var cfg = new ConfigurationBuilder()
            .SetBasePath(Directory.Exists(apiPath) ? apiPath : basePath) 
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true)
            .Build();

        var cs = cfg.GetConnectionString("Default")  
              ?? cfg.GetConnectionString("DefaultConnection")      
              ?? Environment.GetEnvironmentVariable("ConnectionStrings__Default") 
              ?? throw new InvalidOperationException("Missing connection string 'Default'.");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(cs)
            .Options;

        return new AppDbContext(options);
    }
}
