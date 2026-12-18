using System.Drawing.Drawing2D;

namespace InterfaceUtilisateur;

internal class Voie : Panel
{
    [System.ComponentModel.DefaultValue(false)]
    internal bool Vehicule { get; set; }
    [System.ComponentModel.DefaultValue(false)]
    internal bool Ouverte { get; set; }
    [System.ComponentModel.DefaultValue(false)]
    internal bool Passage { get; set; }

    /// <summary>Prépare le dessin de la chaussée sans scintillement.</summary>
    /// <remarks>Le double tampon prépare le dessin en mémoire avant son affichage.</remarks>
    public Voie()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(39, 57, 73);
    }

    /// <summary>Dessine le véhicule avant ou après la barrière et le feu du capteur.</summary>
    /// <remarks>Les coordonnées sont adaptées à la taille du panneau. Le dessin reflète la simulation sans déclencher le capteur.</remarks>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(Width / 456f, Height / 96f);
        using var ligne = new Pen(Color.LightSlateGray, 2);
        g.DrawLine(ligne, 0, 10, 456, 10);
        g.DrawLine(ligne, 0, 86, 456, 86);
        ligne.DashStyle = DashStyle.Dash;
        g.DrawLine(ligne, 0, 48, 456, 48);
        g.FillEllipse(Ouverte ? Brushes.SpringGreen : Brushes.Salmon, 284, 3, 14, 14);
        int longueur = Ouverte ? 10 : 66;
        g.FillRectangle(Brushes.White, 286, 17, 10, longueur);
        for (int i = 0; i < longueur; i += 16)
            g.FillRectangle(Brushes.Tomato, 286, 17 + i, 10, Math.Min(8, longueur - i));

        if (!Vehicule && !Passage) return;
        int x = Passage ? 340 : 145;
        g.FillRectangle(Brushes.Black, x + 12, 23, 59, 50);
        g.FillRectangle(Brushes.Gold, x, 26, 84, 44);
        g.FillEllipse(Brushes.Gold, x + 68, 26, 28, 44);
        g.FillRectangle(Brushes.DarkSlateGray, x + 9, 30, 57, 36);
        g.FillRectangle(Brushes.Gold, x + 19, 31, 32, 34);
        g.FillEllipse(Brushes.White, x + 83, 33, 7, 7);
        g.FillEllipse(Brushes.White, x + 83, 56, 7, 7);
    }
}
