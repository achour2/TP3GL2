using Core;
using SharedKernel.Interfaces;

namespace Infrastructure;

public class DepotGestionnaires : IDepotGestionnaires
{
    private readonly IRepository<Gestionnaire> comptes;

    /// <summary>Reçoit le contexte EF Core utilisé pour lire les comptes des gestionnaires.</summary>
    public DepotGestionnaires(StationnementDbContext db)
    {
        comptes = new EfRepository<Gestionnaire>(db, sansSuivi: true);
    }

    /// <summary>Recherche le gestionnaire par courriel normalisé et renvoie null si le compte est inconnu.</summary>
    public Gestionnaire? ChercherParCourriel(string courriel)
    {
        return comptes.List(Recherches.ParCourriel(courriel)).SingleOrDefault();
    }
}
