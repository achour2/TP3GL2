namespace Core;

public class Barriere : BaseEntity
{
    public Transaction? Autorisation { get; private set; }
    public bool Ouverte => Autorisation != null;

    /// <summary>Ouvre la barrière pour un seul séjour et refuse une seconde autorisation tant que le véhicule attend.</summary>
    internal void Lever(Transaction sejour)
    {
        if (Ouverte)
            throw new InvalidOperationException("Un véhicule attend déjà le passage.");
        Autorisation = sejour;
    }

    /// <summary>Retire l’autorisation pour empêcher un deuxième comptage du même passage.</summary>
    internal void Fermer()
    {
        Autorisation = null;
    }
}
