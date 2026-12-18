using Core;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class DepotSejours : IDepotSejours
{
    private readonly StationnementDbContext db;

    /// <summary>Affiche les tickets actifs du plus récent au plus ancien.</summary>
    /// <returns>Numéros des tickets entrés, impayés et sans sortie, du plus récent au plus ancien.</returns>
    public List<Guid> TicketsDisponibles()
    {
        return db.Transactions.OfType<TransactionTicket>()
            .Where(t => t.PassageEntree != null && t.Sortie == null && t.Paiement == null)
            .OrderByDescending(t => t.Entree).Select(t => t.Numero).ToList();
    }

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
        return new EfRepository<Abonnement>(db).List(Recherches.ParCarte(numero)).SingleOrDefault();
    }

    /// <summary>Retrouve le ticket et son paiement éventuel, ou renvoie null si le numéro est inconnu.</summary>
    public TransactionTicket? ChercherTicket(Guid numero)
    {
        return new EfRepository<TransactionTicket>(db).List(Recherches.ParTicket(numero)).SingleOrDefault();
    }

    /// <summary>Retrouve le séjour sans date de sortie associé à la carte, même si le passage reste à confirmer.</summary>
    public TransactionAbonnement? SejourOuvert(string numeroCarte)
    {
        return new EfRepository<TransactionAbonnement>(db)
            .List(Recherches.SejourOuvert(numeroCarte)).SingleOrDefault();
    }

    /// <summary>Compte les passages d’entrée par ticket ou abonnement, du début inclus à la fin exclue.</summary>
    public int CompterEntrees(DateTime debut, DateTime fin)
    {
        return new EfRepository<Transaction>(db).Count(Recherches.Entrees(debut, fin));
    }

    /// <summary>Renvoie les paiements acceptés entre le début inclus et la fin exclue, selon la date de paiement.</summary>
    public List<Paiement> PaiementsEntre(DateTime debut, DateTime fin)
    {
        return new EfRepository<Paiement>(db, sansSuivi: true).List(Recherches.Paiements(debut, fin)).ToList();
    }

    /// <summary>Sauvegarde ensemble les changements suivis depuis la dernière sauvegarde.</summary>
    public void Enregistrer()
    {
        db.SaveChanges();
    }
}
