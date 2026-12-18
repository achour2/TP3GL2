using Core;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Tests;

public class TestsDepots
{
    /// <summary>Vérifie après relecture SQL que chaque ticket garde son tarif et que les deux paiements figurent au bilan.</summary>
    [Fact]
    [Trait("Categorie", "SQL")]
    public void TarifsEtStatistiquesApresRelecture()
    {
        string? connexion = Environment.GetEnvironmentVariable("TP3_SQL_TEST");
        Assert.False(string.IsNullOrWhiteSpace(connexion));
        var options = new DbContextOptionsBuilder<StationnementDbContext>()
            .UseSqlServer(connexion).Options;
        using var db = new StationnementDbContext(options);
        Assert.StartsWith("TP3GL_Tests", db.Database.GetDbConnection().Database);
        db.Database.EnsureCreated();

        // Annuler les changements du test à la fin de la transaction SQL.
        using var transaction = db.Database.BeginTransaction();
        db.Database.ExecuteSqlRaw(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Gestionnaires.sql")));
        if (!db.Stationnements.Any())
        {
            db.Stationnements.Add(new Stationnement());
            db.SaveChanges();
        }

        var depot = new DepotSejours(db);
        var comptes = new DepotGestionnaires(db);
        var parking = depot.ChargerStationnement();
        var gestion = new ServiceGestion(comptes, parking, depot);
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Parking-TP3!"));
        gestion.ModifierTarif(new Tarif());
        var jour = new DateTime(2040, 1, 2, 9, 0, 0);
        var avant = gestion.ConsulterStatistiques(Periode.Jour, jour);
        var entree = new ServiceEntree(parking, depot);
        var numero = entree.DemanderTicket(jour).Numero;
        entree.ConfirmerPassage(jour);
        gestion.ModifierTarif(new Tarif(7.50m, 30, 4, 18));

        db.ChangeTracker.Clear();
        parking = depot.ChargerStationnement();
        gestion = new ServiceGestion(comptes, parking, depot);
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Parking-TP3!"));
        var tarif = gestion.ConsulterTarif();
        Assert.Equal((7.50m, 30m, 4m, 18m),
            (tarif.HeureSemaine, tarif.PlafondSemaine, tarif.HeureFinSemaine, tarif.PlafondFinSemaine));

        var terminal = new SimulateurPaiement { Accepter = true };
        var sortie = new ServiceSortie(parking, depot, terminal);
        var fin = jour.AddMinutes(30);
        Assert.Equal(5, sortie.Payer(numero, fin, TypePaiement.Debit)!.Montant);
        sortie.ConfirmerPassage(fin);
        entree = new ServiceEntree(parking, depot);
        var nouveau = entree.DemanderTicket(fin);
        entree.ConfirmerPassage(fin);
        sortie.Payer(nouveau.Numero, fin.AddMinutes(20), TypePaiement.Credit);

        var bilan = gestion.ConsulterStatistiques(Periode.Jour, jour);
        Assert.Equal(avant.Vehicules + 2, bilan.Vehicules);
        Assert.Equal(avant.TotalDebit + 5, bilan.TotalDebit);
        Assert.Equal(avant.TotalCredit + 7.50m, bilan.TotalCredit);
        Assert.Equal(avant.ChiffreAffaires + 12.50m, bilan.ChiffreAffaires);
    }

    /// <summary>Vérifie que le script peut être rejoué et que seul le bon mot de passe ouvre la session de démonstration.</summary>
    [Fact]
    [Trait("Categorie", "SQL")]
    public void ConnexionAvecLeCompteDeDemonstration()
    {
        string? connexion = Environment.GetEnvironmentVariable("TP3_SQL_TEST");
        Assert.False(string.IsNullOrWhiteSpace(connexion));
        var options = new DbContextOptionsBuilder<StationnementDbContext>()
            .UseSqlServer(connexion).Options;
        using var db = new StationnementDbContext(options);
        Assert.StartsWith("TP3GL_Tests", db.Database.GetDbConnection().Database);
        db.Database.EnsureCreated();
        string script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Gestionnaires.sql"));
        db.Database.ExecuteSqlRaw(script);
        db.Database.ExecuteSqlRaw(script);

        var service = new ServiceGestion(new DepotGestionnaires(db), new Stationnement(), new DepotSejours(db));
        Assert.False(service.SeConnecter("gestion@tp3.test", "incorrect"));
        Assert.True(service.SeConnecter("gestion@tp3.test", "Parking-TP3!"));
    }

    /// <summary>Vérifie que le ticket, son paiement et les autorisations de passage survivent aux changements de contexte EF Core.</summary>
    [Fact]
    [Trait("Categorie", "SQL")]
    public void TicketReluApresRedemarrage()
    {
        string? connexion = Environment.GetEnvironmentVariable("TP3_SQL_TEST");
        Assert.False(string.IsNullOrWhiteSpace(connexion), "Définir TP3_SQL_TEST avec une base de test vide.");
        var options = new DbContextOptionsBuilder<StationnementDbContext>()
            .UseSqlServer(connexion).Options;
        DateTime debut = new DateTime(2026, 12, 18, 10, 0, 0);
        Guid numero;
        using (var db = new StationnementDbContext(options))
        {
            Assert.StartsWith("TP3GL_Tests", db.Database.GetDbConnection().Database);
            db.Database.EnsureCreated();
            if (!db.Stationnements.Any())
            {
                db.Stationnements.Add(new Stationnement());
                db.SaveChanges();
            }
            var depot = new DepotSejours(db);
            var entree = new ServiceEntree(depot.ChargerStationnement(), depot);
            numero = entree.DemanderTicket(debut).Numero;
        }

        using (var db = new StationnementDbContext(options))
        {
            var depot = new DepotSejours(db);
            var parking = depot.ChargerStationnement();
            var entree = new ServiceEntree(parking, depot);
            Assert.True(entree.ConfirmerPassage(debut));
            var terminal = new SimulateurPaiement { Accepter = true };
            var sortie = new ServiceSortie(parking, depot, terminal);
            var paiement = sortie.Payer(numero, debut.AddMinutes(40), TypePaiement.Credit);
            Assert.Equal(5, paiement!.Montant);
        }

        using (var db = new StationnementDbContext(options))
        {
            var depot = new DepotSejours(db);
            var parking = depot.ChargerStationnement();
            var ticket = Assert.IsType<TransactionTicket>(parking.Sortie.Autorisation);
            Assert.Equal(numero, ticket.Numero);
            Assert.NotNull(ticket.Paiement);
            Assert.Throws<InvalidOperationException>(() => parking.ConfirmerSortie(debut.AddMinutes(10)));
            Assert.True(parking.ConfirmerSortie(debut.AddHours(1)));
            depot.Enregistrer();
            Assert.Equal(100, parking.PlacesLibres);
        }
    }
}
