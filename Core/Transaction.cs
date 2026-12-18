namespace Core;

public abstract class Transaction : BaseEntity, IAggregateRoot
{
    public Guid Numero { get; private set; } = Guid.NewGuid();
    public DateTime Entree { get; private set; }
    public DateTime? PassageEntree { get; private set; }
    public DateTime? Sortie { get; private set; }

    /// <summary>Fixe la date de début du séjour, avant la confirmation du passage physique.</summary>
    protected Transaction(DateTime entree)
    {
        Entree = entree;
    }

    /// <summary>Enregistre le premier passage d’entrée et rejette un doublon ou une date antérieure au début du séjour.</summary>
    internal void Entrer(DateTime date)
    {
        if (date < Entree || PassageEntree != null)
            throw new InvalidOperationException("Passage d’entrée invalide.");
        PassageEntree = date;
    }

    /// <summary>Enregistre la sortie une seule fois, après un passage d’entrée confirmé.</summary>
    internal void Sortir(DateTime date)
    {
        if (PassageEntree == null || date < PassageEntree || Sortie != null)
            throw new InvalidOperationException("Passage de sortie invalide.");
        Sortie = date;
    }
}
