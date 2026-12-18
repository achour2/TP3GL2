namespace Core;

public enum Periode { Jour, Semaine, Mois }

public class EtatStatistique
{
    public DateTime Debut { get; }
    public DateTime FinExclusive { get; }
    public int Vehicules { get; }
    public int NombreDebits { get; }
    public int NombreCredits { get; }
    public decimal TotalDebit { get; }
    public decimal TotalCredit { get; }
    public decimal ChiffreAffaires => TotalDebit + TotalCredit;

    /// <summary>Regroupe les paiements de la période par mode et conserve le nombre de véhicules entrés.</summary>
    public EtatStatistique(DateTime debut, DateTime finExclusive, int vehicules,
                           IEnumerable<Paiement> paiements)
    {
        Debut = debut;
        FinExclusive = finExclusive;
        Vehicules = vehicules;

        foreach (var paiement in paiements)
        {
            if (paiement.Mode == TypePaiement.Debit)
            {
                NombreDebits++;
                TotalDebit += paiement.Montant;
            }
            else if (paiement.Mode == TypePaiement.Credit)
            {
                NombreCredits++;
                TotalCredit += paiement.Montant;
            }
        }
    }
}
