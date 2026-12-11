using GestionBudgetBlazor.Models;

namespace GestionBudgetBlazor.Services
{
    // Abstraction du stockage des comptes : remplaçable plus tard par une vraie base de données.
    public interface IUtilisateurStore
    {
        Task<IReadOnlyList<Utilisateur>> ListerAsync(CancellationToken ct = default);

        Task<Utilisateur?> TrouverParIdentifiantAsync(string identifiant, CancellationToken ct = default);

        // Retourne false (sans rien écrire) si l'identifiant ou l'e-mail existe déjà.
        Task<bool> AjouterAsync(Utilisateur utilisateur, CancellationToken ct = default);
    }

    // Erreur de lecture ou d'écriture du stockage.
    public class StockageUtilisateursException : Exception
    {
        public StockageUtilisateursException(string message, Exception? inner = null)
            : base(message, inner)
        {
        }
    }
}