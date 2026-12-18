using Core;

namespace InterfaceUtilisateur;

internal class FormConnexion : Ecran
{
    private readonly IServiceGestion gestion;
    private readonly TextBox courriel, secret;
    private readonly Label erreur;

    /// <summary>Prépare la saisie des identifiants sans afficher le mot de passe.</summary>
    /// <remarks>Le bouton de connexion répond aussi à la touche Entrée.</remarks>
    public FormConnexion(IServiceGestion gestion) : base("Accès gestionnaire", 430, 342)
    {
        this.gestion = gestion;
        Texte(this, "Espace gestionnaire", 25, 15, 380, 48, 18, true);
        Texte(this, "Courriel", 25, 72, 370);
        courriel = Placer(this, new TextBox(), 25, 103, 380, 28);
        Texte(this, "Mot de passe", 25, 141, 370);
        secret = Placer(this, new TextBox { UseSystemPasswordChar = true }, 25, 173, 380, 28);
        erreur = Texte(this, "", 25, 209, 380, 46);
        erreur.ForeColor = Rouge;
        AcceptButton = Bouton(this, "Se connecter", 25, 270, 380, Connecter, Vert);
    }

    /// <summary>Transmet les identifiants au service et bloque l’accès en cas de refus.</summary>
    /// <remarks>En cas de succès, le résultat OK autorise la fenêtre principale à ouvrir la gestion. Après un refus, seul le mot de passe est effacé.</remarks>
    private void Connecter()
    {
        if (gestion.SeConnecter(courriel.Text, secret.Text))
            DialogResult = DialogResult.OK;
        else
        {
            erreur.Text = "Courriel ou mot de passe incorrect.";
            secret.Clear();
            secret.Focus();
        }
    }
}
