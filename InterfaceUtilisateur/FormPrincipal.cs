using Core;

namespace InterfaceUtilisateur;

internal class FormPrincipal : Ecran
{
    private readonly Stationnement parc;
    private readonly IServiceEntree entree;
    private readonly IServiceSortie sortie;
    private readonly IServiceGestion gestion;
    private readonly ISimulationPaiement terminal;
    private readonly DateTimePicker horloge = new();
    private readonly Voie voieE = new(), voieS = new();
    private readonly ComboBox carteE = new(), carteS = new(), tickets = new();
    private readonly Label statutE, statutS, infoE, infoS;
    private readonly Button voitureE, voitureS, demander, lire, abonneE, abonneS, passerE, passerS;
    private readonly TextBox journal;
    private FormGestion? panneau;

    /// <summary>Installe les deux bornes et restaure les autorisations en attente.</summary>
    /// <remarks>Les deux bornes partagent le même stationnement. Au démarrage, une autorisation en attente réactive le capteur correspondant.</remarks>
    public FormPrincipal(Stationnement parc, IServiceEntree entree, IServiceSortie sortie,
        IServiceGestion gestion, ISimulationPaiement terminal) : base("TP3GL  •  Simulation du stationnement", 1000, 676)
    {
        this.parc = parc;
        this.entree = entree;
        this.sortie = sortie;
        this.gestion = gestion;
        this.terminal = terminal;

        var bandeau = Placer(this, new Panel { BackColor = Marine, ForeColor = Color.White }, 0, 0, 1000, 74);
        Texte(bandeau, "Stationnement", 22, 12, 215, 48, 19, true);
        Texte(bandeau, "Heure simulée", 244, 22, 108);
        horloge.Format = DateTimePickerFormat.Custom;
        horloge.CustomFormat = "yyyy-MM-dd  HH:mm:ss";
        horloge.ShowUpDown = true;
        Placer(bandeau, horloge, 353, 24, 204, 30);
        Bouton(bandeau, "+ 40 min", 571, 18, 91, () => Avancer(40), Gris);
        Bouton(bandeau, "+ 24 h", 670, 18, 78, () => Avancer(1440), Gris);
        Bouton(bandeau, "Espace gestion", 802, 18, 174, OuvrirGestion, Vert);

        var gauche = Placer(this, new Panel { BackColor = Color.White }, 22, 94, 468, 452);
        var droite = Placer(this, new Panel { BackColor = Color.White }, 510, 94, 468, 452);
        statutE = PreparerVoie(gauche, "01    Entrée", voieE, carteE);
        statutS = PreparerVoie(droite, "02    Sortie", voieS, carteS);
        voitureE = Bouton(gauche, "Présenter un véhicule", 16, 158, 436, () => Arriver(voieE), Marine);
        voitureS = Bouton(droite, "Présenter un véhicule", 16, 158, 436, () => Arriver(voieS), Marine);
        demander = Bouton(gauche, "Prendre un ticket", 16, 208, 436, () => Autoriser(voieE, false), Vert);
        Placer(droite, tickets, 16, 214, 274, 30);
        tickets.DropDownWidth = 392;
        lire = Bouton(droite, "Lire le ticket", 302, 208, 150, () => Autoriser(voieS, false), Vert);
        abonneE = Bouton(gauche, "Lire la carte", 302, 258, 150, () => Autoriser(voieE, true), Vert);
        abonneS = Bouton(droite, "Lire la carte", 302, 258, 150, () => Autoriser(voieS, true), Vert);
        infoE = Texte(gauche, "", 16, 304, 436, 76);
        infoS = Texte(droite, "", 16, 304, 436, 76);
        passerE = Bouton(gauche, "Capteur  •  Confirmer l’entrée", 16, 395, 436, () => Passer(voieE), Vert);
        passerS = Bouton(droite, "Capteur  •  Confirmer la sortie", 16, 395, 436, () => Passer(voieS), Vert);

        Texte(this, "JOURNAL DE SIMULATION", 22, 551, 290, 30, 9, true);
        journal = Placer(this, new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.None, BackColor = Fond, ForeColor = Marine }, 24, 584, 952, 78);
        voieE.Vehicule = parc.Entree.Ouverte;
        voieS.Vehicule = parc.Sortie.Ouverte;
        infoE.Text = "Présentez un véhicule pour commencer.";
        infoS.Text = "Choisissez un ticket actif ou saisissez un numéro.";
        if (parc.Entree.Autorisation is Transaction t)
            infoE.Text = "Entrée en attente • " + t.Numero;
        if (parc.Sortie.Autorisation is TransactionTicket ticket)
            infoS.Text = ticket.Paiement?.Recu();
        else if (voieS.Vehicule)
            infoS.Text = "Sortie abonné autorisée.";
        ChargerTickets();
        Actualiser();
        Noter("Horloge manuelle. Utilisez + 40 min pour simuler la durée du séjour.");
    }

    /// <summary>Ajoute les éléments communs aux deux voies et les cartes de démonstration.</summary>
    /// <remarks>Le libellé retourné permet de modifier l’état de la barrière sans recréer les autres contrôles.</remarks>
    private static Label PreparerVoie(Panel bloc, string titre, Voie voie, ComboBox cartes)
    {
        Texte(bloc, titre, 16, 8, 185, 40, 15, true);
        var etat = Texte(bloc, "", 200, 8, 252, 40, 10, true);
        etat.TextAlign = ContentAlignment.MiddleRight;
        Placer(bloc, voie, 0, 52, 468, 94);
        cartes.Items.AddRange(["ABO001", "ABO002", "ABO003", "ABO999"]);
        cartes.SelectedIndex = 0;
        Placer(bloc, cartes, 16, 264, 274, 30);
        return etat;
    }

    /// <summary>Avance l’heure de la simulation sans modifier l’horloge Windows.</summary>
    /// <remarks>Les raccourcis ajoutent des minutes dans la limite du calendrier. Ils permettent de tester plusieurs tranches de facturation.</remarks>
    private void Avancer(int minutes)
    {
        if (horloge.Value <= horloge.MaxDate.AddMinutes(-minutes))
            horloge.Value = horloge.Value.AddMinutes(minutes);
    }

    /// <summary>Affiche le dernier événement en tête du journal.</summary>
    /// <remarks>Chaque ligne utilise l’heure simulée. Le journal sert à suivre la démonstration et disparaît à la fermeture.</remarks>
    private void Noter(string texte)
    {
        journal.Text = $"{horloge.Value:HH:mm:ss}    {texte}\r\n" + journal.Text;
    }

    /// <summary>Propose les tickets actifs, y compris ceux d’une précédente exécution.</summary>
    /// <remarks>Le dernier ticket émis est sélectionné en priorité. Si le choix précédent est devenu invalide, le premier ticket disponible est proposé.</remarks>
    private void ChargerTickets(Guid? dernier = null)
    {
        string choix = dernier?.ToString() ?? tickets.Text;
        tickets.Items.Clear();
        foreach (var numero in sortie.TicketsDisponibles())
            tickets.Items.Add(numero.ToString());
        if (tickets.Items.Contains(choix)) tickets.Text = choix;
        else if (tickets.Items.Count > 0) tickets.SelectedIndex = 0;
        else tickets.Text = "";
    }

    /// <summary>Affiche l’état réel des barrières et active les gestes possibles.</summary>
    /// <remarks>Le bouton de ticket se désactive à pleine capacité. Le lecteur de carte reste accessible pour montrer le motif du refus.</remarks>
    private void Actualiser()
    {
        voieE.Ouverte = parc.Entree.Ouverte;
        voieS.Ouverte = parc.Sortie.Ouverte;
        statutE.Text = parc.PlacesLibres == 0 ? "Stationnement complet" :
            voieE.Ouverte ? "Barrière ouverte" : "Barrière fermée";
        statutS.Text = voieS.Ouverte ? "Barrière ouverte" : "Barrière fermée";
        statutE.ForeColor = voieE.Ouverte ? Vert : Rouge;
        statutS.ForeColor = voieS.Ouverte ? Vert : Rouge;
        voitureE.Enabled = !voieE.Ouverte;
        voitureS.Enabled = !voieS.Ouverte;
        voitureE.Text = voieE.Vehicule ? "Retirer le véhicule" : "Présenter un véhicule";
        voitureS.Text = voieS.Vehicule ? "Retirer le véhicule" : "Présenter un véhicule";
        abonneE.Enabled = carteE.Enabled = voieE.Vehicule && !voieE.Ouverte;
        demander.Enabled = abonneE.Enabled && parc.PlacesLibres > 0;
        lire.Enabled = tickets.Enabled = abonneS.Enabled = carteS.Enabled = voieS.Vehicule && !voieS.Ouverte;
        passerE.Enabled = voieE.Ouverte;
        passerS.Enabled = voieS.Ouverte;
        voieE.Invalidate();
        voieS.Invalidate();
        panneau?.Actualiser();
    }

    /// <summary>Place ou retire une voiture devant le lecteur choisi.</summary>
    /// <remarks>La présence du véhicule active le lecteur. Elle ne modifie pas le nombre de places occupées.</remarks>
    private void Arriver(Voie voie)
    {
        voie.Passage = false;
        voie.Vehicule = !voie.Vehicule;
        var info = voie == voieE ? infoE : infoS;
        info.Text = voie.Vehicule ? "Véhicule présent. Utilisez un ticket ou une carte." : "Voie libre.";
        Noter((voie == voieE ? "Entrée • " : "Sortie • ") + info.Text);
        Actualiser();
    }

    /// <summary>Demande la décision au service concerné et affiche tout motif de refus.</summary>
    /// <remarks>La voie détermine le sens du passage. Le paramètre carte distingue un abonnement du parcours avec ticket et paiement.</remarks>
    private void Autoriser(Voie voie, bool carte)
    {
        var info = voie == voieE ? infoE : infoS;
        try
        {
            if (voie == voieE && !carte)
            {
                var ticket = entree.DemanderTicket(horloge.Value);
                info.Text = $"Ticket du {ticket.Entree:yyyy-MM-dd HH:mm:ss}\n{ticket.Numero}";
            }
            else if (carte)
            {
                if (voie == voieE) entree.PresenterCarte(carteE.Text.Trim(), horloge.Value);
                else sortie.PresenterCarte(carteS.Text.Trim(), horloge.Value);
                info.Text = "Carte acceptée. Passage autorisé sans paiement.";
            }
            else
            {
                if (!Guid.TryParse(tickets.Text, out Guid numero))
                    throw new InvalidOperationException("Numéro de ticket invalide.");
                using var paiement = new FormPaiement(sortie, terminal, numero, horloge.Value, Noter);
                paiement.ShowDialog(this);
                info.Text = paiement.Resultat?.Recu() ?? "Paiement annulé. Barrière fermée.";
                if (paiement.Resultat != null) ChargerTickets();
            }
        }
        catch (InvalidOperationException erreur)
        {
            info.Text = erreur.Message;
        }
        Noter((voie == voieE ? "Entrée • " : "Sortie • ") + info.Text.Replace("\n", "  "));
        Actualiser();
    }

    /// <summary>Transmet le signal du capteur et déplace la voiture seulement après confirmation.</summary>
    /// <remarks>Une autorisation seule ne change pas le compteur. Après confirmation du capteur, la voiture est dessinée de l’autre côté de la barrière.</remarks>
    private void Passer(Voie voie)
    {
        try
        {
            var ticket = parc.Entree.Autorisation as TransactionTicket;
            bool confirme = voie == voieE ? entree.ConfirmerPassage(horloge.Value) : sortie.ConfirmerPassage(horloge.Value);
            if (!confirme) return;
            voie.Vehicule = false;
            voie.Passage = true;
            if (voie == voieE)
            {
                ChargerTickets(ticket?.Numero);
                infoE.Text = ticket == null ? "Abonné entré." : $"Entrée confirmée • {ticket.Entree:HH:mm:ss}\n{ticket.Numero}";
            }
            else infoS.Text = "Sortie confirmée. Place libérée.";
            Noter(voie == voieE ? "Entrée confirmée • barrière refermée." : "Sortie confirmée • barrière refermée.");
            Actualiser();
        }
        catch (InvalidOperationException erreur)
        {
            MessageBox.Show(this, erreur.Message, "Passage refusé");
        }
    }

    /// <summary>Ouvre une seule fenêtre de gestion et termine la session à sa fermeture.</summary>
    /// <remarks>La connexion est obligatoire. La fenêtre de gestion reste ensuite ouverte pendant les passages pour suivre les compteurs.</remarks>
    private void OuvrirGestion()
    {
        if (panneau != null) { panneau.Activate(); return; }
        using var connexion = new FormConnexion(gestion);
        if (connexion.ShowDialog(this) != DialogResult.OK) return;
        panneau = new FormGestion(gestion, horloge.Value);
        panneau.FormClosed += (_, _) => { gestion.SeDeconnecter(); panneau = null; };
        panneau.Show(this);
    }
}
