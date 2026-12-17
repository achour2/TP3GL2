using Core;

namespace Tests;

public class TestsPassage
{
    private readonly Stationnement parking = new();
    private readonly DateTime jour = new(2026, 12, 18, 9, 0, 0);
    private readonly ServiceEntree entree;
    private readonly ServiceSortie sortie;
    private readonly FauxTerminal terminal = new();

    public TestsPassage()
    {
        var depot = new DepotMemoire(parking);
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
        parking.ModifierTarif(new Tarif(10, 40, 6, 30));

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

    private class DepotMemoire(Stationnement parking) : IDepotSejours
    {
        private readonly List<Transaction> sejours = new();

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
