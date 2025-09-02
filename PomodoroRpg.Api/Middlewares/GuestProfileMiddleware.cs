using Microsoft.EntityFrameworkCore;
using PomodoroRpg.Application.Interfaces;
using PomodoroRpg.Domain.Models;

public sealed class GuestProfileMiddleware : IMiddleware
{
    private const string CookieName = "prid";
    private readonly IAppDbContext _db;

    public GuestProfileMiddleware(IAppDbContext db)
    {
        _db = db;
    }

    public async Task InvokeAsync(HttpContext ctx, RequestDelegate next)
    {
        var cookies = ctx.Request.Cookies;
        if (!cookies.TryGetValue(CookieName, out var raw) || !Guid.TryParse(raw, out var profileId))
        {
            profileId = Guid.NewGuid();

            var opts = new CookieOptions
            {
                HttpOnly = true,
                Secure = ctx.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(180),
                Path = "/"
            };

            ctx.Response.Cookies.Append(CookieName, profileId.ToString(), opts);
        }
        
        var exists = await _db.Profiles.AnyAsync(p => p.Id == profileId, ctx.RequestAborted);
        if (!exists)
        {
            _db.Profiles.Add(new Profile(profileId));
            await _db.SaveChangesAsync(ctx.RequestAborted);
        }

        ctx.Items[CookieName] = profileId;

        await next(ctx);
    }
}
