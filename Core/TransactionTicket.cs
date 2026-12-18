namespace Core;

public class TransactionTicket : Transaction
{
    public Tarif TarifEntree { get; private set; }
    public Paiement? Paiement { get; private set; }

    /// <summary>Prépare une instance qu’EF Core complète avec les données du ticket enregistré.</summary>
    private TransactionTicket() : base(default) { TarifEntree = new Tarif(); }

    /// <summary>Conserve le tarif en vigueur lors de l’émission du ticket pour le calcul à la sortie.</summary>
    public TransactionTicket(DateTime entree, Tarif tarif) : base(entree)
    {
        TarifEntree = tarif;
    }

    /// <summary>Vérifie que le ticket a servi à entrer et reste impayé, puis calcule le prix du séjour.</summary>
    public decimal MontantDu(DateTime date)
    {
        if (PassageEntree == null || date < PassageEntree || Paiement != null || Sortie != null)
            throw new InvalidOperationException("Ticket inutilisable.");
        return CalculateurTarif.Calculer(Entree, date, TarifEntree);
    }

    /// <summary>Rattache le paiement accepté au ticket pour empêcher une seconde facturation.</summary>
    internal Paiement EnregistrerPaiement(DateTime date, TypePaiement mode)
    {
        Paiement = new Paiement(Numero, date, MontantDu(date), mode);
        return Paiement;
    }
}
