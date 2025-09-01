using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Application.Services;
using PomodoroRpg.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IAppDbContext, AppDbContext>();
builder.Services.AddScoped<ISessionsHandler, SessionsHandler>();
builder.Services.AddScoped<IGoalsHandler,GoalsHandler>();
builder.Services.AddDbContext<AppDbContext>(options=>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
