using Core;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class DepotSejours : IDepotSejours
{
    private readonly StationnementDbContext db;

    public DepotSejours(StationnementDbContext db)
    {
        this.db = db;
    }

    public Stationnement ChargerStationnement()
    {
        return db.Stationnements
            .Include(p => p.Entree).ThenInclude(b => b.Autorisation)
            .Include(p => p.Sortie).ThenInclude(b => b.Autorisation)
            .ThenInclude(t => ((TransactionTicket)t!).Paiement)
            .Single();
    }

    public Abonnement? ChercherCarte(string numero)
    {
        return db.Abonnements.SingleOrDefault(a => a.Numero == numero);
    }

    public TransactionTicket? ChercherTicket(Guid numero)
    {
        return db.Transactions.OfType<TransactionTicket>()
            .Include(t => t.Paiement).SingleOrDefault(t => t.Numero == numero);
    }

    public TransactionAbonnement? SejourOuvert(string numeroCarte)
    {
        return db.Transactions.OfType<TransactionAbonnement>()
            .SingleOrDefault(t => t.NumeroCarte == numeroCarte && t.Sortie == null);
    }

    public int CompterEntrees(DateTime debut, DateTime fin)
    {
        return db.Transactions.Count(t => t.PassageEntree >= debut && t.PassageEntree < fin);
    }

    public List<Paiement> PaiementsEntre(DateTime debut, DateTime fin)
    {
        return db.Paiements.AsNoTracking().Where(p => p.Date >= debut && p.Date < fin).ToList();
    }

    public void Enregistrer()
    {
        db.SaveChanges();
    }
}
