namespace Core;

public interface IServiceGestion
{
    bool EstConnecte { get; }
    bool SeConnecter(string courriel, string motDePasse);
    void SeDeconnecter();
    Tarif ConsulterTarif();
    (int Presents, int PlacesLibres) ConsulterEtat();
    EtatStatistique ConsulterStatistiques(Periode periode, DateTime date);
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

    private void VerifierConnexion()
    {
        if (!EstConnecte)
            throw new UnauthorizedAccessException("Connexion du gestionnaire requise.");
    }

    public Tarif ConsulterTarif()
    {
        VerifierConnexion();
        return parking.TarifActuel;
    }

    public void ModifierTarif(Tarif tarif)
    {
        VerifierConnexion();
        ArgumentNullException.ThrowIfNull(tarif);
        parking.ModifierTarif(tarif);
        sejours.Enregistrer();
    }

    public (int Presents, int PlacesLibres) ConsulterEtat()
    {
        VerifierConnexion();
        return (parking.Presents, parking.PlacesLibres);
    }

    public EtatStatistique ConsulterStatistiques(Periode periode, DateTime date)
    {
        VerifierConnexion();
        DateTime debut = date.Date;
        DateTime fin;
        switch (periode)
        {
            case Periode.Jour:
                fin = debut.AddDays(1);
                break;
            case Periode.Semaine:
                int joursDepuisLundi = ((int)date.DayOfWeek + 6) % 7;
                debut = debut.AddDays(-joursDepuisLundi);
                fin = debut.AddDays(7);
                break;
            case Periode.Mois:
                debut = new DateTime(date.Year, date.Month, 1);
                fin = debut.AddMonths(1);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(periode));
        }

        int vehicules = sejours.CompterEntrees(debut, fin);
        var paiements = sejours.PaiementsEntre(debut, fin);
        return new EtatStatistique(debut, fin, vehicules, paiements);
    }
}
