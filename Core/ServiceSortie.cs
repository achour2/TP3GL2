namespace Core;

public interface IServiceSortie
{
    decimal VerifierTicket(Guid numero, DateTime date);
    Paiement? Payer(Guid numero, DateTime date, TypePaiement mode);
    void PresenterCarte(string numero, DateTime date);
    bool ConfirmerPassage(DateTime date);
}

public class ServiceSortie : IServiceSortie
{
    private readonly Stationnement parking;
    private readonly IDepotSejours depot;
    private readonly ISystemePaiement terminal;

    public ServiceSortie(Stationnement parking, IDepotSejours depot, ISystemePaiement terminal)
    {
        this.parking = parking;
        this.depot = depot;
        this.terminal = terminal;
    }

    private TransactionTicket TrouverTicket(Guid numero)
    {
        return depot.ChercherTicket(numero)
            ?? throw new InvalidOperationException("Ticket inconnu.");
    }

    public decimal VerifierTicket(Guid numero, DateTime date)
    {
        return TrouverTicket(numero).MontantDu(date);
    }

    public Paiement? Payer(Guid numero, DateTime date, TypePaiement mode)
    {
        if (parking.Sortie.Ouverte)
            throw new InvalidOperationException("Sortie occupée.");

        TransactionTicket ticket = TrouverTicket(numero);
        decimal montant = ticket.MontantDu(date);
        if (!terminal.Autoriser(montant, mode))
            return null;

        Paiement paiement = ticket.EnregistrerPaiement(date, mode);
        parking.Sortie.Lever(ticket);
        depot.Enregistrer();
        return paiement;
    }

    public void PresenterCarte(string numero, DateTime date)
    {
        Abonnement? carte = depot.ChercherCarte(numero);
        if (carte == null)
            throw new InvalidOperationException("Carte inconnue.");
        if (!carte.EstValide(date))
            throw new InvalidOperationException("Carte expirée.");

        var sejour = depot.SejourOuvert(numero);
        if (sejour == null || sejour.PassageEntree == null || date < sejour.PassageEntree)
            throw new InvalidOperationException("Aucune entrée correspondante.");

        parking.Sortie.Lever(sejour);
        depot.Enregistrer();
    }

    public bool ConfirmerPassage(DateTime date)
    {
        if (!parking.ConfirmerSortie(date))
            return false;
        depot.Enregistrer();
        return true;
    }
}
