namespace Core;

public interface IDepotGestionnaires
{
    /// <summary>Recherche le gestionnaire par courriel normalisé et renvoie null si le compte est inconnu.</summary>
    Gestionnaire? ChercherParCourriel(string courriel);
}
