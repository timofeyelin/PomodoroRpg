public sealed class CurrentProfile : ICurrentProfile
{
    private const string CookieName = "prid";
    private readonly IHttpContextAccessor _accessor;

    public CurrentProfile(IHttpContextAccessor accessor) => _accessor = accessor;

    public Guid Id
    {
        get
        {
            var ctx = _accessor.HttpContext ?? throw new InvalidOperationException("No HttpContext");
            if (ctx.Items[CookieName] is Guid g) return g;
            if (ctx.Request.Cookies.TryGetValue(CookieName, out var v) && Guid.TryParse(v, out var p)) return p;
            throw new InvalidOperationException("Profile is not initialized");
        }
    }
}
