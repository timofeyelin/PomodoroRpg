using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Application.Services;
using PomodoroRpg.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicy = "Front";
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IAppDbContext, AppDbContext>();
builder.Services.AddScoped<ISessionsHandler, SessionsHandler>();
builder.Services.AddScoped<IGoalsHandler,GoalsHandler>();
builder.Services.AddScoped<GuestProfileMiddleware>();
builder.Services.AddScoped<ICurrentProfile, CurrentProfile>();
builder.Services.AddScoped<IProfilesHandler, ProfilesHandler>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, b =>
    b.WithOrigins("http://localhost:5173/", "https://localhost:5173/")
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()
    );
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<AppDbContext>(options=>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();  
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var status = ex switch
        {
            KeyNotFoundException => StatusCodes.Status404NotFound,
            InvalidOperationException => StatusCodes.Status409Conflict,
            ArgumentException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        var pds = context.RequestServices.GetRequiredService<IProblemDetailsService>();
        await pds.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = ex,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = status == 500 ? "Internal Server Error" : ex?.Message,
                Type = $"https://httpstatuses.com/{status}"
            }
        });
    });
});
app.UseAuthorization();





app.UseRouting();
app.UseCors(CorsPolicy);
app.UseMiddleware<GuestProfileMiddleware>();
app.MapControllers();

app.Run();
