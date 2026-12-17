namespace Core;

public class Barriere : BaseEntity
{
    public Transaction? Autorisation { get; private set; }
    public bool Ouverte => Autorisation != null;

    internal void Lever(Transaction sejour)
    {
        if (Ouverte)
            throw new InvalidOperationException("Un véhicule attend déjà le passage.");
        Autorisation = sejour;
    }

    internal void Fermer()
    {
        Autorisation = null;
    }
}
