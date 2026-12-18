namespace Core;

public interface IServiceEntree
{
    /// <summary>Crée un ticket au tarif en vigueur et autorise l’entrée si une place est libre.</summary>
    TransactionTicket DemanderTicket(DateTime date);
    /// <summary>Vérifie la carte et l’absence de séjour ouvert avant d’autoriser une entrée sans ticket.</summary>
    TransactionAbonnement PresenterCarte(string numero, DateTime date);
    /// <summary>Enregistre le passage à l’entrée et renvoie false si le capteur ne trouve aucune autorisation.</summary>
    bool ConfirmerPassage(DateTime date);
}

public class ServiceEntree : IServiceEntree
{
    private readonly Stationnement parking;
    private readonly IDepotSejours depot;

    /// <summary>Relie la borne d’entrée au stationnement et au dépôt qui conserve les séjours.</summary>
    public ServiceEntree(Stationnement parking, IDepotSejours depot)
    {
        this.parking = parking;
        this.depot = depot;
    }

    /// <summary>Crée un ticket au tarif en vigueur et autorise l’entrée si une place est libre.</summary>
    public TransactionTicket DemanderTicket(DateTime date)
    {
        var ticket = new TransactionTicket(date, parking.TarifActuel);
        parking.AutoriserEntree(ticket);
        depot.Enregistrer();
        return ticket;
    }

    /// <summary>Vérifie la carte et l’absence de séjour ouvert avant d’autoriser une entrée sans ticket.</summary>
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

    /// <summary>Enregistre le passage à l’entrée et renvoie false si le capteur ne trouve aucune autorisation.</summary>
    public bool ConfirmerPassage(DateTime date)
    {
        if (!parking.ConfirmerEntree(date))
            return false;
        depot.Enregistrer();
        return true;
    }
}
