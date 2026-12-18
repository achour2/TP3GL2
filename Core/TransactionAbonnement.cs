namespace Core;

public class TransactionAbonnement : Transaction
{
    public string NumeroCarte { get; private set; }

    /// <summary>Relie le séjour à la carte utilisée à l’entrée.</summary>
    public TransactionAbonnement(DateTime entree, string numeroCarte) : base(entree)
    {
        NumeroCarte = numeroCarte;
    }
}
