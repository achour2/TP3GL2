using Core;

namespace InterfaceUtilisateur;

internal class FormGestion : Ecran
{
    private readonly IServiceGestion gestion;
    private readonly Label occupation, bilan, message;
    private readonly NumericUpDown hs, ps, hf, pf;
    private readonly ComboBox periode;
    private readonly DateTimePicker date;

    /// <summary>Charge les quatre tarifs et le bilan de la date simulée.</summary>
    /// <remarks>La date du bilan est initialisée avec l’heure simulée. Le gestionnaire peut ensuite consulter une autre période.</remarks>
    public FormGestion(IServiceGestion gestion, DateTime instant) : base("Gestion du stationnement", 580, 644)
    {
        this.gestion = gestion;
        var haut = Placer(this, new Panel { BackColor = Marine, ForeColor = Color.White }, 0, 0, 580, 83);
        Texte(haut, "OCCUPATION ACTUELLE", 20, 7, 300, 25, 9, true);
        occupation = Texte(haut, "", 20, 32, 380, 39, 15, true);
        Bouton(haut, "Déconnexion", 420, 23, 140, Close, Gris);

        Texte(this, "Tarifs des nouveaux tickets", 20, 98, 520, 36, 15, true);
        Texte(this, "Prix par heure ($)", 207, 143, 170);
        Texte(this, "Plafond / 24 h ($)", 395, 143, 165);
        Texte(this, "Semaine", 20, 178, 178);
        Texte(this, "Fin de semaine", 20, 217, 178);
        var tarif = gestion.ConsulterTarif();
        hs = Montant(208, 180, tarif.HeureSemaine);
        ps = Montant(396, 180, tarif.PlafondSemaine);
        hf = Montant(208, 219, tarif.HeureFinSemaine);
        pf = Montant(396, 219, tarif.PlafondFinSemaine);
        message = Texte(this, "Les séjours en cours gardent leur tarif.", 20, 260, 350, 48);
        Bouton(this, "Enregistrer", 396, 263, 162, Sauver, Vert);

        Texte(this, "Statistiques", 20, 323, 510, 36, 15, true);
        periode = Placer(this, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 22, 371, 190, 30);
        periode.Items.AddRange(["Jour", "Semaine", "Mois"]);
        periode.SelectedIndex = 0;
        date = Placer(this, new DateTimePicker { Format = DateTimePickerFormat.Short, Value = instant }, 226, 371, 160, 30);
        Bouton(this, "Actualiser", 396, 365, 162, Actualiser, Marine);
        bilan = Texte(this, "", 22, 422, 536, 196, 12);
        bilan.BackColor = Color.White;
        bilan.Padding = new Padding(15, 0, 0, 0);
        periode.SelectedIndexChanged += (_, _) => Actualiser();
        date.ValueChanged += (_, _) => Actualiser();
        Actualiser();
    }

    /// <summary>Crée un champ monétaire compatible avec les prix de la base.</summary>
    /// <remarks>Le champ limite la saisie à deux décimales et propose des pas de 25 cents.</remarks>
    private NumericUpDown Montant(int x, int y, decimal prix)
    {
        return Placer(this, new NumericUpDown { DecimalPlaces = 2, Maximum = 99999999.99m,
            Value = prix, Increment = 0.25m }, x, y, 162, 30);
    }

    /// <summary>Enregistre la nouvelle grille pour les prochaines entrées.</summary>
    /// <remarks>Les quatre montants sont transmis ensemble au service. Les tickets déjà émis conservent leur grille initiale.</remarks>
    private void Sauver()
    {
        gestion.ModifierTarif(new Tarif(hs.Value, ps.Value, hf.Value, pf.Value));
        message.Text = "Nouveaux tarifs enregistrés.";
        message.ForeColor = Vert;
    }

    /// <summary>Relit les compteurs et les paiements après chaque opération de la simulation.</summary>
    /// <remarks>Le service renvoie une borne de fin exclue. On retire un jour pour afficher le dernier jour inclus dans le bilan.</remarks>
    public void Actualiser()
    {
        var etat = gestion.ConsulterEtat();
        occupation.Text = $"{etat.Presents} présents   /   {etat.PlacesLibres} places libres";
        var stats = gestion.ConsulterStatistiques((Periode)periode.SelectedIndex, date.Value);
        bilan.Text = $"Du {stats.Debut:yyyy-MM-dd} au {stats.FinExclusive.AddDays(-1):yyyy-MM-dd} inclus\n\n" +
            $"Véhicules entrés     {stats.Vehicules}\n" +
            $"Chiffre d’affaires     {stats.ChiffreAffaires:F2} $\n\n" +
            $"Débit     {stats.NombreDebits} paiement(s)   •   {stats.TotalDebit:F2} $\n" +
            $"Crédit    {stats.NombreCredits} paiement(s)   •   {stats.TotalCredit:F2} $";
    }
}
