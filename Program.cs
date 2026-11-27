using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

using ProjetCitoyens.Components;
using ProjetCitoyens.Services;
using ProjetCitoyens.Models;
using ProjetCitoyens.Data;
using ProjetCitoyens.ViewModels;
using ProjetCitoyens.Services.Activities;
using ProjetCitoyens.Services.Activities.ActivityCreation;
using ProjetCitoyens.Services.Activities.DTOs.Activity;
using ProjetCitoyens.Services.Email;
using ProjetCitoyens.Services.Email.Tokens;
using ProjetCitoyens.Services.Auth;
using ProjetCitoyens.Services.Activities.ServicesInscription;
using ProjetCitoyens.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/admin/login";
        options.AccessDeniedPath = "/admin/acces-refuse";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.PeutApprouver, p =>
        p.RequireRole(Roles.Moderateur, Roles.Gestionnaire, Roles.SuperAdmin));

    options.AddPolicy(Policies.PeutGererActivites, p =>
        p.RequireRole(Roles.Gestionnaire, Roles.SuperAdmin));

    options.AddPolicy(Policies.PeutSupprimer, p =>
        p.RequireRole(Roles.SuperAdmin));
});
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IEmailSendingService, EmailSendingService>();
builder.Services.AddScoped<IInscriptionVerificationTokenService, InscriptionVerificationTokenService>();
builder.Services.AddDataProtection();

builder.Services.AddScoped<IActivityRequestVerificationTokenService, ActivityRequestVerificationTokenService>();

builder.Services.AddScoped<IEmailVerificationService, EmailVerificationService>();
builder.Services.AddScoped<IActivityRequestService, ActivityRequestService>();
builder.Services.AddScoped<ContactFormVM>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ActivityReminderService>();
builder.Services.AddScoped<IActivityApprovalService, ActivityApprovalService>();

builder.Services.AddHostedService<ActivityReminderWorker>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
    ));
builder.Services.AddScoped<IActivityFileStorageService, ActivityFileStorageService>();
builder.Services.AddScoped<IInscriptionService, InscriptionService>();
// Add services to the container.
builder.Services.AddScoped<IActiviteService, ActiviteService>();
//builder.Services.AddScoped<IInscriptionService, InscriptionService>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<SQLService>();

// Nominatim requires an identifying User-Agent, or it may block the requests.
builder.Services.AddHttpClient<IGeocodingService, NominatimGeocodingService>(c =>
{
    c.BaseAddress = new Uri("https://nominatim.openstreetmap.org/");
    c.DefaultRequestHeaders.UserAgent.ParseAdd("ProjetCitoyensTR/1.0 (ton.courriel@cegeptr.qc.ca)");
});

var app = builder.Build();
var opts = app.Services
    .GetRequiredService<Microsoft.Extensions.Options.IOptions<Microsoft.AspNetCore.Authorization.AuthorizationOptions>>()
    .Value;
Console.WriteLine("### NOUVEAU Program.cs | PeutApprouver = " +
    (opts.GetPolicy(Policies.PeutApprouver) is null ? "MANQUANTE" : "OK"));

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();


// ===============================
// CONNEXION ADMIN
// ===============================

app.MapPost("/admin/connexion", async (
    HttpContext httpContext,
    IAuthService authService) =>
{
    var form = await httpContext.Request.ReadFormAsync();

    var identifiant = form["Identifiant"].ToString();
    var motDePasse = form["MotDePasse"].ToString();

    var resultat = await authService.LoginAsync(
        identifiant,
        motDePasse);

    if (!resultat.Success || resultat.Utilisateur is null)
    {
        return Results.Redirect("/admin/login?error=1");
    }

    var utilisateur = resultat.Utilisateur;

    var claims = new List<Claim>
    {
        new(ClaimTypes.Name, utilisateur.Identifiant),
        new(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
        new(ClaimTypes.Role, utilisateur.Role)
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    var principal = new ClaimsPrincipal(identity);

    var seSouvenir = form["SeSouvenir"] == "true";

    await httpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        new AuthenticationProperties
        {
            IsPersistent = seSouvenir
        });

    return Results.Redirect("/admin");
}).DisableAntiforgery();


app.MapGet("/admin/logout", async (HttpContext httpContext) =>
{
    await httpContext.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Redirect("/admin/login");
});


// ===============================
// RAZOR COMPONENTS
// ===============================

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


// ===============================
// ADMIN PAR DÉFAUT
// ===============================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var mdpInitial = builder.Configuration["AdminInitial:MotDePasse"];

    if (!await db.Utilisateurs.AnyAsync() && !string.IsNullOrWhiteSpace(mdpInitial))
    {
        db.Utilisateurs.Add(new Utilisateur
        {
            Identifiant = "admin@v3r.net",
            MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(mdpInitial),
            Role = "Gestionnaire"
        });
        await db.SaveChangesAsync();
    }
}

app.Run();