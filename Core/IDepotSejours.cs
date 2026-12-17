namespace Core;

public interface IDepotSejours
{
    Abonnement? ChercherCarte(string numero);
    TransactionTicket? ChercherTicket(Guid numero);
    TransactionAbonnement? SejourOuvert(string numeroCarte);
    void Enregistrer();
}
