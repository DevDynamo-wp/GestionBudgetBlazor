namespace GestionBudgetBlazor.Models
{
    // Vue d'un utilisateur destinée à l'interface : volontairement sans mot de passe ni hash.
    public record UtilisateurResume(string Identifiant, string Email, string Role);
}