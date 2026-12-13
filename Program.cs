using System.Net;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
string strData = Path.GetFullPath(builder.Configuration["Loans:DataPath"] ?? "data");
Directory.CreateDirectory(strData);

builder.Services.AddDbContext<LoanDatabase>(options =>
    options.UseSqlite(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(strData, "loans.db"),
        ForeignKeys = true
    }.ConnectionString));
builder.Services.AddDataProtection()
    .SetApplicationName("SERC Equipment Loans")
    .PersistKeysToFileSystem(Directory.CreateDirectory(Path.Combine(strData, "keys")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 12;//this sets the password length to 12 characters
    options.Lockout.MaxFailedAccessAttempts = 5;//This limits users to 5 consecutive failed attempts to login
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);//this makes users wait 5 minutes after the lockout
}).AddEntityFrameworkStores<LoanDatabase>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/SignIn";
    options.AccessDeniedPath = "/Denied";
    options.Cookie.Name = "__Host-SercLoans";
    options.Cookie.Path = "/";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(20);//this makes sure that every cookie only lasts 20 minutes
    options.SlidingExpiration = false;//this makes sure that the 20 minute period does not renew if you are still signed in
});
builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = CookieSecurePolicy.Always);
builder.Services.AddRazorPages();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("AccountForms", context =>
        RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1) }));
});
builder.Services.AddScoped<LoanStore>();

// Use either an explicitly trusted proxy IP or a private listener behind an HTTPS-only edge.
string? strProxy = builder.Configuration["Loans:TrustedProxy"];
bool bHttpsEdge = builder.Configuration.GetValue<bool>("Loans:HttpsEdge");
if (strProxy != null)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedProto;
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
        options.KnownProxies.Add(IPAddress.Parse(strProxy));
    });
}

WebApplication app = builder.Build();
if (strProxy != null)
    app.UseForwardedHeaders();
if (bHttpsEdge)
{
    app.Use((context, next) =>
    {
        context.Request.Scheme = "https";
        return next(context);
    });
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Problem");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    context.Response.Headers.ContentSecurityPolicy =
        "default-src 'self'; base-uri 'none'; frame-ancestors 'none'; form-action 'self'";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    await next();
});
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

using (IServiceScope scope = app.Services.CreateScope())
{
    bool bLocalSetup = app.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("Loans:LocalSetup");
    await AccountSetup.Initialise(scope.ServiceProvider, builder.Configuration, bLocalSetup);
}
await app.RunAsync();
