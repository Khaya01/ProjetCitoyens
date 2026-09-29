using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Components;
using ProjetCitoyens.Services;
using ProjetCitoyens.Models;
using ProjetCitoyens.Data;
using ProjetCitoyens.ViewModels;
using ProjetCitoyens.Services.Activities;
using ProjetCitoyens.Services.Email;
using ProjetCitoyens.Services.Email.Tokens;
using ProjetCitoyens.Services.Auth;




var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<
    IActivityRequestVerificationTokenService,
    ActivityRequestVerificationTokenService>();

builder.Services.AddScoped<IEmailSendingService, EmailSendingService>();
builder.Services.AddScoped<IActivityRequestService, ActivityService>();
builder.Services.AddScoped<IEmailVerificationService, EmailVerificationService>();
builder.Services.AddScoped<ContactFormVM>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
    ));

// Add services to the container.
builder.Services.AddScoped<IActiviteService, ActiviteService>();
builder.Services.AddScoped<IInscriptionService, InscriptionService>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// seed pour le admin si sest vide
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!await db.Utilisateurs.AnyAsync())
    {
        db.Utilisateurs.Add(new Utilisateur
        {
            Identifiant = "admin@v3r.net",
            MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Secret1234!"),
            Role = "Gestionnaire"
        });

        await db.SaveChangesAsync();
    }
}

app.Run();