namespace Core;

public class Abonnement : BaseEntity, IAggregateRoot
{
    public string Numero { get; private set; }
    public DateOnly Expiration { get; private set; }

    public Abonnement(string numero, DateOnly expiration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(numero);
        Numero = numero;
        Expiration = expiration;
    }

    public bool EstValide(DateTime date)
    {
        return DateOnly.FromDateTime(date) <= Expiration;
    }
}
