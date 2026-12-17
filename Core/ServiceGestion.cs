namespace Core;

public interface IServiceGestion
{
    bool EstConnecte { get; }
    bool SeConnecter(string courriel, string motDePasse);
    void SeDeconnecter();
    void ModifierTarif(Tarif tarif);
}

public class ServiceGestion : IServiceGestion
{
    private readonly IDepotGestionnaires comptes;
    private readonly Stationnement parking;
    private readonly IDepotSejours sejours;

    public bool EstConnecte { get; private set; }

    public ServiceGestion(IDepotGestionnaires comptes, Stationnement parking, IDepotSejours sejours)
    {
        this.comptes = comptes;
        this.parking = parking;
        this.sejours = sejours;
    }

    public bool SeConnecter(string courriel, string motDePasse)
    {
        // Une tentative ne doit jamais conserver la session précédente.
        EstConnecte = false;
        if (string.IsNullOrWhiteSpace(courriel) || string.IsNullOrWhiteSpace(motDePasse))
            return false;

        var compte = comptes.ChercherParCourriel(courriel.Trim().ToLowerInvariant());
        EstConnecte = compte != null && compte.VerifierMotDePasse(motDePasse);
        return EstConnecte;
    }

    public void SeDeconnecter()
    {
        EstConnecte = false;
    }

    public void ModifierTarif(Tarif tarif)
    {
        if (!EstConnecte)
            throw new UnauthorizedAccessException("Connexion du gestionnaire requise.");

        parking.ModifierTarif(tarif);
        sejours.Enregistrer();
    }
}
