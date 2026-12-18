using Core;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class DepotGestionnaires : IDepotGestionnaires
{
    private readonly StationnementDbContext db;

    /// <summary>Reçoit le contexte EF Core utilisé pour lire les comptes des gestionnaires.</summary>
    public DepotGestionnaires(StationnementDbContext db)
    {
        this.db = db;
    }

    /// <summary>Recherche le gestionnaire par courriel normalisé et renvoie null si le compte est inconnu.</summary>
    public Gestionnaire? ChercherParCourriel(string courriel)
    {
        return db.Gestionnaires.AsNoTracking().SingleOrDefault(g => g.Courriel == courriel);
    }
}
