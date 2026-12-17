using System.Security.Cryptography;

namespace Core;

public class Gestionnaire : BaseEntity, IAggregateRoot
{
    public string Courriel { get; private set; }
    private byte[] Sel { get; set; }
    private byte[] Empreinte { get; set; }

    // EF Core recharge les valeurs déjà enregistrées.
    private Gestionnaire(string courriel, byte[] sel, byte[] empreinte)
    {
        Courriel = courriel;
        Sel = sel;
        Empreinte = empreinte;
    }

    public Gestionnaire(string courriel, string motDePasse)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(courriel);
        ArgumentException.ThrowIfNullOrWhiteSpace(motDePasse);
        Courriel = courriel.Trim().ToLowerInvariant();
        Sel = RandomNumberGenerator.GetBytes(16);
        Empreinte = CalculerEmpreinte(motDePasse);
    }

    private byte[] CalculerEmpreinte(string motDePasse)
    {
        return Rfc2898DeriveBytes.Pbkdf2(motDePasse, Sel, 600000, HashAlgorithmName.SHA256, 32);
    }

    public bool VerifierMotDePasse(string motDePasse)
    {
        return CryptographicOperations.FixedTimeEquals(Empreinte, CalculerEmpreinte(motDePasse));
    }
}
