using System.Text.Json;
using GestionBudgetBlazor.Models;

namespace GestionBudgetBlazor.Services
{
    // Stockage de démonstration dans un fichier JSON local (App_Data/mock-users.json).
    // Ne convient pas à la production.
    public class JsonUtilisateurStore : IUtilisateurStore
    {
        private static readonly JsonSerializerOptions OptionsJson = new() { WriteIndented = true };

        private readonly string _chemin;
        private readonly ILogger<JsonUtilisateurStore> _logger;

        // Un seul accès au fichier à la fois : évite les écritures concurrentes qui le corrompraient.
        private readonly SemaphoreSlim _verrou = new(1, 1);

        public JsonUtilisateurStore(string chemin, ILogger<JsonUtilisateurStore> logger)
        {
            _chemin = Path.GetFullPath(chemin);
            _logger = logger;
        }

        public async Task<IReadOnlyList<Utilisateur>> ListerAsync(CancellationToken ct = default)
        {
            await _verrou.WaitAsync(ct);
            try
            {
                return await LireAsync(ct);
            }
            finally
            {
                _verrou.Release();
            }
        }

        public async Task<Utilisateur?> TrouverParIdentifiantAsync(string identifiant, CancellationToken ct = default)
        {
            var utilisateurs = await ListerAsync(ct);
            return utilisateurs.FirstOrDefault(u => Egal(u.Identifiant, identifiant));
        }

        public async Task<bool> AjouterAsync(Utilisateur utilisateur, CancellationToken ct = default)
        {
            await _verrou.WaitAsync(ct);
            try
            {
                var utilisateurs = await LireAsync(ct);

                // Vérification et écriture dans la même section protégée : pas de doublon possible.
                if (utilisateurs.Any(u => Egal(u.Identifiant, utilisateur.Identifiant)
                                       || Egal(u.Email, utilisateur.Email)))
                {
                    return false;
                }

                utilisateurs.Add(utilisateur);
                await EcrireAsync(utilisateurs, ct);
                return true;
            }
            finally
            {
                _verrou.Release();
            }
        }

        private static bool Egal(string a, string b)
        {
            return string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private async Task<List<Utilisateur>> LireAsync(CancellationToken ct)
        {
            // Fichier absent ou vide : première exécution, aucun compte.
            if (!File.Exists(_chemin) || new FileInfo(_chemin).Length == 0)
            {
                return new List<Utilisateur>();
            }

            try
            {
                await using var flux = new FileStream(_chemin, FileMode.Open, FileAccess.Read,
                                                      FileShare.Read, 4096, useAsync: true);
                var liste = await JsonSerializer.DeserializeAsync<List<Utilisateur>>(flux, OptionsJson, ct);
                return liste ?? new List<Utilisateur>();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // Fichier illisible ou corrompu : on signale l'erreur et on n'écrase rien.
                _logger.LogError(ex, "Lecture impossible du fichier des utilisateurs {Chemin}.", _chemin);
                throw new StockageUtilisateursException("Impossible de lire le fichier des utilisateurs.", ex);
            }
        }

        private async Task EcrireAsync(List<Utilisateur> utilisateurs, CancellationToken ct)
        {
            var temporaire = _chemin + ".tmp";

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_chemin)!);

                // Écriture dans un fichier temporaire puis remplacement : le fichier réel
                // n'est jamais laissé à moitié écrit.
                await using (var flux = new FileStream(temporaire, FileMode.Create, FileAccess.Write,
                                                       FileShare.None, 4096, useAsync: true))
                {
                    await JsonSerializer.SerializeAsync(flux, utilisateurs, OptionsJson, ct);
                }

                File.Move(temporaire, _chemin, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
            {
                _logger.LogError(ex, "Écriture impossible du fichier des utilisateurs {Chemin}.", _chemin);
                throw new StockageUtilisateursException("Impossible d'enregistrer le fichier des utilisateurs.", ex);
            }
        }
    }
}