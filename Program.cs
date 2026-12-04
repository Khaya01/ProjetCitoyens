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
using System.Text;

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

    options.AddPolicy(Policies.PeutValiderPropositions, p =>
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
builder.Services.AddScoped<IListeAttenteService, ListeAttenteService>();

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
    c.DefaultRequestHeaders.UserAgent.ParseAdd("ProjetCitoyensTR/1.0 (Rokhaya.Diagne.01@edu.cegeptr.qc.ca)");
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
    IAuthService authService,
    Microsoft.AspNetCore.Antiforgery.IAntiforgery antiforgery) =>
{
    if (!await antiforgery.IsRequestValidAsync(httpContext))
        return Results.Redirect("/admin/login?error=1");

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
});


app.MapGet("/admin/logout", async (HttpContext httpContext) =>
{
    await httpContext.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Redirect("/admin/login");
});

// ===============================
// EXPORTS CSV
// ===============================

app.MapGet("/admin/export/activites", async (IActiviteService svc) =>
{
    var activites = await svc.GetAllActiviteAsync();

    var lignes = new List<string[]>
    {
        new[] { "ID", "Titre", "Date", "Lieu", "Capacité", "Inscrits", "Places restantes", "Statut" }
    };

    foreach (var a in activites.Where(x => x != null))
    {
        var inscrits = a!.Inscriptions.Count(i =>
            i.Statut == StatutInscription.Confirmee.ToString());

        lignes.Add(new[]
        {
            a.Id.ToString(),
            a.Titre,
            a.DateHeure.ToString("yyyy-MM-dd HH:mm"),
            a.Location,
            a.CapaciteMax.ToString(),
            inscrits.ToString(),
            svc.CalculerPlacesRestantes(a).ToString(),
            a.Statut.ToString()
        });
    }

    return FichierCsv($"activites_{DateTime.Now:yyyyMMdd}.csv", lignes);
}).RequireAuthorization(Policies.PeutGererActivites);

app.MapGet("/admin/export/inscrits/{id:int}", async (int id, IActiviteService svc) =>
{
    var activite = await svc.GetByIdAsync(id);
    if (activite is null)
        return Results.NotFound();

    var citoyens = await svc.GetListInscriptionActiviteAsync(id) ?? new List<Citoyen>();

    var lignes = new List<string[]>
    {
        new[] { "ID", "Prénom", "Nom", "Courriel" }
    };

    foreach (var c in citoyens)
        lignes.Add(new[] { c.Id.ToString(), c.Prenom, c.Nom, c.Courriel });

    return FichierCsv($"inscrits_activite_{id}.csv", lignes);
}).RequireAuthorization(Policies.PeutApprouver);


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

static string Csv(string? valeur)
{
    valeur ??= "";
    // Protège contre les formules Excel (=, +, -, @)
    if (valeur.Length > 0 && "=+-@".Contains(valeur[0]))
        valeur = "'" + valeur;
    return "\"" + valeur.Replace("\"", "\"\"") + "\"";
}

static IResult FichierCsv(string nom, IEnumerable<string[]> lignes)
{
    var sb = new StringBuilder();
    foreach (var l in lignes)
        sb.AppendLine(string.Join(";", l.Select(Csv)));

    // BOM UTF-8 pour que Excel affiche bien les accents
    var bytes = new UTF8Encoding(true).GetPreamble()
        .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
        .ToArray();

    return Results.File(bytes, "text/csv; charset=utf-8", nom);
}

app.MapGet("/admin/export/attente/{id:int}", async (int id, IListeAttenteService svc) =>
{
    var liste = await svc.ObtenirAsync(id);

    var lignes = new List<string[]>
    {
        new[] { "Position", "Prénom", "Nom", "Courriel", "Inscrit le" }
    };

    for (var i = 0; i < liste.Count; i++)
    {
        var l = liste[i];
        lignes.Add(new[]
        {
            (i + 1).ToString(),
            l.Prenom,
            l.Nom,
            l.Courriel,
            l.CreeLeUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
        });
    }

    return FichierCsv($"attente_activite_{id}.csv", lignes);
}).RequireAuthorization(Policies.PeutApprouver);

app.Run();