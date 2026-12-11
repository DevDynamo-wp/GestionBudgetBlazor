using System.Threading.RateLimiting;
using GestionBudgetBlazor.Components;
using GestionBudgetBlazor.Endpoints;
using GestionBudgetBlazor.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddRadzenComponents();
builder.Services.AddSingleton<BudgetService>();

// --- Authentification de démonstration (stockage JSON local, pas pour la production) ---
builder.Services.AddSingleton<IUtilisateurStore>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    return new JsonUtilisateurStore(
        Path.Combine(env.ContentRootPath, "App_Data", "mock-users.json"),
        sp.GetRequiredService<ILogger<JsonUtilisateurStore>>());
});
builder.Services.AddSingleton<ServiceAuthentification>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/connexion";
        options.AccessDeniedPath = "/acces-refuse";
        options.ReturnUrlParameter = "retour";
        options.Cookie.Name = "GestionBudget.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Limite les tentatives de connexion (10 par minute et par adresse IP).
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(AuthEndpoints.PolitiqueLimiteConnexion, http =>
        RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "inconnu",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

var app = builder.Build();

// Compte administrateur de démonstration : lu dans la configuration locale
// (User Secrets ou variables d'environnement), jamais dans un fichier versionné.
{
    var journal = app.Services.GetRequiredService<ILogger<Program>>();
    var adminIdentifiant = app.Configuration["Admin:Identifiant"];
    var adminEmail = app.Configuration["Admin:Email"];
    var adminMotDePasse = app.Configuration["Admin:MotDePasse"];

    if (string.IsNullOrWhiteSpace(adminIdentifiant)
        || string.IsNullOrWhiteSpace(adminEmail)
        || string.IsNullOrEmpty(adminMotDePasse))
    {
        journal.LogWarning("Aucun administrateur configuré (Admin:Identifiant, Admin:Email, Admin:MotDePasse) : le back-office restera inaccessible.");
    }
    else
    {
        try
        {
            var auth = app.Services.GetRequiredService<ServiceAuthentification>();
            var resultat = await auth.AssurerAdministrateurAsync(adminIdentifiant, adminEmail, adminMotDePasse);
            journal.LogInformation("Compte administrateur : {Resultat}.", resultat);
        }
        catch (StockageUtilisateursException ex)
        {
            journal.LogError(ex, "Impossible de préparer le compte administrateur.");
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapAuthEndpoints();

app.Run();