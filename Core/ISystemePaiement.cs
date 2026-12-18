namespace Core;

public interface ISystemePaiement
{
    /// <summary>Renvoie true si le terminal accepte le montant et le mode de paiement proposés.</summary>
    bool Autoriser(decimal montant, TypePaiement mode);
}

public interface ISimulationPaiement : ISystemePaiement
{
    bool Accepter { get; set; }
}
