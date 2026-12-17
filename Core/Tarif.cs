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
        if (heureSemaine < 0 || plafondSemaine < 0 ||
            heureFinSemaine < 0 || plafondFinSemaine < 0)
            throw new ArgumentException("Un tarif ne peut pas être négatif.");

        HeureSemaine = heureSemaine;
        PlafondSemaine = plafondSemaine;
        HeureFinSemaine = heureFinSemaine;
        PlafondFinSemaine = plafondFinSemaine;
    }
}
