using System.Threading.RateLimiting;
using AppSkeleton.Server.Admin;
using AppSkeleton.Server.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SnackShack.Api;
using SnackShack.Api.Admin;
using SnackShack.Api.Auth;
using SnackShack.Api.Bugs;
using SnackShack.Api.Data;
using SnackShack.Api.Ads;
using SnackShack.Api.Game;
using SnackShack.Api.Purchases;
using Microsoft.AspNetCore.HttpOverrides;

// Settings from .env next to the project, the same file docker-compose uses (see .env.example). Must run before the
// builder reads environment variables.
DotEnv.Load(Path.Combine(Directory.GetCurrentDirectory(), ".env"));

var builder = WebApplication.CreateBuilder(args);

// Big enough for what a device did over a long time offline.
builder.WebHost.ConfigureKestrel(k => k.Limits.MaxRequestBodySize = 1024 * 1024);

// Statistics on: the admin's Overview shows the cache's entries, hits and misses.
builder.Services.AddMemoryCache(o => o.TrackStatistics = true);
// An email rule that disables an account answers sign-in with 403 (Auth/EmailRules.cs).
builder.Services.AddControllers(o => o.Filters.Add<AccountDisabledFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    var xml = Path.Combine(AppContext.BaseDirectory, "SnackShack.Api.xml");
    if (File.Exists(xml))
        o.IncludeXmlComments(xml);
});

builder.Services.AddSingleton(builder.Configuration.GetSection("Data").Get<DataOptions>() ?? new DataOptions());

// Accounts, their sessions and the web admin's roles: Postgres (ConnectionStrings__Default; docker-compose.yml points it at
// its db service, which only the API can reach).
builder.Services.AddDbContext<ApiDbContext>(o => o.UseNpgsql(
    builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.")));
builder.Services.AddSingleton(TimeProvider.System);

// Players' games, cash packs checked with each store (GooglePlay__*, AppStore__*, MicrosoftStore__*; an unset store's
// purchases can't be checked and nothing else changes), and rewarded ads confirmed by AdMob's callback.
builder.Services.AddScoped<ServerSettings>();
builder.Services.AddScoped<Players>();
builder.Services.AddScoped<StorePurchases>();
builder.Services.AddSingleton(builder.Configuration.GetSection("GooglePlay").Get<GooglePlayOptions>() ?? new GooglePlayOptions());
builder.Services.AddSingleton(builder.Configuration.GetSection("AppStore").Get<AppStoreOptions>() ?? new AppStoreOptions());
builder.Services.AddSingleton(builder.Configuration.GetSection("MicrosoftStore").Get<MicrosoftStoreOptions>() ?? new MicrosoftStoreOptions());
builder.Services.AddSingleton<GooglePlayStore>();
builder.Services.AddHttpClient<AppStore>(c => c.Timeout = TimeSpan.FromSeconds(20));
builder.Services.AddHttpClient<MicrosoftStore>(c => c.Timeout = TimeSpan.FromSeconds(20));
builder.Services.AddHostedService<RefundChecker>();
builder.Services.AddScoped<AdRewards>();
builder.Services.AddHttpClient<AdMobVerifier>(c => c.Timeout = TimeSpan.FromSeconds(10));

// Accounts, for the game and the web admin: signed in with email and password (see AuthController).
builder.Services.AddIdentityCore<AppUser>(o =>
    {
        o.User.RequireUniqueEmail = true;
        // The user name is the email, so allow every character an email can contain.
        o.User.AllowedUserNameCharacters = "";
        // Length over composition rules (NIST SP 800-63B); lockout and rate limits handle guessing.
        o.Password.RequiredLength = AuthLimits.MinPasswordLength;
        o.Password.RequireDigit = false;
        o.Password.RequireLowercase = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        o.Lockout.AllowedForNewUsers = true;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        // Email verification and password reset codes are six digits to type from an email, not links. They're derived
        // from the security stamp, so nothing is stored and a used code stops working once the change is made.
        o.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
        o.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultEmailProvider;
    })
    .AddSignInManager()
    .AddEntityFrameworkStores<ApiDbContext>()
    .AddTokenProvider<EmailTokenProvider<AppUser>>(TokenOptions.DefaultEmailProvider);

// The codes go by email (Smtp__*); without it, nobody can verify an email, so nobody gets admin access (Development
// logs the codes instead).
builder.Services.AddSingleton(builder.Configuration.GetSection("Smtp").Get<SmtpOptions>() ?? new SmtpOptions());
builder.Services.AddSingleton<EmailSender>();
// Sign in with Google, Apple and Microsoft on the web admin (AppSkeleton.Server.Auth, the same in every app's API), each
// off until configured (Google__ClientId, Apple__ClientIds, Microsoft__ClientId).
builder.Services.AddExternalSignIn(builder.Configuration);
builder.Services.AddSingleton<BrowserSignIn>();

// 15-minute access tokens and 30-day rotating refresh tokens, signed with Jwt__SigningKey (or a key kept in the data folder).
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
jwt.Validate();
builder.Services.AddSingleton(jwt);
builder.Services.AddSingleton<JwtKey>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<EmailRules>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<JwtKey>((o, key) =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = JwtOptions.Issuer,
            ValidAudience = JwtOptions.Audience,
            IssuerSigningKey = key.Key,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "sub",
            RoleClaimType = AuthPolicies.RoleClaim,
        };
    });

// The game's endpoints need a signed-in account (verified or not), and every admin endpoint a permission its roles
// allow, with a verified email.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(AuthPolicies.AnyAccount, p => p.RequireAuthenticatedUser())
    .AddPolicy(AuthPolicies.AdminAccess, AdminPolicyProvider.Build(null));
builder.Services.AddSingleton<AdminAccess>();
builder.Services.AddSingleton<IAuthorizationHandler, AdminPermissionHandler>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, AdminPolicyProvider>();
// The shared admin endpoints (AppSkeleton.Server): api/admin/logs, api/admin/stats/*, api/admin/deployments/*, checked
// with the same permissions.
builder.AddAdminServer(o => o.RoutePrefix = "api", SnackShackReleaseTargets.All);

// The admin web calls the API from its own site: its origin, from Cors__AllowedOrigins (comma-separated). Bearer tokens,
// no cookies. The app isn't a browser, so this doesn't touch it. Unset: no browser origin may call the API.
var corsOrigins = (builder.Configuration["Cors:AllowedOrigins"] ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(o => o.TrimEnd('/')).ToArray();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));

// Behind a reverse proxy that terminates TLS: the client's address comes from X-Forwarded-For (for the rate limits),
// trusted from loopback and the networks named in ReverseProxy__KnownNetworks.
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    foreach (var cidr in (builder.Configuration["ReverseProxy:KnownNetworks"] ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        if (System.Net.IPNetwork.TryParse(cidr, out var network))
            o.KnownIPNetworks.Add(network);
});

// Limited per player, or per address for anyone signed out.
var perMinute = builder.Configuration.GetValue("RateLimiting:PerMinute", 60);
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy(RateLimits.Public, ctx => RateLimitPartition.GetTokenBucketLimiter(
        ctx.User.FindFirst("sub")?.Value ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new TokenBucketRateLimiterOptions
        {
            TokenLimit = Math.Max(10, perMinute / 3),
            TokensPerPeriod = perMinute,
            ReplenishmentPeriod = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true,
        }));
    // Signing in, making accounts and emailed codes: a few tries a minute per address, against guessing.
    var authPerMinute = builder.Configuration.GetValue("RateLimiting:AuthPerMinute", 10);
    o.AddPolicy(RateLimits.Auth, ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = Math.Max(1, authPerMinute), Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

// Bugs (the web admin's): every request that fails, every error the server logs, and the app's and the web admin's own
// crashes and errors (POST api/errors), one report per distinct error.
builder.Services.AddSingleton<ErrorReports>();

// The web admin's Mail: the company's shared mailboxes over IMAP and SMTP (Mail/). Their passwords are encrypted with
// ASP.NET's data protection, whose keys are kept in the data volume so they outlive a deploy.
builder.Services.AddDataProtection()
    .SetApplicationName("SnackShack.Api")
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(
        builder.Configuration["Data:Path"] ?? "data", "keys")));
builder.Services.AddSingleton<SnackShack.Api.Mail.MailboxService>();
builder.Services.AddExceptionHandler<ServerErrors>();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ILoggerProvider, LoggedErrorBugs>();
builder.Services.AddHostedService<LoggedErrorFiler>();

var app = builder.Build();

// One server, so pending migrations are applied at startup. Then the built-in admin roles, and the first SuperAdmin(s)
// from Admin__BootstrapEmails.
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<ApiDbContext>().Database.Migrate();
await app.Services.GetRequiredService<AdminAccess>().EnsureRolesAsync();
using (var scope = app.Services.CreateScope())
    await AdminBootstrapper.RunAsync(scope.ServiceProvider, app.Configuration);

app.UseForwardedHeaders();
// A request's unhandled exception: filed under Bugs (ServerErrors), then the usual 500 problem response.
app.UseExceptionHandler();
// Times every request for the admin web's Stats screen.
app.UseAdminServer();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers();
// For the reverse proxy and uptime checks.
app.MapGet("/health", async (ApiDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct) ? Results.Ok(new { status = "ok" }) : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));

app.Run();

namespace SnackShack.Api
{
    public static class RateLimits
    {
        public const string Public = "public";
        public const string Auth = "auth";
    }
}
