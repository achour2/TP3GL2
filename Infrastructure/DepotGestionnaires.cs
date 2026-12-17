using Core;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class DepotGestionnaires : IDepotGestionnaires
{
    private readonly StationnementDbContext db;

    public DepotGestionnaires(StationnementDbContext db)
    {
        this.db = db;
    }

    public Gestionnaire? ChercherParCourriel(string courriel)
    {
        return db.Gestionnaires.AsNoTracking().SingleOrDefault(g => g.Courriel == courriel);
    }
}
