using Core;

namespace Infrastructure;

public class SimulateurPaiement : ISimulationPaiement
{
    /// <inheritdoc/>
    public bool Accepter { get; set; }

    /// <summary>Renvoie la décision choisie pour la simulation, sans contacter de banque.</summary>
    public bool Autoriser(decimal montant, TypePaiement mode)
    {
        return Accepter;
    }
}
