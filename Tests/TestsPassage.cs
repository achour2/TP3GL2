using Core;

namespace Tests;

public class TestsPassage
{
    private readonly Stationnement parking = new();
    private readonly DateTime jour = new(2026, 12, 18, 9, 0, 0);
    private readonly ServiceGestion gestion;
    private readonly ServiceEntree entree;
    private readonly ServiceSortie sortie;
    private readonly FauxTerminal terminal = new();

    /// <summary>Le lecteur ne propose que les tickets entrés, encore utilisables.</summary>
    [Fact]
    public void LecteurDeTickets()
    {
        Guid numero = entree.DemanderTicket(jour).Numero;
        Assert.Empty(sortie.TicketsDisponibles());
        entree.ConfirmerPassage(jour);
        Assert.Null(sortie.Payer(numero, jour.AddMinutes(40), TypePaiement.Debit));
        Assert.Equal(numero, Assert.Single(sortie.TicketsDisponibles()));
        terminal.Accord = true;
        sortie.Payer(numero, jour.AddMinutes(40), TypePaiement.Credit);
        Assert.Empty(sortie.TicketsDisponibles());
    }

    /// <summary>Vérifie que les tarifs, l’occupation et les statistiques restent inaccessibles sans connexion.</summary>
    [Fact]
    public void ConsultationsProtegees()
    {
        Assert.Throws<UnauthorizedAccessException>(() => gestion.ConsulterTarif());
        Assert.Throws<UnauthorizedAccessException>(() => gestion.ConsulterEtat());
        Assert.Throws<UnauthorizedAccessException>(() => gestion.ConsulterStatistiques(Periode.Jour, jour));
    }

    /// <summary>Vérifie que deux entrées comptent pour deux véhicules et qu’un paiement refusé ne rapporte rien.</summary>
    [Fact]
    public void FrequenceEtRecettesSuiventLesPassagesEtLesAccords()
    {
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Test!"));
        var ticket = entree.DemanderTicket(jour);
        Assert.Equal((0, 100), gestion.ConsulterEtat());
        Assert.Equal(0, gestion.ConsulterStatistiques(Periode.Jour, jour).Vehicules);
        entree.ConfirmerPassage(jour);
        entree.PresenterCarte("A", jour);
        entree.ConfirmerPassage(jour);
        Assert.Equal((2, 98), gestion.ConsulterEtat());

        var fin = jour.AddMinutes(40);
        Assert.Null(sortie.Payer(ticket.Numero, fin, TypePaiement.Debit));
        terminal.Accord = true;
        sortie.Payer(ticket.Numero, fin, TypePaiement.Credit);
        sortie.ConfirmerPassage(fin);
        var etat = gestion.ConsulterStatistiques(Periode.Jour, jour);
        Assert.Equal((1, 99), gestion.ConsulterEtat());
        Assert.Equal(2, etat.Vehicules);
        Assert.Equal(0, etat.NombreDebits);
        Assert.Equal(1, etat.NombreCredits);
        Assert.Equal(5, etat.TotalCredit);
        Assert.Equal(5, etat.ChiffreAffaires);
    }

    /// <summary>Vérifie que l’entrée du dimanche et le paiement du lundi apparaissent chacun dans la bonne période.</summary>
    [Fact]
    public void PaiementALaFrontiereDuMoisEtDeLaSemaine()
    {
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Test!"));
        var lundi = new DateTime(2026, 6, 1);
        var dimanche = lundi.AddMinutes(-30);
        var ticket = entree.DemanderTicket(dimanche);
        entree.ConfirmerPassage(dimanche);
        terminal.Accord = true;
        sortie.Payer(ticket.Numero, lundi, TypePaiement.Debit);

        foreach (var periode in new[] { Periode.Jour, Periode.Semaine, Periode.Mois })
        {
            var avant = gestion.ConsulterStatistiques(periode, dimanche);
            var apres = gestion.ConsulterStatistiques(periode, lundi);
            Assert.Equal(lundi, avant.FinExclusive);
            Assert.Equal(lundi, apres.Debut);
            Assert.Equal(1, avant.Vehicules);
            Assert.Equal(0, avant.ChiffreAffaires);
            Assert.Equal(0, apres.Vehicules);
            Assert.Equal(1, apres.NombreDebits);
            Assert.Equal(3, apres.TotalDebit);
        }
    }

    /// <summary>Vérifie que des identifiants invalides ne permettent pas de modifier les tarifs.</summary>
    [Theory]
    [InlineData("", "Test!")]
    [InlineData("gestion@tp3.test", " ")]
    [InlineData("inconnu@tp3.test", "Test!")]
    [InlineData("gestion@tp3.test", "test!")]
    public void ConnexionRefusee(string courriel, string motDePasse)
    {
        Assert.False(gestion.SeConnecter(courriel, motDePasse));
        Assert.False(gestion.EstConnecte);
        Assert.Throws<UnauthorizedAccessException>(() => gestion.ModifierTarif(new Tarif(8)));
        Assert.Equal(5, parking.TarifActuel.HeureSemaine);
    }

    /// <summary>Vérifie que le gestionnaire déconnecté ne peut plus changer la grille tarifaire.</summary>
    [Fact]
    public void DeconnexionRetireAcces()
    {
        Assert.False(gestion.EstConnecte);
        Assert.True(gestion.SeConnecter(" GESTION@tp3.test ", "Test!"));
        gestion.ModifierTarif(new Tarif(8));
        gestion.SeDeconnecter();
        Assert.Throws<UnauthorizedAccessException>(() => gestion.ModifierTarif(new Tarif()));
        Assert.Equal(8, parking.TarifActuel.HeureSemaine);
    }

    /// <summary>Vérifie qu’une tentative incorrecte annule les droits de la connexion précédente.</summary>
    [Fact]
    public void EchecApresConnexionFermeLaSession()
    {
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Test!"));
        Assert.False(gestion.SeConnecter("gestion@tp3.test", "erreur"));
        Assert.False(gestion.EstConnecte);
    }


    /// <summary>Prépare un stationnement et des services isolés pour chaque test, sans base SQL.</summary>
    public TestsPassage()
    {
        var depot = new DepotMemoire(parking);
        gestion = new ServiceGestion(depot, parking, depot);
        entree = new ServiceEntree(parking, depot);
        sortie = new ServiceSortie(parking, depot, terminal);
    }

    /// <summary>Vérifie le nouvel essai, le tarif initial, le reçu et le comptage unique de chaque passage.</summary>
    [Fact]
    public void RefusPuisAccordSurLeMemeTicket()
    {
        var ticket = entree.DemanderTicket(jour);
        Assert.True(parking.Entree.Ouverte);
        Assert.Equal(0, parking.Presents);
        Assert.True(entree.ConfirmerPassage(jour));
        Assert.False(entree.ConfirmerPassage(jour));
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Test!"));
        gestion.ModifierTarif(new Tarif(10, 40, 6, 30));

        DateTime fin = jour.AddMinutes(40);
        Assert.Equal(5, sortie.VerifierTicket(ticket.Numero, fin));
        Assert.Null(sortie.Payer(ticket.Numero, fin, TypePaiement.Debit));
        Assert.False(parking.Sortie.Ouverte);
        terminal.Accord = true;
        var paiement = sortie.Payer(ticket.Numero, fin, TypePaiement.Credit);
        Assert.NotNull(paiement);
        Assert.Contains(ticket.Numero.ToString(), paiement.Recu());
        Assert.Equal(5, paiement.Montant);
        Assert.Equal(1, parking.Presents);
        Assert.True(sortie.ConfirmerPassage(fin));
        Assert.False(sortie.ConfirmerPassage(fin));
        Assert.Equal(100, parking.PlacesLibres);
        Assert.Throws<InvalidOperationException>(() => sortie.Payer(ticket.Numero, fin, TypePaiement.Credit));
    }

    /// <summary>Vérifie que les deux modes d’entrée sont bloqués à 100 véhicules et qu’une sortie libère une place.</summary>
    [Fact]
    public void CompletPuisUnePlaceLiberee()
    {
        entree.PresenterCarte("A", jour);
        entree.ConfirmerPassage(jour);
        for (int i = 1; i < 100; i++)
        {
            entree.DemanderTicket(jour);
            entree.ConfirmerPassage(jour);
        }
        Assert.Equal(0, parking.PlacesLibres);
        Assert.Throws<InvalidOperationException>(() => entree.DemanderTicket(jour));
        Assert.Throws<InvalidOperationException>(() => entree.PresenterCarte("B", jour));
        sortie.PresenterCarte("A", jour);
        sortie.ConfirmerPassage(jour);
        Assert.Equal(1, parking.PlacesLibres);
        entree.PresenterCarte("B", jour);
        Assert.True(parking.Entree.Ouverte);
    }

    /// <summary>Vérifie que les barrières restent fermées pour une carte inconnue, expirée ou sans entrée correspondante.</summary>
    [Fact]
    public void CartesRefusees()
    {
        Assert.Throws<InvalidOperationException>(() => entree.PresenterCarte("X", jour));
        Assert.Throws<InvalidOperationException>(() => entree.PresenterCarte("A", jour.AddYears(1)));
        Assert.Throws<InvalidOperationException>(() => sortie.PresenterCarte("B", jour));
        Assert.False(parking.Entree.Ouverte);
        Assert.False(parking.Sortie.Ouverte);
    }

    private class FauxTerminal : ISystemePaiement
    {
        public bool Accord { get; set; }
        /// <summary>Reproduit la réponse du terminal choisie par le test.</summary>
        public bool Autoriser(decimal montant, TypePaiement mode) => Accord;
    }

    /// <summary>Utilise le stationnement du test pour conserver les séjours en mémoire.</summary>
    private class DepotMemoire(Stationnement parking) : IDepotSejours, IDepotGestionnaires
    {
        private readonly List<Transaction> sejours = new();
        /// <summary>Simule la liste des tickets du lecteur.</summary>
        /// <returns>Numéros des tickets entrés, impayés et sans sortie, du plus récent au plus ancien.</returns>
        public List<Guid> TicketsDisponibles() => sejours.OfType<TransactionTicket>()
            .Where(t => t.PassageEntree != null && t.Sortie == null && t.Paiement == null)
            .OrderByDescending(t => t.Entree).Select(t => t.Numero).ToList();
        /// <summary>Fournit le compte fictif du test uniquement si le courriel correspond.</summary>
        public Gestionnaire? ChercherParCourriel(string courriel) =>
            courriel == "gestion@tp3.test" ? new Gestionnaire(courriel, "Test!") : null;

        /// <summary>Compte les passages d’entrée par ticket ou abonnement, du début inclus à la fin exclue.</summary>
        public int CompterEntrees(DateTime debut, DateTime fin)
        {
            return sejours.Count(t => t.PassageEntree >= debut && t.PassageEntree < fin);
        }

        /// <summary>Renvoie les paiements acceptés entre le début inclus et la fin exclue, selon la date de paiement.</summary>
        public List<Paiement> PaiementsEntre(DateTime debut, DateTime fin)
        {
            return sejours.OfType<TransactionTicket>().Select(t => t.Paiement)
                .OfType<Paiement>().Where(p => p.Date >= debut && p.Date < fin).ToList();
        }

        /// <summary>Ajoute une seule fois le séjour qui attend devant la barrière d’entrée.</summary>
        public void Enregistrer()
        {
            if (parking.Entree.Autorisation is Transaction t && !sejours.Contains(t))
                sejours.Add(t);
        }

        /// <summary>Simule deux cartes connues, A et B, valides jusqu’au 31 décembre 2026 inclus.</summary>
        public Abonnement? ChercherCarte(string numero)
        {
            if (numero != "A" && numero != "B")
                return null;
            return new Abonnement(numero, new DateOnly(2026, 12, 31));
        }

        /// <summary>Retrouve le ticket et son paiement éventuel, ou renvoie null si le numéro est inconnu.</summary>
        public TransactionTicket? ChercherTicket(Guid numero) =>
            sejours.OfType<TransactionTicket>().SingleOrDefault(t => t.Numero == numero);

        /// <summary>Retrouve le séjour sans date de sortie associé à la carte, même si le passage reste à confirmer.</summary>
        public TransactionAbonnement? SejourOuvert(string numeroCarte) =>
            sejours.OfType<TransactionAbonnement>().SingleOrDefault(t => t.NumeroCarte == numeroCarte && t.Sortie == null);
    }
}
