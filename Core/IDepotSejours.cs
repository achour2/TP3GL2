namespace Core;

public interface IDepotSejours
{
    /// <summary>Retrouve les tickets confirmés en attente de règlement.</summary>
    /// <returns>Numéros des tickets entrés, impayés et sans sortie, du plus récent au plus ancien.</returns>
    List<Guid> TicketsDisponibles();
    /// <summary>Recherche un abonnement par numéro de carte, sans vérifier sa date d’expiration.</summary>
    Abonnement? ChercherCarte(string numero);
    /// <summary>Retrouve le ticket et son paiement éventuel, ou renvoie null si le numéro est inconnu.</summary>
    TransactionTicket? ChercherTicket(Guid numero);
    /// <summary>Retrouve le séjour sans date de sortie associé à la carte, même si le passage reste à confirmer.</summary>
    TransactionAbonnement? SejourOuvert(string numeroCarte);
    /// <summary>Compte les passages d’entrée par ticket ou abonnement, du début inclus à la fin exclue.</summary>
    int CompterEntrees(DateTime debut, DateTime fin);
    /// <summary>Renvoie les paiements acceptés entre le début inclus et la fin exclue, selon la date de paiement.</summary>
    List<Paiement> PaiementsEntre(DateTime debut, DateTime fin);
    /// <summary>Sauvegarde ensemble les changements suivis depuis la dernière sauvegarde.</summary>
    void Enregistrer();
}
