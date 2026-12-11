using GestionBudgetBlazor.Models;
using GestionBudgetBlazor.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace GestionBudgetBlazor.Endpoints
{
    // Connexion et déconnexion : elles doivent être de vraies requêtes HTTP pour pouvoir
    // poser ou supprimer le cookie (impossible depuis un composant interactif).
    public static class AuthEndpoints
    {
        public const string PolitiqueLimiteConnexion = "connexion";

        public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var groupe = app.MapGroup("/auth");

            // Les paramètres [FromForm] activent la validation du jeton antiforgery.
            groupe.MapPost("/connexion", async (
                HttpContext http,
                ServiceAuthentification auth,
                [FromForm] string? identifiant,
                [FromForm] string? motDePasse,
                [FromForm] string? retour) =>
            {
                if (string.IsNullOrWhiteSpace(identifiant) || string.IsNullOrEmpty(motDePasse))
                {
                    return Results.LocalRedirect(UrlConnexion("invalide", retour));
                }

                Utilisateur? utilisateur;
                try
                {
                    utilisateur = await auth.VerifierIdentifiantsAsync(identifiant, motDePasse, http.RequestAborted);
                }
                catch (StockageUtilisateursException)
                {
                    return Results.LocalRedirect(UrlConnexion("stockage", retour));
                }

                // Même message que l'identifiant soit inconnu ou le mot de passe faux.
                if (utilisateur is null)
                {
                    return Results.LocalRedirect(UrlConnexion("invalide", retour));
                }

                await http.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    ClaimsUtilisateur.CreerPrincipal(utilisateur, CookieAuthenticationDefaults.AuthenticationScheme),
                    new AuthenticationProperties { IsPersistent = false });

                return Results.LocalRedirect(EstUrlLocale(retour) ? retour! : "/");
            })
            .RequireRateLimiting(PolitiqueLimiteConnexion);

            // Ce point d'entrée ne lit aucun champ de formulaire : le jeton antiforgery est donc
            // vérifié explicitement, pour qu'un site tiers ne puisse pas déconnecter l'utilisateur.
            groupe.MapPost("/deconnexion", async (HttpContext http, IAntiforgery antiforgery) =>
            {
                try
                {
                    await antiforgery.ValidateRequestAsync(http);
                }
                catch (AntiforgeryValidationException)
                {
                    return Results.BadRequest();
                }

                await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return Results.LocalRedirect("/");
            });

            return app;
        }

        // Refuse les URL externes (//site.com, http://...) pour éviter une redirection ouverte.
        public static bool EstUrlLocale(string? url)
        {
            return !string.IsNullOrEmpty(url)
                && url[0] == '/'
                && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'))
                && !url.Any(char.IsControl);
        }

        private static string UrlConnexion(string erreur, string? retour)
        {
            var url = $"/connexion?erreur={erreur}";

            if (EstUrlLocale(retour))
            {
                url += "&retour=" + Uri.EscapeDataString(retour!);
            }

            return url;
        }
    }
}