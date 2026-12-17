namespace Core;

public class Stationnement : BaseEntity, IAggregateRoot
{
    public const int Capacite = 100;
    public int Presents { get; private set; }
    public int PlacesLibres => Capacite - Presents;
    public Barriere Entree { get; private set; } = new();
    public Barriere Sortie { get; private set; } = new();
    public Tarif TarifActuel { get; private set; } = new();

    internal void ModifierTarif(Tarif tarif)
    {
        TarifActuel = tarif;
    }

    internal void AutoriserEntree(Transaction sejour)
    {
        if (PlacesLibres == 0)
            throw new InvalidOperationException("Stationnement complet.");
        Entree.Lever(sejour);
    }

    public bool ConfirmerEntree(DateTime date)
    {
        if (Entree.Autorisation == null)
            return false;

        Entree.Autorisation.Entrer(date);
        Presents++;
        Entree.Fermer();
        return true;
    }

    public bool ConfirmerSortie(DateTime date)
    {
        Transaction? sejour = Sortie.Autorisation;
        if (sejour == null)
            return false;

        if (sejour is TransactionTicket ticket && date < ticket.Paiement?.Date)
            throw new InvalidOperationException("Le passage précède le paiement.");

        sejour.Sortir(date);
        Presents--;
        Sortie.Fermer();
        return true;
    }
}
