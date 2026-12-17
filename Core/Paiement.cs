namespace Core;

public enum TypePaiement { Debit, Credit }

public class Paiement : BaseEntity, IAggregateRoot
{
    public Guid NumeroTicket { get; private set; }
    public DateTime Date { get; private set; }
    public decimal Montant { get; private set; }
    public TypePaiement Mode { get; private set; }

    public Paiement(Guid numeroTicket, DateTime date, decimal montant, TypePaiement mode)
    {
        NumeroTicket = numeroTicket;
        Date = date;
        Montant = montant;
        Mode = mode;
    }

    public string Recu()
    {
        return $"Ticket {NumeroTicket} | {Date:yyyy-MM-dd HH:mm:ss} | {Montant:F2} $ | {Mode}";
    }
}
