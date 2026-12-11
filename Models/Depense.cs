using System.ComponentModel.DataAnnotations;

namespace GestionBudgetBlazor.Models
{
    // Représente une dépense enregistrée.
    public class Depense
    {
        // Identifiant unique.
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100, ErrorMessage = "100 caractères maximum.")]
        public string Nom { get; set; } = string.Empty;

        // Range avec des nombres (et non des textes) évite l'erreur de culture rencontrée plus tôt.
        [Range(0.01, 999999999, ErrorMessage = "Le montant doit être supérieur à zéro.")]
        public decimal Montant { get; set; }

        [Required(ErrorMessage = "La catégorie est obligatoire.")]
        public string Categorie { get; set; } = string.Empty;

        public DateTime Date { get; set; } = DateTime.Now;
    }
}