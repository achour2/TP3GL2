using System.Linq.Expressions;

namespace Core;

public class Specification<T> : ISpecification<T>
{
    public Expression<Func<T, bool>> Criteria { get; }
    public List<Expression<Func<T, object>>> Includes { get; } = new();
    public List<string> IncludeStrings { get; } = new();
    // Le contrat du cours utilise null quand aucun tri ou regroupement n’est demandé.
    public Expression<Func<T, object>> OrderBy { get; init; } = null!;
    public Expression<Func<T, object>> OrderByDescending { get; init; } = null!;
    public Expression<Func<T, object>> GroupBy { get; init; } = null!;
    public int Take { get; init; }
    public int Skip { get; init; }
    public bool IsPagingEnabled { get; init; }

    /// <summary>Conserve la condition de recherche sans dépendre de SQL Server.</summary>
    public Specification(Expression<Func<T, bool>> critere)
    {
        Criteria = critere;
    }
}

public static class Recherches
{
    /// <summary>Retrouve le compte à partir du courriel normalisé.</summary>
    public static Specification<Gestionnaire> ParCourriel(string courriel)
    {
        return new Specification<Gestionnaire>(g => g.Courriel == courriel);
    }

    /// <summary>Recherche la carte avant de vérifier sa validité.</summary>
    public static Specification<Abonnement> ParCarte(string numero)
    {
        return new Specification<Abonnement>(a => a.Numero == numero);
    }

    /// <summary>Charge le paiement avec le ticket pour empêcher une double facturation.</summary>
    public static Specification<TransactionTicket> ParTicket(Guid numero)
    {
        var recherche = new Specification<TransactionTicket>(t => t.Numero == numero);
        recherche.Includes.Add(t => t.Paiement!);
        return recherche;
    }

    /// <summary>Retrouve le séjour de la carte qui attend encore une sortie.</summary>
    public static Specification<TransactionAbonnement> SejourOuvert(string numero)
    {
        return new Specification<TransactionAbonnement>(t => t.NumeroCarte == numero && t.Sortie == null);
    }

    /// <summary>Compte les deux types de séjour à la date de passage du véhicule.</summary>
    public static Specification<Transaction> Entrees(DateTime debut, DateTime fin)
    {
        return new Specification<Transaction>(t => t.PassageEntree >= debut && t.PassageEntree < fin);
    }

    /// <summary>Retient les encaissements de la période, borne finale exclue.</summary>
    public static Specification<Paiement> Paiements(DateTime debut, DateTime fin)
    {
        return new Specification<Paiement>(p => p.Date >= debut && p.Date < fin);
    }
}
