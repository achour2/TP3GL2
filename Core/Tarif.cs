namespace Core;

public class Tarif
{
    public decimal HeureSemaine { get; private set; }
    public decimal PlafondSemaine { get; private set; }
    public decimal HeureFinSemaine { get; private set; }
    public decimal PlafondFinSemaine { get; private set; }

    public Tarif(decimal heureSemaine = 5, decimal plafondSemaine = 20,
                 decimal heureFinSemaine = 3, decimal plafondFinSemaine = 15)
    {
        VerifierMontant(heureSemaine);
        VerifierMontant(plafondSemaine);
        VerifierMontant(heureFinSemaine);
        VerifierMontant(plafondFinSemaine);

        HeureSemaine = heureSemaine;
        PlafondSemaine = plafondSemaine;
        HeureFinSemaine = heureFinSemaine;
        PlafondFinSemaine = plafondFinSemaine;
    }

    private static void VerifierMontant(decimal montant)
    {
        // Même précision que decimal(10,2) dans SQL Server.
        if (montant < 0 || montant > 99999999.99m || decimal.Round(montant, 2) != montant)
            throw new ArgumentException("Montant invalide. Utiliser un prix positif ou nul avec deux décimales maximum.");
    }
}
