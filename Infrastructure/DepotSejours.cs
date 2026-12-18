using Core;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class DepotSejours : IDepotSejours
{
    private readonly StationnementDbContext db;

    /// <summary>Reçoit le contexte EF Core partagé par les opérations du stationnement.</summary>
    public DepotSejours(StationnementDbContext db)
    {
        this.db = db;
    }

    /// <summary>Recharge le stationnement, ses deux barrières et les séjours encore autorisés à passer.</summary>
    public Stationnement ChargerStationnement()
    {
        return db.Stationnements
            .Include(p => p.Entree).ThenInclude(b => b.Autorisation)
            .Include(p => p.Sortie).ThenInclude(b => b.Autorisation)
            .ThenInclude(t => ((TransactionTicket)t!).Paiement)
            .Single();
    }

    /// <summary>Recherche un abonnement par numéro de carte, sans vérifier sa date d’expiration.</summary>
    public Abonnement? ChercherCarte(string numero)
    {
        return db.Abonnements.SingleOrDefault(a => a.Numero == numero);
    }

    /// <summary>Retrouve le ticket et son paiement éventuel, ou renvoie null si le numéro est inconnu.</summary>
    public TransactionTicket? ChercherTicket(Guid numero)
    {
        return db.Transactions.OfType<TransactionTicket>()
            .Include(t => t.Paiement).SingleOrDefault(t => t.Numero == numero);
    }

    /// <summary>Retrouve le séjour sans date de sortie associé à la carte, même si le passage reste à confirmer.</summary>
    public TransactionAbonnement? SejourOuvert(string numeroCarte)
    {
        return db.Transactions.OfType<TransactionAbonnement>()
            .SingleOrDefault(t => t.NumeroCarte == numeroCarte && t.Sortie == null);
    }

    /// <summary>Compte les passages d’entrée par ticket ou abonnement, du début inclus à la fin exclue.</summary>
    public int CompterEntrees(DateTime debut, DateTime fin)
    {
        return db.Transactions.Count(t => t.PassageEntree >= debut && t.PassageEntree < fin);
    }

    /// <summary>Renvoie les paiements acceptés entre le début inclus et la fin exclue, selon la date de paiement.</summary>
    public List<Paiement> PaiementsEntre(DateTime debut, DateTime fin)
    {
        return db.Paiements.AsNoTracking().Where(p => p.Date >= debut && p.Date < fin).ToList();
    }

    /// <summary>Sauvegarde ensemble les changements suivis depuis la dernière sauvegarde.</summary>
    public void Enregistrer()
    {
        db.SaveChanges();
    }
}
