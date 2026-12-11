namespace GestionBudgetBlazor.Models
{
    // Représente le budget du mois : revenu + liste des dépenses.
    public class BudgetMensuel
    {
        public decimal RevenuMensuel { get; set; }

        public List<Depense> Depenses { get; set; } = new();

        // Propriétés calculées : elles sont recalculées à chaque lecture.
        public decimal TotalDepenses => Depenses.Sum(d => d.Montant);

        public decimal ResteBudget => RevenuMensuel - TotalDepenses;
    }
}