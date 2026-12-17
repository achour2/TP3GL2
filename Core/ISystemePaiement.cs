namespace Core;

public interface ISystemePaiement
{
    bool Autoriser(decimal montant, TypePaiement mode);
}
