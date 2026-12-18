namespace Core;

public class Abonnement : BaseEntity, IAggregateRoot
{
    public string Numero { get; private set; }
    public DateOnly Expiration { get; private set; }

    /// <summary>Associe un numéro de carte à sa date d’expiration.</summary>
    public Abonnement(string numero, DateOnly expiration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(numero);
        Numero = numero;
        Expiration = expiration;
    }

    /// <summary>Vérifie que la carte est encore valide à la date indiquée, jour d’expiration inclus.</summary>
    public bool EstValide(DateTime date)
    {
        return DateOnly.FromDateTime(date) <= Expiration;
    }
}
