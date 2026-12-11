using System.Security.Claims;
using GestionBudgetBlazor.Models;

namespace GestionBudgetBlazor.Services
{
    public static class ClaimsUtilisateur
    {
        // Construit l'identité stockée dans le cookie : jamais de mot de passe ni de hash.
        public static ClaimsPrincipal CreerPrincipal(Utilisateur utilisateur, string schema)
        {
            var identite = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
                new Claim(ClaimTypes.Name, utilisateur.Identifiant),
                new Claim(ClaimTypes.Email, utilisateur.Email),
                new Claim(ClaimTypes.Role, utilisateur.Role)
            }, schema);

            return new ClaimsPrincipal(identite);
        }
    }
}