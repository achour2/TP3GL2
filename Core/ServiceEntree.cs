namespace Core;

public interface IServiceEntree
{
    TransactionTicket DemanderTicket(DateTime date);
    TransactionAbonnement PresenterCarte(string numero, DateTime date);
    bool ConfirmerPassage(DateTime date);
}

public class ServiceEntree : IServiceEntree
{
    private readonly Stationnement parking;
    private readonly IDepotSejours depot;

    public ServiceEntree(Stationnement parking, IDepotSejours depot)
    {
        this.parking = parking;
        this.depot = depot;
    }

    public TransactionTicket DemanderTicket(DateTime date)
    {
        var ticket = new TransactionTicket(date, parking.TarifActuel);
        parking.AutoriserEntree(ticket);
        depot.Enregistrer();
        return ticket;
    }

    public TransactionAbonnement PresenterCarte(string numero, DateTime date)
    {
        Abonnement? carte = depot.ChercherCarte(numero);
        if (carte == null)
            throw new InvalidOperationException("Carte inconnue.");
        if (!carte.EstValide(date))
            throw new InvalidOperationException("Carte expirée.");
        if (depot.SejourOuvert(numero) != null)
            throw new InvalidOperationException("Un séjour est déjà ouvert.");

        var sejour = new TransactionAbonnement(date, numero);
        parking.AutoriserEntree(sejour);
        depot.Enregistrer();
        return sejour;
    }

    public bool ConfirmerPassage(DateTime date)
    {
        if (!parking.ConfirmerEntree(date))
            return false;
        depot.Enregistrer();
        return true;
    }
}
