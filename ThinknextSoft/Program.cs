using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ThinknextSoft;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== Add DB Context =====
builder.Services.AddDbContext<AppDbcontext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout(180)
    )
);

builder.Services.AddDbContext<BgietDbcontext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("bgietconnection"))
);

// ===== Session + Cookies =====
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    //options.IdleTimeout = TimeSpan.FromDays(1);
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // For dev, true for production
    options.Cookie.Name = ".ThinknextSoft.Session";
    options.Cookie.MaxAge = TimeSpan.FromDays(1);
});

// ===== Authentication (Cookie) =====
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Login"; // Redirect to login if not authenticated
        options.LogoutPath = "/Home/Logout";
        options.ExpireTimeSpan = TimeSpan.FromDays(1);
        options.SlidingExpiration = true;
        options.AccessDeniedPath = "/Home/AccessDenied";
    });

// ===== Services =====
builder.Services.AddSingleton<EmailService>();
builder.Services.AddHttpClient<SmsService>();
builder.Services.AddScoped<LetterGeneratorService>();
builder.Services.AddControllersWithViews(options =>
{
    var policy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    // AUTH FIRST (IMPORTANT ORDER)
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(policy));

    // TIME FILTER
    options.Filters.Add<TimeAccessFilter>();
});
var app = builder.Build();

// ===== Middleware (correct order) =====
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name.EndsWith(".docx"))
        {
            ctx.Context.Response.Headers["Cache-Control"] = "no-cache";
        }
    }
});
app.UseAuthentication();   //  Cookie auth
app.UseAuthorization();



// ===== Default route =====
app.MapControllerRoute(
    name: "default",
//pattern: "{controller=certificatestuden}/{action=Certificate}/{id?}"
pattern: "{controller=Home}/{action=Login}/{id?}"

);

app.Run();
