namespace Core;

public interface IServiceGestion
{
    bool EstConnecte { get; }
    /// <summary>Vérifie le courriel et le mot de passe. Un échec ferme aussi la session précédente.</summary>
    bool SeConnecter(string courriel, string motDePasse);
    /// <summary>Ferme la session et retire l’accès aux fonctions de gestion.</summary>
    void SeDeconnecter();
    /// <summary>Renvoie au gestionnaire connecté les prix et plafonds applicables aux prochains tickets.</summary>
    Tarif ConsulterTarif();
    /// <summary>Indique au gestionnaire le nombre de véhicules présents et de places libres.</summary>
    (int Presents, int PlacesLibres) ConsulterEtat();
    /// <summary>Calcule la fréquentation et les recettes du jour, de la semaine ou du mois contenant la date choisie.</summary>
    EtatStatistique ConsulterStatistiques(Periode periode, DateTime date);
    /// <summary>Vérifie la connexion et sauvegarde la nouvelle grille pour les prochains tickets.</summary>
    void ModifierTarif(Tarif tarif);
}

public class ServiceGestion : IServiceGestion
{
    private readonly IDepotGestionnaires comptes;
    private readonly Stationnement parking;
    private readonly IDepotSejours sejours;

    public bool EstConnecte { get; private set; }

    /// <summary>Relie la session du gestionnaire aux comptes, au stationnement et aux données des séjours.</summary>
    public ServiceGestion(IDepotGestionnaires comptes, Stationnement parking, IDepotSejours sejours)
    {
        this.comptes = comptes;
        this.parking = parking;
        this.sejours = sejours;
    }

    /// <summary>Vérifie le courriel et le mot de passe. Un échec ferme aussi la session précédente.</summary>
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

    /// <summary>Ferme la session et retire l’accès aux fonctions de gestion.</summary>
    public void SeDeconnecter()
    {
        EstConnecte = false;
    }

    /// <summary>Bloque une opération de gestion si personne n’est connecté.</summary>
    private void VerifierConnexion()
    {
        if (!EstConnecte)
            throw new UnauthorizedAccessException("Connexion du gestionnaire requise.");
    }

    /// <summary>Renvoie au gestionnaire connecté les prix et plafonds applicables aux prochains tickets.</summary>
    public Tarif ConsulterTarif()
    {
        VerifierConnexion();
        return parking.TarifActuel;
    }

    /// <summary>Vérifie la connexion et sauvegarde la nouvelle grille pour les prochains tickets.</summary>
    public void ModifierTarif(Tarif tarif)
    {
        VerifierConnexion();
        ArgumentNullException.ThrowIfNull(tarif);
        parking.ModifierTarif(tarif);
        sejours.Enregistrer();
    }

    /// <summary>Indique au gestionnaire le nombre de véhicules présents et de places libres.</summary>
    public (int Presents, int PlacesLibres) ConsulterEtat()
    {
        VerifierConnexion();
        return (parking.Presents, parking.PlacesLibres);
    }

    /// <summary>Calcule la fréquentation et les recettes du jour, de la semaine ou du mois contenant la date choisie.</summary>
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
