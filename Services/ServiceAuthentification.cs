using System.ComponentModel.DataAnnotations;
using GestionBudgetBlazor.Models;
using Microsoft.AspNetCore.Identity;

namespace GestionBudgetBlazor.Services
{
    public enum ResultatInscription
    {
        Succes,
        DonneesInvalides,
        DejaUtilise
    }

    // Inscription, vérification des identifiants et liste des comptes.
    public class ServiceAuthentification
    {
        private readonly IUtilisateurStore _store;
        private readonly PasswordHasher<Utilisateur> _hasher = new();

        // Hash factice : permet de dépenser le même temps de calcul quand l'identifiant n'existe pas,
        // pour ne pas révéler par la durée de réponse quels identifiants existent.
        private readonly Utilisateur _utilisateurFactice = new();
        private readonly string _hashFactice;

        public ServiceAuthentification(IUtilisateurStore store)
        {
            _store = store;
            _hashFactice = _hasher.HashPassword(_utilisateurFactice, Guid.NewGuid().ToString("N"));
        }

        // Crée un compte "Membre" après revalidation côté serveur.
        public Task<ResultatInscription> InscrireAsync(InscriptionModele modele, CancellationToken ct = default)
        {
            return CreerAsync(modele, RolesUtilisateur.Membre, ct);
        }

        // Crée le compte administrateur de démonstration s'il n'existe pas encore.
        // Les valeurs viennent de la configuration locale (User Secrets / variables d'environnement).
        public Task<ResultatInscription> AssurerAdministrateurAsync(
            string identifiant, string email, string motDePasse, CancellationToken ct = default)
        {
            var modele = new InscriptionModele
            {
                Identifiant = identifiant,
                Email = email,
                MotDePasse = motDePasse,
                ConfirmationMotDePasse = motDePasse
            };

            return CreerAsync(modele, RolesUtilisateur.Admin, ct);
        }

        // Retourne l'utilisateur si les identifiants sont corrects, sinon null (sans dire pourquoi).
        public async Task<Utilisateur?> VerifierIdentifiantsAsync(
            string identifiant, string motDePasse, CancellationToken ct = default)
        {
            var utilisateur = await _store.TrouverParIdentifiantAsync(identifiant, ct);

            if (utilisateur is null)
            {
                _hasher.VerifyHashedPassword(_utilisateurFactice, _hashFactice, motDePasse);
                return null;
            }

            var resultat = _hasher.VerifyHashedPassword(utilisateur, utilisateur.MotDePasseHash, motDePasse);

            return resultat == PasswordVerificationResult.Failed ? null : utilisateur;
        }

        // Liste destinée à l'interface : ni mot de passe ni hash.
        public async Task<IReadOnlyList<UtilisateurResume>> ListerResumesAsync(CancellationToken ct = default)
        {
            var utilisateurs = await _store.ListerAsync(ct);

            return utilisateurs
                .OrderBy(u => u.Identifiant, StringComparer.OrdinalIgnoreCase)
                .Select(u => new UtilisateurResume(u.Identifiant, u.Email, u.Role))
                .ToList();
        }

        private async Task<ResultatInscription> CreerAsync(InscriptionModele modele, string role, CancellationToken ct)
        {
            var erreurs = new List<ValidationResult>();
            if (!Validator.TryValidateObject(modele, new ValidationContext(modele), erreurs, validateAllProperties: true))
            {
                return ResultatInscription.DonneesInvalides;
            }

            var utilisateur = new Utilisateur
            {
                Identifiant = modele.Identifiant.Trim(),
                Email = modele.Email.Trim().ToLowerInvariant(),
                Role = role
            };
            utilisateur.MotDePasseHash = _hasher.HashPassword(utilisateur, modele.MotDePasse);

            return await _store.AjouterAsync(utilisateur, ct)
                ? ResultatInscription.Succes
                : ResultatInscription.DejaUtilise;
        }
    }
}