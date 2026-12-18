namespace Core;

public interface IServiceSortie
{
    /// <summary>Liste les tickets entrés et encore utilisables pour le lecteur simulé.</summary>
    /// <returns>Numéros des tickets entrés, impayés et sans sortie, du plus récent au plus ancien.</returns>
    List<Guid> TicketsDisponibles();
    /// <summary>Vérifie que le ticket est utilisable et indique le montant dû sans encaisser de paiement.</summary>
    decimal VerifierTicket(Guid numero, DateTime date);
    /// <summary>Renvoie null en cas de refus pour permettre un nouvel essai. En cas d’accord, enregistre le paiement et ouvre la sortie.</summary>
    Paiement? Payer(Guid numero, DateTime date, TypePaiement mode);
    /// <summary>Autorise la sortie gratuite si la carte est valide et correspond à une entrée confirmée sans sortie.</summary>
    void PresenterCarte(string numero, DateTime date);
    /// <summary>Enregistre le passage à la sortie et renvoie false si aucune sortie n’était autorisée.</summary>
    bool ConfirmerPassage(DateTime date);
}

public class ServiceSortie : IServiceSortie
{
    private readonly Stationnement parking;
    private readonly IDepotSejours depot;
    private readonly ISystemePaiement terminal;

    /// <summary>Récupère les numéros disponibles, même après fermeture de l’application.</summary>
    /// <returns>Numéros des tickets entrés, impayés et sans sortie, du plus récent au plus ancien.</returns>
    public List<Guid> TicketsDisponibles() => depot.TicketsDisponibles();

    /// <summary>Relie la borne de sortie au stationnement, au dépôt des séjours et au terminal de paiement.</summary>
    public ServiceSortie(Stationnement parking, IDepotSejours depot, ISystemePaiement terminal)
    {
        this.parking = parking;
        this.depot = depot;
        this.terminal = terminal;
    }

    /// <summary>Retrouve le ticket demandé ou signale que son numéro est inconnu.</summary>
    private TransactionTicket TrouverTicket(Guid numero)
    {
        return depot.ChercherTicket(numero)
            ?? throw new InvalidOperationException("Ticket inconnu.");
    }

    /// <summary>Vérifie que le ticket est utilisable et indique le montant dû sans encaisser de paiement.</summary>
    public decimal VerifierTicket(Guid numero, DateTime date)
    {
        return TrouverTicket(numero).MontantDu(date);
    }

    /// <summary>Renvoie null en cas de refus pour permettre un nouvel essai. En cas d’accord, enregistre le paiement et ouvre la sortie.</summary>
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

    /// <summary>Autorise la sortie gratuite si la carte est valide et correspond à une entrée confirmée sans sortie.</summary>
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

    /// <summary>Enregistre le passage à la sortie et renvoie false si aucune sortie n’était autorisée.</summary>
    public bool ConfirmerPassage(DateTime date)
    {
        if (!parking.ConfirmerSortie(date))
            return false;
        depot.Enregistrer();
        return true;
    }
}
