namespace Core;

public class TransactionAbonnement : Transaction
{
    public string NumeroCarte { get; private set; }

    public TransactionAbonnement(DateTime entree, string numeroCarte) : base(entree)
    {
        NumeroCarte = numeroCarte;
    }
}
