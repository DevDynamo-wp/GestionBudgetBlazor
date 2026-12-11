using GestionBudgetBlazor.Models;

namespace GestionBudgetBlazor.Services
{
    // Gère le budget en mémoire (sans base de données pour le moment).
    public class BudgetService
    {
        // Le budget, avec quelques données de départ pour tester le dashboard.
        private readonly BudgetMensuel _budget = new()
        {
            RevenuMensuel = 250000m
        };

        // Prochain identifiant disponible.
        private int _prochainId = 1;

        public BudgetService()
        {
            // Données de test (à supprimer plus tard).
            AjouterDepense(new Depense { Nom = "Loyer", Montant = 80000m, Categorie = "Logement" });
            AjouterDepense(new Depense { Nom = "Transport", Montant = 20000m, Categorie = "Déplacement" });
            AjouterDepense(new Depense { Nom = "Repas", Montant = 30000m, Categorie = "Alimentation" });
        }

        // Retourne le budget complet.
        public BudgetMensuel ObtenirBudget()
        {
            return _budget;
        }

        // Modifie le revenu mensuel.
        public void ModifierRevenu(decimal nouveauRevenu)
        {
            _budget.RevenuMensuel = nouveauRevenu;
        }

        // Ajoute une dépense et lui attribue un identifiant.
        public void AjouterDepense(Depense depense)
        {
            depense.Id = _prochainId++;
            _budget.Depenses.Add(depense);
        }

        // Modifie une dépense et lui attribue un identifiant.
        public void ModifierDepense(Depense depense)
        {
            var existante = _budget.Depenses.FirstOrDefault(d => d.Id == depense.Id);

            if (existante != null)
            {
                existante.Nom = depense.Nom;
                existante.Categorie = depense.Categorie;
                existante.Montant = depense.Montant;
                // existante.Date = depense.Date;  // si tu as une date
            }
        }

        // Supprime une dépense à partir de son identifiant.
        public bool SupprimerDepense(int id)
        {
            Depense? depense = _budget.Depenses.Find(d => d.Id == id);

            if (depense == null)
            {
                return false;
            }

            _budget.Depenses.Remove(depense);
            return true;
        }
    }
}