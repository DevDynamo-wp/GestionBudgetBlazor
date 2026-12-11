namespace GestionBudgetBlazor.Models
{
    // Rôles disponibles dans l'application.
    public static class RolesUtilisateur
    {
        public const string Admin = "Admin";
        public const string Membre = "Membre";
    }

    // Compte enregistré dans App_Data/mock-users.json.
    public class Utilisateur
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Identifiant { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Hash produit par PasswordHasher : jamais le mot de passe en clair.
        public string MotDePasseHash { get; set; } = string.Empty;

        public string Role { get; set; } = RolesUtilisateur.Membre;

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    }
}