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
    [Fact]
    public void ConsultationsProtegees()
    {
        Assert.Throws<UnauthorizedAccessException>(() => gestion.ConsulterTarif());
        Assert.Throws<UnauthorizedAccessException>(() => gestion.ConsulterEtat());
        Assert.Throws<UnauthorizedAccessException>(() => gestion.ConsulterStatistiques(Periode.Jour, jour));
    }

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

    [Fact]
    public void EchecApresConnexionFermeLaSession()
    {
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Test!"));
        Assert.False(gestion.SeConnecter("gestion@tp3.test", "erreur"));
        Assert.False(gestion.EstConnecte);
    }


    public TestsPassage()
    {
        var depot = new DepotMemoire(parking);
        gestion = new ServiceGestion(depot, parking, depot);
        entree = new ServiceEntree(parking, depot);
        sortie = new ServiceSortie(parking, depot, terminal);
    }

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
        public bool Autoriser(decimal montant, TypePaiement mode) => Accord;
    }

    private class DepotMemoire(Stationnement parking) : IDepotSejours, IDepotGestionnaires
    {
        private readonly List<Transaction> sejours = new();
        public Gestionnaire? ChercherParCourriel(string courriel) =>
            courriel == "gestion@tp3.test" ? new Gestionnaire(courriel, "Test!") : null;

        public int CompterEntrees(DateTime debut, DateTime fin)
        {
            return sejours.Count(t => t.PassageEntree >= debut && t.PassageEntree < fin);
        }

        public List<Paiement> PaiementsEntre(DateTime debut, DateTime fin)
        {
            return sejours.OfType<TransactionTicket>().Select(t => t.Paiement)
                .OfType<Paiement>().Where(p => p.Date >= debut && p.Date < fin).ToList();
        }

        public void Enregistrer()
        {
            if (parking.Entree.Autorisation is Transaction t && !sejours.Contains(t))
                sejours.Add(t);
        }

        public Abonnement? ChercherCarte(string numero)
        {
            if (numero != "A" && numero != "B")
                return null;
            return new Abonnement(numero, new DateOnly(2026, 12, 31));
        }

        public TransactionTicket? ChercherTicket(Guid numero) =>
            sejours.OfType<TransactionTicket>().SingleOrDefault(t => t.Numero == numero);

        public TransactionAbonnement? SejourOuvert(string numeroCarte) =>
            sejours.OfType<TransactionAbonnement>().SingleOrDefault(t => t.NumeroCarte == numeroCarte && t.Sortie == null);
    }
}
