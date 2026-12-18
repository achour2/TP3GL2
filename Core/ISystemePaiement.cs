namespace Core;

public interface ISystemePaiement
{
    /// <summary>Renvoie true si le terminal accepte le montant et le mode de paiement proposés.</summary>
    bool Autoriser(decimal montant, TypePaiement mode);
}

/// <summary>Permet à la fenêtre de paiement de choisir la réponse du terminal simulé.</summary>
public interface ISimulationPaiement : ISystemePaiement
{
    /// <summary>Vrai pour simuler un accord, faux pour simuler un refus.</summary>
    bool Accepter { get; set; }
}
