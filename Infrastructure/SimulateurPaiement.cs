using Core;

namespace Infrastructure;

public class SimulateurPaiement : ISystemePaiement
{
    public bool Accepter { get; set; }

    public bool Autoriser(decimal montant, TypePaiement mode)
    {
        return Accepter;
    }
}
