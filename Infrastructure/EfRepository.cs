using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Interfaces;

namespace Infrastructure;

public class EfRepository<T> : IRepository<T> where T : BaseEntity, IAggregateRoot
{
    private readonly StationnementDbContext db;
    private readonly bool sansSuivi;

    /// <summary>Utilise le même contexte que les autres dépôts de la simulation.</summary>
    public EfRepository(StationnementDbContext db, bool sansSuivi = false)
    {
        this.db = db;
        this.sansSuivi = sansSuivi;
    }

    /// <summary>Recherche une entité par sa clé primaire ou signale son absence.</summary>
    public T GetById(int id) => db.Set<T>().Find(id)
        ?? throw new KeyNotFoundException("Identifiant introuvable.");

    /// <summary>Lit toutes les entités du type demandé.</summary>
    public IReadOnlyList<T> ListAll() => db.Set<T>().ToList();

    /// <summary>Applique le filtre, les relations et le tri demandés par le noyau métier.</summary>
    public IReadOnlyList<T> List(ISpecification<T> spec)
    {
        IQueryable<T> requete = db.Set<T>().Where(spec.Criteria);
        if (sansSuivi)
            requete = requete.AsNoTracking();
        foreach (var lien in spec.Includes)
            requete = requete.Include(lien);
        foreach (var chemin in spec.IncludeStrings)
            requete = requete.Include(chemin);

        if (spec.GroupBy != null)
            throw new NotSupportedException("Les regroupements statistiques sont effectués dans Core.");
        if (spec.OrderBy != null)
            requete = requete.OrderBy(spec.OrderBy);
        else if (spec.OrderByDescending != null)
            requete = requete.OrderByDescending(spec.OrderByDescending);
        else if (spec.IsPagingEnabled)
            requete = requete.OrderBy(t => t.Id);

        if (spec.IsPagingEnabled)
            requete = requete.Skip(spec.Skip).Take(spec.Take);
        return requete.ToList();
    }

    /// <summary>Compte les résultats du filtre sans charger les lignes en mémoire.</summary>
    public int Count(ISpecification<T> spec) => db.Set<T>().Count(spec.Criteria);

    /// <summary>Enregistre une nouvelle entité et renvoie celle-ci avec son identifiant.</summary>
    public T Add(T entity)
    {
        db.Set<T>().Add(entity);
        db.SaveChanges();
        return entity;
    }

    /// <summary>Enregistre les modifications et renvoie le nombre d’entrées enregistrées.</summary>
    public int Update(T entity)
    {
        db.Set<T>().Update(entity);
        return db.SaveChanges();
    }

    /// <summary>Supprime une entité et enregistre la suppression.</summary>
    public int Delete(T entity)
    {
        db.Set<T>().Remove(entity);
        return db.SaveChanges();
    }
}
