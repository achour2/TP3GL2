namespace Core;

public static class CalculateurTarif
{
    /// <summary>Additionne les heures commencées en appliquant le plafond de chaque tranche de 24 heures.</summary>
    public static decimal Calculer(DateTime entree, DateTime sortie, Tarif tarif)
    {
        if (sortie < entree)
            throw new ArgumentException("La sortie précède l’entrée.");

        decimal total = 0;
        DateTime debut = entree;

        // Le jour au début de chaque tranche fixe son tarif.
        while (debut < sortie)
        {
            bool finSemaine = debut.DayOfWeek == DayOfWeek.Saturday ||
                              debut.DayOfWeek == DayOfWeek.Sunday;
            decimal prix = finSemaine ? tarif.HeureFinSemaine : tarif.HeureSemaine;
            decimal plafond = finSemaine ? tarif.PlafondFinSemaine : tarif.PlafondSemaine;
            double duree = Math.Min(24, (sortie - debut).TotalHours);
            int heures = (int)Math.Ceiling(duree);
            total += Math.Min(heures * prix, plafond);
            if (duree == 24)
                debut = debut.AddDays(1);
            else
                break;
        }
        return total;
    }
}
