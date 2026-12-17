namespace Core;

public class TransactionTicket : Transaction
{
    public Tarif TarifEntree { get; private set; }
    public Paiement? Paiement { get; private set; }

    private TransactionTicket() : base(default) { TarifEntree = new Tarif(); }

    public TransactionTicket(DateTime entree, Tarif tarif) : base(entree)
    {
        TarifEntree = tarif;
    }

    public decimal MontantDu(DateTime date)
    {
        if (PassageEntree == null || date < PassageEntree || Paiement != null || Sortie != null)
            throw new InvalidOperationException("Ticket inutilisable.");
        return CalculateurTarif.Calculer(Entree, date, TarifEntree);
    }

    internal Paiement EnregistrerPaiement(DateTime date, TypePaiement mode)
    {
        Paiement = new Paiement(Numero, date, MontantDu(date), mode);
        return Paiement;
    }
}
