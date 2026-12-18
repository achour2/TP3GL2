using System.Security.Cryptography;

namespace Core;

public class Gestionnaire : BaseEntity, IAggregateRoot
{
    public string Courriel { get; private set; }
    private byte[] Sel { get; set; }
    private byte[] Empreinte { get; set; }

    /// <summary>Permet à EF Core de recharger un compte avec son sel et son empreinte existants.</summary>
    private Gestionnaire(string courriel, byte[] sel, byte[] empreinte)
    {
        Courriel = courriel;
        Sel = sel;
        Empreinte = empreinte;
    }

    /// <summary>Crée un compte avec un courriel normalisé et une empreinte du mot de passe.</summary>
    public Gestionnaire(string courriel, string motDePasse)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(courriel);
        ArgumentException.ThrowIfNullOrWhiteSpace(motDePasse);
        Courriel = courriel.Trim().ToLowerInvariant();
        Sel = RandomNumberGenerator.GetBytes(16);
        Empreinte = CalculerEmpreinte(motDePasse);
    }

    /// <summary>Calcule l’empreinte du mot de passe avec le sel propre au compte.</summary>
    private byte[] CalculerEmpreinte(string motDePasse)
    {
        return Rfc2898DeriveBytes.Pbkdf2(motDePasse, Sel, 600000, HashAlgorithmName.SHA256, 32);
    }

    /// <summary>Compare l’empreinte du mot de passe saisi à celle enregistrée pour le gestionnaire.</summary>
    public bool VerifierMotDePasse(string motDePasse)
    {
        return CryptographicOperations.FixedTimeEquals(Empreinte, CalculerEmpreinte(motDePasse));
    }
}
