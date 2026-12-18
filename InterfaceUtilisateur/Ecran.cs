namespace InterfaceUtilisateur;

internal class Ecran : Form
{
    protected static readonly Color Marine = Color.FromArgb(19, 39, 57);
    protected static readonly Color Vert = Color.FromArgb(0, 105, 91);
    protected static readonly Color Rouge = Color.FromArgb(161, 55, 34);
    protected static readonly Color Gris = Color.FromArgb(77, 98, 112);
    protected static readonly Color Fond = Color.FromArgb(238, 243, 245);

    /// <summary>Prépare une fenêtre centrée avec défilement sur les petits écrans.</summary>
    /// <remarks>Le défilement permet de garder les commandes accessibles si la fenêtre dépasse la zone de travail.</remarks>
    protected Ecran(string titre, int largeur, int hauteur)
    {
        Text = titre;
        Font = new Font("Segoe UI", 10);
        ForeColor = Marine;
        BackColor = Fond;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        AutoScrollMinSize = new Size(largeur, hauteur);
        ClientSize = AutoScrollMinSize;
    }

    /// <summary>Place un contrôle dans son conteneur.</summary>
    /// <remarks>Les coordonnées sont mesurées depuis le coin supérieur gauche du parent. Le contrôle retourné reste accessible pour les mises à jour.</remarks>
    protected static T Placer<T>(Control parent, T champ, int x, int y, int largeur, int hauteur) where T : Control
    {
        champ.SetBounds(x, y, largeur, hauteur);
        parent.Controls.Add(champ);
        return champ;
    }

    /// <summary>Ajoute un texte aligné verticalement au centre.</summary>
    /// <remarks>Le texte est affiché tel quel, y compris les caractères comme le signe &amp;.</remarks>
    protected static Label Texte(Control parent, string texte, int x, int y, int largeur,
        int hauteur = 28, int taille = 10, bool gras = false)
    {
        return Placer(parent, new Label
        {
            Text = texte, UseMnemonic = false, TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", taille, gras ? FontStyle.Bold : FontStyle.Regular)
        }, x, y, largeur, hauteur);
    }

    /// <summary>Crée un bouton et associe son clic à l’action demandée.</summary>
    /// <remarks>Le paramètre action désigne la méthode qui sera appelée au clic du conducteur ou du gestionnaire.</remarks>
    protected static Button Bouton(Control parent, string texte, int x, int y, int largeur,
        Action action, Color couleur, int hauteur = 38)
    {
        var bouton = Placer(parent, new Button
        {
            Text = texte, FlatStyle = FlatStyle.Flat, BackColor = couleur,
            ForeColor = Color.White, Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        }, x, y, largeur, hauteur);
        bouton.FlatAppearance.BorderSize = 0;
        bouton.Click += (_, _) => action();
        return bouton;
    }
}
