namespace Core;

public interface IDepotSejours
{
    Abonnement? ChercherCarte(string numero);
    TransactionTicket? ChercherTicket(Guid numero);
    TransactionAbonnement? SejourOuvert(string numeroCarte);
    int CompterEntrees(DateTime debut, DateTime fin);
    List<Paiement> PaiementsEntre(DateTime debut, DateTime fin);
    void Enregistrer();
}
