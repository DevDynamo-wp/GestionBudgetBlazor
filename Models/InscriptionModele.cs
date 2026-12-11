using System.ComponentModel.DataAnnotations;

namespace GestionBudgetBlazor.Models
{
    // Données saisies dans le formulaire d'inscription.
    // Les mêmes règles sont revalidées côté serveur par ServiceAuthentification.
    public class InscriptionModele
    {
        [Required(ErrorMessage = "L'identifiant est obligatoire.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "L'identifiant doit contenir entre 3 et 30 caractères.")]
        [RegularExpression(@"^[A-Za-z0-9._-]+\z", ErrorMessage = "Lettres, chiffres, point, tiret et underscore uniquement.")]
        public string Identifiant { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        [StringLength(254, ErrorMessage = "L'adresse e-mail est trop longue.")]
        [EmailAddress(ErrorMessage = "L'adresse e-mail n'est pas valide.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir entre 8 et 128 caractères.")]
        public string MotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez confirmer le mot de passe.")]
        [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmationMotDePasse { get; set; } = string.Empty;
    }
}