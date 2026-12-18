using Core;

namespace InterfaceUtilisateur;

internal class FormPaiement : Ecran
{
    private readonly IServiceSortie sortie;
    private readonly ISimulationPaiement terminal;
    private readonly Guid numero;
    private readonly DateTime date;
    private readonly Action<string> noter;
    private readonly RadioButton debit;
    private readonly Label decision;
    private readonly Button refuser, accepter;
    /// <summary>Contient le paiement accepté, ou null si la fenêtre est fermée sans règlement.</summary>
    public Paiement? Resultat { get; private set; }

    /// <summary>Vérifie le ticket avant d’afficher le montant à régler.</summary>
    /// <remarks>La vérification et le règlement utilisent la même heure simulée pour conserver le montant annoncé.</remarks>
    public FormPaiement(IServiceSortie sortie, ISimulationPaiement terminal, Guid numero,
        DateTime date, Action<string> noter) : base("Borne de sortie", 492, 370)
    {
        this.sortie = sortie;
        this.terminal = terminal;
        this.numero = numero;
        this.date = date;
        this.noter = noter;
        decimal montant = sortie.VerifierTicket(numero, date);
        Texte(this, "TERMINAL SIMULÉ    /    MONTANT DÛ", 24, 15, 440, 30, 10, true);
        Texte(this, $"{montant:F2} $", 24, 47, 440, 53, 26, true).ForeColor = Vert;
        Texte(this, "Ticket   " + numero, 24, 103, 445);
        debit = Placer(this, new RadioButton { Text = "Carte de débit", Checked = true }, 24, 145, 200, 30);
        Placer(this, new RadioButton { Text = "Carte de crédit" }, 250, 145, 200, 30);
        decision = Texte(this, "Simulez la réponse de la banque après lecture de la carte.", 24, 184, 442, 82);
        refuser = Bouton(this, "Simuler un refus", 24, 286, 212, () => Regler(false), Rouge);
        accepter = Bouton(this, "Simuler un accord", 248, 286, 220, () => Regler(true), Vert);
    }

    /// <summary>Autorise une nouvelle tentative après refus et affiche le reçu après accord.</summary>
    /// <remarks>Un refus laisse le terminal ouvert. Après un accord, le bouton sert uniquement à fermer la fenêtre pour éviter un second paiement.</remarks>
    private void Regler(bool accord)
    {
        if (Resultat != null) { Close(); return; }
        terminal.Accepter = accord;
        var mode = debit.Checked ? TypePaiement.Debit : TypePaiement.Credit;
        Resultat = sortie.Payer(numero, date, mode);
        if (Resultat == null)
        {
            decision.ForeColor = Rouge;
            decision.Text = "Paiement refusé. La barrière reste fermée. Réessayez avec le même ticket.";
            noter($"Paiement refusé • {mode} • {numero}");
            return;
        }

        decision.ForeColor = Vert;
        decision.Text = $"REÇU   •   Paiement accepté\n{Resultat.Date:yyyy-MM-dd HH:mm:ss}   •   " +
            $"{Resultat.Montant:F2} $   •   {(debit.Checked ? "Débit" : "Crédit")}";
        foreach (Control champ in Controls)
            if (champ is RadioButton) champ.Enabled = false;
        refuser.Visible = false;
        accepter.Text = "Retour à la barrière";
    }
}
