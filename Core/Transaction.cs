namespace Core;

public abstract class Transaction : BaseEntity, IAggregateRoot
{
    public Guid Numero { get; private set; } = Guid.NewGuid();
    public DateTime Entree { get; private set; }
    public DateTime? PassageEntree { get; private set; }
    public DateTime? Sortie { get; private set; }

    protected Transaction(DateTime entree)
    {
        Entree = entree;
    }

    internal void Entrer(DateTime date)
    {
        if (date < Entree || PassageEntree != null)
            throw new InvalidOperationException("Passage d’entrée invalide.");
        PassageEntree = date;
    }

    internal void Sortir(DateTime date)
    {
        if (PassageEntree == null || date < PassageEntree || Sortie != null)
            throw new InvalidOperationException("Passage de sortie invalide.");
        Sortie = date;
    }
}
