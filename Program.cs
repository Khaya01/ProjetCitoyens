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
using ProjetCitoyens.Services.Email;
using ProjetCitoyens.Services.Email.Tokens;
using ProjetCitoyens.Services.Auth;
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

builder.Services.AddScoped<
    IActivityRequestVerificationTokenService,
    ActivityRequestVerificationTokenService>();

builder.Services.AddScoped<IEmailSendingService, EmailSendingService>();
builder.Services.AddScoped<IActivityRequestService, ActivityService>();
builder.Services.AddScoped<IEmailVerificationService, EmailVerificationService>();
builder.Services.AddScoped<IActivityApprovalService, ActivityApprovalService>();
builder.Services.AddScoped<ContactFormVM>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
    ));
builder.Services.AddScoped<IInscriptionService, InscriptionService>();
// Add services to the container.
builder.Services.AddScoped<IActiviteService, ActiviteService>();
//builder.Services.AddScoped<IInscriptionService, InscriptionService>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<SQLService>();

var app = builder.Build();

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

    var resultat = await authService.LoginAsync(identifiant, motDePasse);

    // Échec : on retourne à la page de connexion avec le message d'erreur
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
        new AuthenticationProperties { IsPersistent = seSouvenir });

    // Succès : un Moderateur va directement aux demandes, les autres au tableau de bord
    return utilisateur.Role == Roles.Moderateur
        ? Results.Redirect("/admin/demandes")
        : Results.Redirect("/admin");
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
// ADMIN 
// ===============================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var mdpInitial = builder.Configuration["AdminInitial:MotDePasse"];

    if (!await db.Utilisateurs.AnyAsync() && !string.IsNullOrWhiteSpace(mdpInitial))
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(mdpInitial);

        db.Utilisateurs.AddRange(
            new Utilisateur { Identifiant = "super@v3r.net",      MotDePasseHash = hash, Role = Roles.SuperAdmin },
            new Utilisateur { Identifiant = "gestion@v3r.net",    MotDePasseHash = hash, Role = Roles.Gestionnaire },
            new Utilisateur { Identifiant = "moderateur@v3r.net", MotDePasseHash = hash, Role = Roles.Moderateur });

        await db.SaveChangesAsync();
    }
}



app.Run();